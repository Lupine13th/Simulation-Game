using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;

public enum TacticsTerrain
{
    None,
    Ground,
    Bush,
    River
}

public class TacticsForce : MonoBehaviour
{
    [Header("NavMeshAgent")]
    [SerializeField] private NavMeshAgent m_NMAgent;
    [Header("ヒットボックス＆攻撃判定＆アクション判定")]
    [SerializeField] private CapsuleCollider m_HitBox;
    [Header("遠隔攻撃範囲表示用Plane")]
    [SerializeField] private MeshRenderer m_EffectingRectImage;
    [Header("遠隔攻撃範囲表示用Plane")]
    [SerializeField] private int m_RectImageSize = 256;

    [Header("---------デバッグ用---------")]
    [Header("固定の位置に移動してほしい時に用いる変数")]
    [SerializeField] private GameObject m_ConstantMovingPos;
    [Header("最大射程")]
    [SerializeField] private float m_DetectionDistance;
    [Header("除外射程")]
    [SerializeField] private float m_DetectionRejectDistance;
    [Header("探知角度")]
    [SerializeField] private float m_DetectionAngle;

    public Force ThisForceData {  get; private set; }

    public ForceType ThisForceType { get; private set; }

    public TacticsState TacState { get; private set; }

    /// <summary>
    /// 現在いる地形
    /// </summary>
    public TacticsTerrain CurrentTerrain { get; private set; } = TacticsTerrain.None;

    /// <summary>
    /// 現在使用している遠隔ダメージ範囲
    /// </summary>
    public DamageRect CurrentDamageRect { get; private set; }

    /// <summary>
    /// 兵数（Forceの数とは独立した変数）
    /// </summary>
    public int MaxSoldiers { get; private set; }

    /// <summary>
    /// 兵数（Forceの数とは独立した変数）
    /// </summary>
    public int Soldiers { get; private set; }

    /// <summary>
    /// 士気（Forceの数とは独立した変数）
    /// </summary>
    public float MaxMorale { get; private set; }

    /// <summary>
    /// 士気（Forceの数とは独立した変数）
    /// </summary>
    public float Morale { get; private set; }

    /// <summary>
    /// 攻撃力
    /// </summary>
    public float DefaultAttack { get; private set; }

    /// <summary>
    /// 砲撃攻撃力
    /// </summary>
    public float CanonAttack { get; private set; }

    /// <summary>
    /// 防御力
    /// </summary>
    public float DefaultDefense { get; private set; }

    /// <summary>
    /// 移動速度
    /// </summary>
    public float DefaultSpeed { get; private set; }

    /// <summary>
    /// 移動速度
    /// </summary>
    public float FinalSpeed { get; private set; }

    /// <summary>
    /// 次の目標箇所
    /// </summary>
    public Vector3 TargetPosition { get; private set; }

    /// <summary>
    /// 接近する目標の軍団
    /// </summary>
    public TacticsForce TargetForce { get; private set; }
    
    /// <summary>
    /// 現在触れている敵軍団リスト
    /// </summary>
    public List<TacticsForce> CurrentTouchingForceList { get; private set; } = new List<TacticsForce>();

    /// <summary>
    /// 現在触れているオブジェクトリスト
    /// </summary>
    public List<TacticsFieldObject> CurrentTouchingObjectList { get; private set; } = new List<TacticsFieldObject>();

    /// <summary>
    /// 砲撃可能か否か
    /// </summary>
    public bool HasCanon { get; private set; } = false;

    public bool IsDead { get; private set; } = false;

    private bool m_ActiveFlame = true;

    public LineRenderer TacticsLineRenderer { get; private set; }

    public NavMeshAgent NMAgent => m_NMAgent;
    public MeshRenderer EffectingRectImage => m_EffectingRectImage;

    private void Start()
    {
        TacticsLineRenderer = GetComponent<LineRenderer>();

        TacticsLineRenderer.widthMultiplier = 1.0f;
        TacticsLineRenderer.startWidth = 2.0f;
        TacticsLineRenderer.endWidth = 2.0f;
    }

    private void Update()
    {
        m_ActiveFlame = !m_ActiveFlame;

        if (m_ActiveFlame)
        {
            CurrentTerrain = GetCurrentArea();
            ChangeMoveSpeed();

            if ((m_NMAgent.IsMovingToDestination() || TacticsBattleManager.Instance.CurrentSelectingForce != this) && TacState == TacticsState.Player)  //ターゲット箇所に移動中かつ選択中でない
            {
                var linecolor = Color.green;

                if (TargetForce != null)
                {
                    UpdateTargetForcePosition();
                    linecolor = Color.red;
                }

                DrawWayToTarget(m_NMAgent.path.corners, linecolor);
            }
        }
    }

    /// <summary>
    /// AI思考
    /// </summary>
    public void AIThinking()
    {
        float minDistance = float.MaxValue;
        TacticsForce mostCloseForce = null;

        foreach (var force in TacticsBattleManager.Instance.PlayerTacticsForceList)
        {
            if (force.CurrentTerrain == TacticsTerrain.Bush)
            {
                continue;
            }

            NavMeshPath path = new NavMeshPath();
            float dist = 0f;

            NavMesh.CalculatePath(transform.position, force.transform.position, m_NMAgent.areaMask, path);

            for (int i = 0; i < path.corners.Length - 1; i++)
            {
                dist += Vector3.Distance(path.corners[i], path.corners[i + 1]);
            }

            if (minDistance > dist)
            {
                minDistance = dist;
                mostCloseForce = force;
            }
        }

        MoveToTacForce(mostCloseForce); //最も近い軍団にターゲットする
    }

    /// <summary>
    /// この軍団の行き先を表すマーカーまで移動する
    /// </summary>
    public void MoveToMarker(Vector3 pos)
    {
        TargetForce = null;
        TargetPosition = pos;

        m_NMAgent.SetDestination(pos);

        if (!TacticsFieldManager.Instance.NowPlaying)
        {
            m_NMAgent.isStopped = true;
        }
        
        Debug.Log(pos + "まで移動します");
    }

    /// <summary>
    /// この軍団の行き先を表すマーカーまで移動する
    /// </summary>
    public void MoveToTacForce(TacticsForce force)
    {
        TargetPosition = force.gameObject.transform.position;
        TargetForce = force;

        m_NMAgent.SetDestination(TargetPosition);

        if (!TacticsFieldManager.Instance.NowPlaying)
        {
            m_NMAgent.isStopped = true;
        }

        Debug.Log(force.ThisForceData.ForcesName + "まで移動します");
    }

    /// <summary>
    /// 軍団データを取得
    /// </summary>
    /// <param name="force"></param>
    public void SetForceData(Force force, TacticsState state)
    {
        ThisForceData = force;
        ThisForceType = force.ForceType;

        Soldiers = force.Soldiers;
        MaxSoldiers = force.MaxSoldiers;
        Morale = 0;
        MaxMorale = force.MaxMorale;

        DefaultAttack = (float)ThisForceData.AttackPower * (1.0f + (float)ThisForceData.Commander.Attack / 10.0f) * 10.0f;
        DefaultDefense = (float)(ThisForceData.DefensePower + ThisForceData.Commander.Defense);

        DefaultSpeed = force.MoveSpeed * 2;

        TacState = state;

        switch (ThisForceType)
        {
            case ForceType.Infantry:
                break;
            case ForceType.Militia:
                break;
            case ForceType.Artillery:
                HasCanon = true;
                m_DetectionDistance = 300.0f;
                m_DetectionRejectDistance = 100.0f;
                m_DetectionAngle = 150.0f;

                CanonAttack = DefaultAttack / 2;
                DefaultAttack /= 4;
                break;
            case ForceType.Cavalry:
                break;
            case ForceType.Tank:
                HasCanon = true;
                m_DetectionDistance = 150.0f;
                m_DetectionRejectDistance = 50.0f;
                m_DetectionAngle = 60.0f;

                CanonAttack = DefaultAttack / 2;
                DefaultAttack /= 2;
                break;
            case ForceType.None:
                break;
        }
    }

    /// <summary>
    /// 触れている相手へのダメージ計算
    /// </summary>
    public void Battle()
    {
        if (CurrentTouchingForceList.Count == 0)
        {
            return;
        }

        var baseDamage = DefaultAttack;

        var removeEnemyList = new List<TacticsForce>();
        var removePlayerList = new List<TacticsForce>();

        foreach (var enemy in CurrentTouchingForceList)
        {
            if (TacState == TacticsState.Player && !TacticsBattleManager.Instance.EnemyTacticsForceList.Contains(enemy))        //プレイヤー勢力かつ敵リストに対象が含まれていない
            {
                removeEnemyList.Add(enemy);  //その軍団はもう死んでいるので、ダメージ計算なし
                continue;
            }
            else if (TacState == TacticsState.Enemy && !TacticsBattleManager.Instance.PlayerTacticsForceList.Contains(enemy))   //敵勢力かつプレイヤーリストに対象が含まれていない
            {
                removePlayerList.Add(enemy);  //その軍団はもう死んでいるので、ダメージ計算なし
                continue;
            }

                var finalDamage = (int)(baseDamage / enemy.DefaultDefense);
            enemy.Damaged(finalDamage);

            Debug.Log(ThisForceData.ForcesName + "が" + enemy.ThisForceData.ForcesName + "に" + finalDamage.ToString() + "ダメージを与えました");
        }

        foreach (var tac in removeEnemyList)
        {
            TacticsBattleManager.Instance.EnemyTacticsForceList.Remove(tac);
            CurrentTouchingForceList.Remove(tac);
        }
        foreach (var tac in removePlayerList)
        {
            TacticsBattleManager.Instance.PlayerTacticsForceList.Remove(tac);
            CurrentTouchingForceList.Remove(tac);
        }
    }

    /// <summary>
    /// 遠隔範囲攻撃
    /// </summary>
    public void CanonShoot()
    {
        var detectEnemies = DetectEnemy();

        if (detectEnemies.Count != 0)
        {
            //ダメージ範囲イメージ生成
            CurrentDamageRect = Instantiate(TacticsBattleManager.Instance.DamageRectPrefab, detectEnemies[0].transform.position, Quaternion.Euler(90.0f, 0.0f, 0.0f), TacticsBattleManager.Instance.DamageRectParent);
            CurrentDamageRect.SetDamageRect(this, 3, 3);
        }
    }

    /// <summary>
    /// 触れているオブジェクトへの攻撃ダメージ計算
    /// </summary>
    public void Break()
    {
        //触っているものがない・触っているものが破壊対象じゃない・自勢力のオブジェクトである場合、無視する
        if (CurrentTouchingObjectList.Count == 0 || CurrentTouchingObjectList[0].TacState == TacState)
        {
            return;
        }

        var baseDamage = DefaultAttack;
        var finalDamage = (int)(baseDamage / 10.0f);

        if (CurrentTouchingForceList.Count != 0)
        {
            finalDamage /= 2;
        }

        if (CurrentTouchingObjectList[0].TacState != TacState)
        {
            CurrentTouchingObjectList[0].Damaged(finalDamage);

            if (CurrentTouchingObjectList[0].HP < 0)    //0以下の場合
            {
                if (CurrentTouchingObjectList[0].TacState == TacticsState.None) //所属勢力がない場合
                {
                    CurrentTouchingObjectList[0].Occupied(this);                //占領成功！
                    return;
                }

                if (CurrentTouchingObjectList[0].TacState != TacState)          //別勢力の場合
                {
                    CurrentTouchingObjectList[0].DestroyObject();
                    return;
                }
            }
        }
        
    }

    public void Damaged(int value)
    {
        if (!WorldUIManager.Instance.TacForceUIDict.ContainsKey(this))
        {
            return;
        }

        Soldiers -= value;
        WorldUIManager.Instance.TacForceUIDict[this].InstantiateDamageText(-value);

        if (Soldiers <= 0)  //全滅時
        {
            Dead();
        }
    }

    public void Dead()
    {
        if (IsDead) { return; }
        IsDead = true;
        m_NMAgent.isStopped = true;
        m_NMAgent.velocity = Vector3.zero;
        m_HitBox.enabled = false;
        WorldUIManager.Instance.TacForceUIDict[this].SetActiveDefeatAnim();
    }

    public void HealSoldiers(int value)
    {
        Soldiers += value;
    }

    public void ChangeMorale(float value)
    {
        Morale += value;
        
        if (Morale > MaxMorale)
        {
            Morale = MaxMorale;
        }
    }

    public void ChangeMoveSpeed()
    {
        m_NMAgent.speed = FinalSpeed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<TacticsForce>(out var tac))
        {
            if (tac.ThisForceData.OwnerCountry != ThisForceData.OwnerCountry)   //勢力が違う = 敵の場合
            {
                CurrentTouchingForceList.Add(tac);  //現在戦闘中の軍団に加える
            }
        }
        else if (other.TryGetComponent<TacticsFieldObject>(out var obj))
        {
            CurrentTouchingObjectList.Add(obj);     //現在触れているオブジェクトに加える
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<TacticsForce>(out var tac))
        {
            if (CurrentTouchingForceList.Contains(tac))
            {
                CurrentTouchingForceList.Remove(tac);  //現在戦闘中の軍団から外す
            }
        }
        else if (other.TryGetComponent<TacticsFieldObject>(out var obj))
        {
            if (CurrentTouchingObjectList.Contains(obj))   //勢力が違う = 敵の場合
            {
                CurrentTouchingObjectList.Remove(obj);  //現在戦闘中の軍団に加える
            }
        }
    }

    /// <summary>
    /// 現在いるエリアのインデックスを取得
    /// </summary>
    /// <param name="maxDistance"></param>
    /// <returns></returns>
    public int GetCurrentAreaIndex(float maxDistance = 5.0f)
    {
        if (NavMesh.SamplePosition(m_NMAgent.transform.position, out NavMeshHit hit, maxDistance, NavMesh.AllAreas))
        {
            int mask = hit.mask;
            for (int i = 0; i < 32; i++)
            {
                if ((mask & (1 << i)) != 0)
                {
                    return i;
                }
            }
        }
        return -1;
    }

    /// <summary>
    /// 現在いるエリア名を取得
    /// </summary>
    /// <returns></returns>
    public TacticsTerrain GetCurrentArea()
    {
        int index = GetCurrentAreaIndex();
        if (index < 0) return TacticsTerrain.None;

        switch (index)
        {
            case 0:
                FinalSpeed = DefaultSpeed;
                return TacticsTerrain.Ground;
            case 3:
                FinalSpeed = DefaultSpeed * 0.8f;
                return TacticsTerrain.Bush;
            case 4:
                FinalSpeed = DefaultSpeed * 0.5f;
                return TacticsTerrain.River;
        }

        return TacticsTerrain.None;
    }

    /// <summary>
    /// 現在、ターゲット箇所を目指している経路
    /// </summary>
    /// <param name="corners"></param>
    public void DrawWayToTarget(Vector3[] corners, Color color)
    {
        if (TacState == TacticsState.Enemy)
        {
            return;
        }

        if (corners == null || corners.Length < 2)
        {
            ClearWayLine();
            return;
        }

        TacticsLineRenderer.positionCount = corners.Length;

        for (int i = 0; i < corners.Length; i++)
        {
            Vector3 pos = corners[i];
            pos.y = transform.position.y;
            TacticsLineRenderer.SetPosition(i, pos);
        }

        TacticsLineRenderer.startColor = color;
        TacticsLineRenderer.endColor = color;
    }

    /// <summary>
    /// 経路描画用の変数を0にして、経路ラインを消す
    /// </summary>
    public void ClearWayLine()
    {
        TacticsLineRenderer.positionCount = 0;
    }

    /// <summary>
    /// ターゲットとする軍団の位置を更新
    /// </summary>
    public void UpdateTargetForcePosition()
    {
        if (TargetPosition != null)
        {
            TargetPosition = TargetForce.transform.position;
            m_NMAgent.SetDestination(TargetPosition);
        }
    }

    /// <summary>
    /// 遠隔攻撃用範囲内にいる敵のリストを取得
    /// </summary>
    public List<TacticsForce> DetectEnemy()
    {
        List<TacticsForce> forceList = new List<TacticsForce>();    //範囲内の軍団リスト

        float minRadiusSqr = m_DetectionRejectDistance * m_DetectionRejectDistance; //除外する最短半径の距離比較用の二乗値を準備
        float maxRadiusSqr = m_DetectionDistance * m_DetectionDistance;             //最長半径の距離比較用の二乗値を準備

        float cosThreshold = Mathf.Cos((m_DetectionAngle * 0.5f) * Mathf.Deg2Rad);  //角度比較用のコサイン値を準備

        Vector3 ownPos = transform.position;    //プレイヤーの位置
        Vector3 ownFow = transform.forward;     //プレイヤー前方
        ownFow.y = 0;
        ownFow.Normalize();

        var targetList = new List<TacticsForce>();  //相手勢力のリストを取得

        switch (TacState)
        {
            case TacticsState.Player:
                targetList = TacticsBattleManager.Instance.EnemyTacticsForceList;
                break;
            case TacticsState.Enemy:
                targetList = TacticsBattleManager.Instance.PlayerTacticsForceList;
                break;
        }

        foreach (var tacForce in targetList)
        {
            Vector3 directionToTarget = tacForce.transform.position - ownPos;   //相対ベクトルを取得
            directionToTarget.y = 0;

            float sqrDist = directionToTarget.sqrMagnitude;                     //距離判定計算
            if (sqrDist < minRadiusSqr || sqrDist > maxRadiusSqr) continue;

            float dot = Vector3.Dot(ownFow, directionToTarget.normalized);      //角度判定計算
            if (dot >= cosThreshold)
            {
                forceList.Add(tacForce);                                        //角度内だと追加
            }
        }

        forceList.Sort((a, b) =>    //距離順に並び替え(0番が一番近い)
        {
            float distA = (a.transform.position - ownPos).sqrMagnitude;
            float distB = (b.transform.position - ownPos).sqrMagnitude;
            return distA.CompareTo(distB);
        });

        return forceList;
    }

    public void InstantiateEffectiveRectImage()
    {
        m_EffectingRectImage.gameObject.SetActive(true);
        m_EffectingRectImage.transform.localScale = new Vector3(m_DetectionDistance * 2, m_DetectionDistance * 2, 1);

        Texture2D texture = new Texture2D(m_RectImageSize, m_RectImageSize, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;                                                           //境界の引き延ばし防止
        Color[] pixels = new Color[m_RectImageSize * m_RectImageSize];

        Vector2 center = new Vector2(m_RectImageSize / 2, m_RectImageSize / 2);
        float halfAngle = m_DetectionAngle / 2;

        float minRatio = m_DetectionRejectDistance / m_DetectionDistance;

        for (int y = 0; y < m_RectImageSize; y++)
        {
            for (int x = 0; x < m_RectImageSize; x++)
            {
                Vector2 dir = new Vector2(x, y) - center;
                float normalizedDist = dir.magnitude / (m_RectImageSize / 2);

                if (normalizedDist >= minRatio && normalizedDist <= 1)
                {
                    float angle = Vector2.Angle(Vector2.up, dir);

                    if (angle <= halfAngle)
                    {
                        pixels[y * m_RectImageSize + x] = new Color(1f, 0.9f, 0.1f, 0.5f);  //範囲内のピクセル
                        continue;
                    }
                }

                pixels[y * m_RectImageSize + x] = Color.clear;
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();

        m_EffectingRectImage.material.mainTexture = texture;
    }
}