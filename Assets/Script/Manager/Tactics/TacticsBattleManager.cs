using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static Unity.Collections.AllocatorManager;
using static UnityEngine.UI.GridLayoutGroup;

[Serializable]
public struct DebugForceTemplate
{
    public ForceType type;
    public int soldiers;
}

public class TacticsBattleManager : SingletonManager<TacticsBattleManager>
{
    [Header("プレイヤーの軍団数(５まで)")]
    [SerializeField] private int m_PlayerForceCount;
    [Header("敵の軍団数(５まで)")]
    [SerializeField] private int m_EnemyForceCount;
    [Header("プレイヤー軍団のステータスリスト")]
    [SerializeField] private List<DebugForceTemplate> m_PlayerForceStatus;
    [Header("敵軍団のステータスリスト")]
    [SerializeField] private List<DebugForceTemplate> m_EnemyForceStatus;
    [Header("プレイヤー側の戦術バトルの戦闘モデルのプレファブ")]
    [SerializeField] private TacticsForce m_PlayerTacticsForcePrefab;
    [Header("敵側の戦術バトルの戦闘モデルのプレファブ")]
    [SerializeField] private TacticsForce m_EnemyTacticsForcePrefab;
    [Header("戦術バトルの地面レイヤー")]
    [SerializeField] private LayerMask m_GroundLayer;
    [Header("戦術バトルの軍団レイヤー")]
    [SerializeField] private LayerMask m_TacForceLayer;
    [Header("戦術バトルのワールドUIレイヤー")]
    [SerializeField] private LayerMask m_WorldUILayer;
    [Header("予想ルート")]
    [SerializeField] private LineRenderer m_PredictWayLine;
    [Header("攻撃範囲プレファブの親")]
    [SerializeField] private Transform m_DamageRectParent;
    [Header("攻撃範囲プレファブ")]
    [SerializeField] private DamageRect m_DamageRectPrefab;
    [Header("タイマーUI")]
    [SerializeField] private TacticsTimerUI m_TimerUI;
    [Header("プレイヤーの所有する軍団UIプレファブ")]
    [SerializeField] private TacForceUI m_TacForceUIPrefab;
    [Header("プレイヤーの所有する軍団UIの親")]
    [SerializeField] private Transform m_TacForceUIParent;
    [Header("戦術バトルのリザルト用UI")]
    [SerializeField] private TacticsBattleResult m_TacticsResult;

    private float m_ActiveCount = 0;

    private const float kMaxRayDistance = 500f;

    private const float kActiveCount = 0.25f;

    private CountryData m_DebugCountryData;

    private NavMeshPath m_PredictPath;

    /// <summary>
    /// プレイヤー側がこの戦場に連れてきた軍団リスト
    /// </summary>
    public List<Force> PlayerForceList { get; private set; } = new List<Force>();
    /// <summary>
    /// 敵側がこの戦場に連れてきた軍団リスト
    /// </summary>
    public List<Force> EnemyForceList { get; private set; } = new List<Force>();
    /// <summary>
    /// この戦場にいるプレイヤー軍団リスト
    /// </summary>
    public List<TacticsForce> PlayerTacticsForceList { get; private set; } = new List<TacticsForce>();
    /// <summary>
    /// この戦場にいる敵軍団リスト
    /// </summary>
    public List<TacticsForce> EnemyTacticsForceList { get; private set; } = new List<TacticsForce>();
    /// <summary>
    /// 軍団UIの辞書型
    /// </summary>
    public Dictionary<TacticsForce, TacForceUI> TacForceUIDict { get; private set; } = new Dictionary<TacticsForce, TacForceUI>();
    
    /// <summary>
    /// 現在選択中の軍団
    /// </summary>
    public TacticsForce CurrentSelectingForce {  get; private set; }

    public int PlayerBaseCount { get; private set; }
    public int EnemyBaseCount { get; private set; }
    public int BrokenPlayerBaseCount { get; private set; }
    public int BrokenEnemyBaseCount { get; private set; }
    public int PlayerForceCount { get; private set; }
    public int EnemyForceCount { get; private set; }
    public int DefeatPlayerForceCount { get; private set; }
    public int DefeatEnemyForceCount { get; private set; }

    public DamageRect DamageRectPrefab => m_DamageRectPrefab;
    public Transform DamageRectParent => m_DamageRectParent;
    public TacticsTimerUI TimerUI => m_TimerUI;

    public void DebugInit()
    {
        //ほんとはGameManagerから軍団情報を取得するが、制作途中は自家生産する

        for (int i = 0; i < m_PlayerForceCount; i++)    //プレイヤー軍団情報生成
        {
            Force force = new Force();
            ForceData data = new ForceData();

            data = BattleSystemManager.Instance.SetEnlistData(m_PlayerForceStatus[i].type);
            data.Soldiers = m_PlayerForceStatus[i].soldiers;
            data.MaxSoldiers = m_PlayerForceStatus[i].soldiers;
            data.OwnerCountry = BattleSystemManager.Instance.PlayerCountry;

            force.SetForceData(data);

            CommanderData commanderData = new CommanderData();
            commanderData.Init();
            commanderData.SetPortrait(BattleSystemManager.Instance.PlayerCountry.GetRandomCommanderPortrait());       //ランダムなポートレートを割り当て

            force.SetCommander(commanderData);

            PlayerForceList.Add(force);
        }

        m_DebugCountryData = FieldManager.Instance.CountryList[1];

        for (int i = 0; i < m_EnemyForceCount; i++) //敵軍団情報生成
        {
            Force force = new Force();
            ForceData data = new ForceData();

            data = BattleSystemManager.Instance.SetEnlistData(m_EnemyForceStatus[i].type);
            data.Soldiers = m_EnemyForceStatus[i].soldiers;
            data.MaxSoldiers = m_EnemyForceStatus[i].soldiers;
            data.OwnerCountry = m_DebugCountryData;

            force.SetForceData(data);

            CommanderData commanderData = new CommanderData();
            commanderData.Init();
            commanderData.SetPortrait(BattleSystemManager.Instance.PlayerCountry.GetRandomCommanderPortrait());       //ランダムなポートレートを割り当て

            force.SetCommander(commanderData);

            EnemyForceList.Add(force);
        }
    }

    private void Start()
    {
        m_PredictPath = new NavMeshPath();

        m_PredictWayLine.widthMultiplier = 1.0f;
        m_PredictWayLine.startWidth = 2.0f;
        m_PredictWayLine.endWidth = 2.0f;
    }

    private void Update()
    {
        if (CurrentSelectingForce != null)
        {
            m_ActiveCount += Time.deltaTime;

            if (kActiveCount < m_ActiveCount)
            {
                if (CurrentSelectingForce.HasCanon)
                {
                    CurrentSelectingForce.InstantiateEffectiveRectImage();
                }

                m_ActiveCount = 0;
            }
        }
    }

    /// <summary>
    /// 戦術バトルを開始する
    /// </summary>
    /// <param name="playerForces"></param>
    /// <param name="enemyForces"></param>
    public void StartTacticsBattle(List<Force> playerForces, List<Force> enemyForces)
    {
        BattleSystemManager.Instance.ChangeFieldCameraOrTacticsCamera(ActiveCameraState.Tactics);
        BattleSystemManager.Instance.InGameUIParent.SetActive(false);
        BattleSystemManager.Instance.TacticsUIParent.SetActive(true);

        PlayerBaseCount = 0;
        BrokenPlayerBaseCount = 0;
        EnemyBaseCount = 0;
        BrokenEnemyBaseCount = 0;

        PlayerForceList = playerForces;
        EnemyForceList = enemyForces;

        for (int i = 0; i < m_PlayerForceCount; i++)    //プレイヤー戦術バトル用モデル生成
        {
            var tacForce = Instantiate(m_PlayerTacticsForcePrefab, TacticsFieldManager.Instance.PlayerForcesRespornPosList[i].position, Quaternion.identity, TacticsFieldManager.Instance.PlayerParent);
            tacForce.SetForceData(PlayerForceList[i], TacticsState.Player);
            PlayerTacticsForceList.Add(tacForce);

            WorldUIManager.Instance.InstantiateTacForceUI(tacForce);                //ワールドUI生成

            var tacForceUi = Instantiate(m_TacForceUIPrefab, m_TacForceUIParent);   //プレイヤー用UIを生成
            tacForceUi.SetDataUI(tacForce);

            TacForceUIDict[tacForce] = tacForceUi;                                  //辞書型に収納
        }

        for (int i = 0; i < m_EnemyForceCount; i++)    //敵戦術バトル用モデル生成
        {
            var tacForce = Instantiate(m_EnemyTacticsForcePrefab, TacticsFieldManager.Instance.EnemyForcesRespornPosList[i].position, Quaternion.identity, TacticsFieldManager.Instance.EnemyParent);
            tacForce.SetForceData(EnemyForceList[i], TacticsState.Enemy);
            EnemyTacticsForceList.Add(tacForce);

            WorldUIManager.Instance.InstantiateTacForceUI(tacForce);
        }

        foreach (var obj in TacticsFieldManager.Instance.TacticsObjectList)
        {
            WorldUIManager.Instance.InstantiateTacObjectUI(obj);

            if (obj is SupplyBase)
            {
                switch (obj.TacState)
                {
                    case TacticsState.Player:
                        PlayerBaseCount++;
                        break;
                    case TacticsState.Enemy:
                        EnemyBaseCount++;
                        break;
                }
            }
        }

        TacticsFieldManager.Instance.ChangePlaying(false);
    }

    /// <summary>
    /// 選択中の軍団を設定
    /// </summary>
    /// <param name="tacForce"></param>
    public void SetSelectingTacForce(WorldSpaceUI_TacForce ui)
    {
        if (CurrentSelectingForce != null)  //既に選択中だった場合、
        {
            WorldUIManager.Instance.TacForceUIDict[CurrentSelectingForce].ChangeSelectingImage(false);              //そっちの選択中イメージを消す
            WorldUIManager.Instance.TacForceUIDict[CurrentSelectingForce].ClickableRect.gameObject.SetActive(true); //クリック範囲を再起動
        }

        CurrentSelectingForce = ui.TacForceData;
        ui.ChangeSelectingImage(true);
        ui.ClickableRect.gameObject.SetActive(false);   //クリック当たり判定削除
    }

    /// <summary>
    /// 選択中の軍団を無くす
    /// </summary>
    /// <param name="tacForce"></param>
    public void RemoveSelectingTacForce()
    {
        if (CurrentSelectingForce != null)  //既に選択中だった場合、
        {
            CurrentSelectingForce.EffectingRectImage.gameObject.SetActive(false);
            WorldUIManager.Instance.TacForceUIDict[CurrentSelectingForce].ChangeSelectingImage(false);  //そっちの選択中イメージを消す
            WorldUIManager.Instance.TacForceUIDict[CurrentSelectingForce].CloseLargeUI();               //展開中のUIを閉じる
            WorldUIManager.Instance.TacForceUIDict[CurrentSelectingForce].ClickableRect.gameObject.SetActive(true); //クリック範囲を再起動
        }

        CurrentSelectingForce = null;
    }

    /// <summary>
    /// 選択中の軍団に行き先を指示する
    /// </summary>
    public void OrderMoveToClickPos()
    {
        if (EventSystem.current != null && BattleSystemManager.Instance.IsPointerOverUI() || CurrentSelectingForce == null)
        {
            return;
        }

        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, kMaxRayDistance, m_GroundLayer, QueryTriggerInteraction.Ignore))  //戦術マップの地面に触れていれば
        {
            CurrentSelectingForce.MoveToMarker(hit.point);  //その箇所に移動指示を出す

            RemoveSelectingTacForce();
        }
        else if (Physics.Raycast(ray, out hit, kMaxRayDistance, m_TacForceLayer, QueryTriggerInteraction.Ignore))   //敵軍団にタップした場合
        {
            if (hit.collider.TryGetComponent<TacticsForce>(out var force) && force.TacState == TacticsState.Enemy)  //敵軍団かも判定
            {
                CurrentSelectingForce.MoveToTacForce(force);  //その軍団をターゲットとして追跡を始める

                RemoveSelectingTacForce();
            }
        }
        else if (Physics.Raycast(ray, out hit, kMaxRayDistance, m_WorldUILayer, QueryTriggerInteraction.Ignore))   //敵軍団UIにタップした場合
        {
            if (hit.collider.TryGetComponent<WorldSpaceUI_TacForce>(out var ui) && ui.TacForceData.TacState == TacticsState.Enemy)  //敵軍団かも判定
            {
                CurrentSelectingForce.MoveToTacForce(ui.TacForceData);  //その軍団をターゲットとして追跡を始める

                RemoveSelectingTacForce();
            }
        }
    }

    /// <summary>
    /// ワールドUIをクリックして追跡する敵軍団を指定する
    /// </summary>
    public void OrderMoveToClickTacForceWorldUI(WorldSpaceUI_TacForce ui)
    {
        if (ui.TacForceData.TacState == TacticsState.Enemy && CurrentSelectingForce != null)  //敵軍団かも判定
        {
            CurrentSelectingForce.MoveToTacForce(ui.TacForceData);  //その軍団をターゲットとして追跡を始める

            RemoveSelectingTacForce();
        }
    }

    /// <summary>
    /// 選択中の軍団の予想ルートを表示する
    /// </summary>
    public void DrawPredictWayToPointer()
    {
        if (EventSystem.current != null && BattleSystemManager.Instance.IsPointerOverUI() || CurrentSelectingForce == null)
        {
            return;
        }

        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, kMaxRayDistance, m_GroundLayer, QueryTriggerInteraction.Ignore))  //戦術マップの地面に触れていれば
        {
            if (NavMesh.CalculatePath(CurrentSelectingForce.transform.position, hit.point, CurrentSelectingForce.NMAgent.areaMask, m_PredictPath))
            {
                m_PredictWayLine.positionCount = m_PredictPath.corners.Length;

                for (int i = 0; i < m_PredictPath.corners.Length; i++)
                {
                    Vector3 pos = m_PredictPath.corners[i];
                    pos.y = CurrentSelectingForce.transform.position.y;
                    m_PredictWayLine.SetPosition(i, pos);
                }

                m_PredictWayLine.startColor = Color.yellow;
                m_PredictWayLine.endColor = Color.yellow;
            }
        }
    }

    public void ClearPredictWay()
    {
        m_PredictWayLine.positionCount = 0;
    }

    /// <summary>
    /// 破壊カウントを加算
    /// </summary>
    /// <param name="tacstate"></param>
    public void AddBrokenBaseCount(TacticsState tacstate)
    {
        switch (tacstate)
        {
            case TacticsState.None:
                break;
            case TacticsState.Player:
                BrokenPlayerBaseCount++;
                if (BrokenPlayerBaseCount >= PlayerBaseCount)   //存在数と破壊数が同じになれば
                {
                    TacticsBattleEnd(TacticsState.Enemy);       //敵の勝利
                }
                break;
            case TacticsState.Enemy:
                BrokenEnemyBaseCount++;
                if (BrokenEnemyBaseCount >= EnemyBaseCount)     //存在数と破壊数が同じになれば
                {
                    TacticsBattleEnd(TacticsState.Player);       //プレイヤーの勝利
                }
                break;
        }
    }

    /// <summary>
    /// 撃破カウントを加算
    /// </summary>
    /// <param name="tacstate"></param>
    public void AddDefeatForceCount(TacticsState tacstate)
    {
        switch (tacstate)
        {
            case TacticsState.None:
                break;
            case TacticsState.Player:
                DefeatPlayerForceCount++;
                if (DefeatPlayerForceCount >= PlayerForceCount)   //存在数と破壊数が同じになれば
                {
                    TacticsBattleEnd(TacticsState.Enemy);       //敵の勝利
                }
                break;
            case TacticsState.Enemy:
                DefeatEnemyForceCount++;
                if (DefeatEnemyForceCount >= EnemyForceCount)     //存在数と破壊数が同じになれば
                {
                    TacticsBattleEnd(TacticsState.Player);       //プレイヤーの勝利
                }
                break;
        }
    }

    /// <summary>
    /// 戦術バトル終了
    /// </summary>
    /// <param name="winner"></param>
    public void TacticsBattleEnd(TacticsState winner)
    {
        TacticsFieldManager.Instance.ChangePlaying(false);
        m_TacticsResult.gameObject.SetActive(true);
        m_TacticsResult.SetResultData(winner);
    }

    /// <summary>
    /// 元の軍団データから戦術バトルの軍団データを返す
    /// </summary>
    /// <param name="force"></param>
    /// <param name="state"></param>
    /// <returns></returns>
    public TacticsForce GetTacForceDataFromForceData(Force force, TacticsState state)
    {
        var tacList = new List<TacticsForce>();

        switch (state)
        {
            case TacticsState.None:
                break;
            case TacticsState.Player:
                tacList = PlayerTacticsForceList;
                break;
            case TacticsState.Enemy:
                tacList = EnemyTacticsForceList;
                break;
        }

        foreach (var tac in tacList)
        {
            if (tac.ThisForceData == force) //もし一致する軍団が有れば
            {
                return tac;                 //それを返す
            }
        }

        return null;
    }
}
