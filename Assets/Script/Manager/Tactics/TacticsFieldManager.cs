using System.Collections.Generic;
using UnityEngine;

public enum TacticsState
{
    None,
    Player,
    Enemy
}

public class TacticsFieldManager : SingletonManager<TacticsFieldManager>
{
    [Header("プレイヤー側の軍団がリスポーンする位置のリスト")]
    [SerializeField] private List<Transform> m_PlayerForcesRespornPosList = new List<Transform>();
    [Header("敵側の軍団がリスポーンする位置のリスト")]
    [SerializeField] private List<Transform> m_EnemyForcesRespornPosList = new List<Transform>();
    [Header("プレイヤー軍団のヒエラルキー上の親")]
    [SerializeField] private Transform m_PlayerForceParent;
    [Header("敵軍団のヒエラルキー上の親")]
    [SerializeField] private Transform m_EnemyForceParent;
    [Header("オブジェクトのリスト")]
    [SerializeField] private List<TacticsFieldObject> m_TacticsObjectList = new List<TacticsFieldObject>();

    private float m_TacticsBattleRefreshCount = 0.0f;
    private const float kTacticsBattleRefreshCount = 0.5f;

    private float m_AIThinkingCount = 0.0f;
    private const float kAIThinkingCount = 5.0f;

    private bool m_ActiveFlame = true;

    public bool NowPlaying { get; private set; } = false;

    public List<Transform> PlayerForcesRespornPosList => m_PlayerForcesRespornPosList;
    public List<Transform> EnemyForcesRespornPosList => m_EnemyForcesRespornPosList;
    public Transform PlayerParent => m_PlayerForceParent;
    public Transform EnemyParent => m_EnemyForceParent;
    public List<TacticsFieldObject> TacticsObjectList => m_TacticsObjectList;

    private void Start()
    {
        
    }


    private void Update()
    {
        if (BattleSystemManager.Instance.ActiveCamera == ActiveCameraState.Tactics)
        {
            if (NowPlaying)
            {
                m_TacticsBattleRefreshCount += Time.deltaTime;
                m_AIThinkingCount += Time.deltaTime;
            }

            if (m_TacticsBattleRefreshCount > kTacticsBattleRefreshCount)
            {
                m_TacticsBattleRefreshCount = 0;
                UpdateTacticsField();
            }

            if (m_AIThinkingCount > kAIThinkingCount)
            {
                m_AIThinkingCount = 0;
                UpdateAIThinking();
            }
        }

        m_ActiveFlame = !m_ActiveFlame;

        if (m_ActiveFlame)
        {
            if (TacticsBattleManager.Instance.CurrentSelectingForce != null)
            {
                TacticsBattleManager.Instance.DrawPredictWayToPointer();
            }
        }
    }

    /// <summary>
    /// フィールド情報更新
    /// </summary>
    public void UpdateTacticsField()
    {
        foreach (var force in TacticsBattleManager.Instance.PlayerTacticsForceList)
        {
            if (force.IsDead)
            {
                continue;
            }

            force.Battle();
            force.Break();
            if (force.CurrentDamageRect == null && force.HasCanon && force.CurrentTouchingForceList.Count == 0) //遠隔攻撃可能ならば
            {
                force.CanonShoot();
            }
            force.ChangeMorale(0.5f);
        }

        foreach (var force in TacticsBattleManager.Instance.EnemyTacticsForceList)
        {
            if (force.IsDead)
            {
                continue;
            }

            force.Battle();
            force.Break();
            if (force.CurrentDamageRect == null && force.HasCanon && force.CurrentTouchingForceList.Count == 0) //遠隔攻撃可能ならば
            {
                force.CanonShoot();
            }
            force.ChangeMorale(0.5f);
        }

        foreach (var obj in m_TacticsObjectList)    //建造物ごとの効果を発動する
        {
            obj.Effect();
        }
    }

    /// <summary>
    /// AI思考更新
    /// </summary>
    public void UpdateAIThinking()
    {
        foreach (var force in TacticsBattleManager.Instance.EnemyTacticsForceList)  //敵軍団だけAI思考を回す
        {
            if (force.IsDead)
            {
                continue;
            }

            force.AIThinking();
        }
    }

    /// <summary>
    /// 再生・停止の切り替え
    /// </summary>
    /// <param name="on"></param>
    public void ChangePlaying(bool on)
    {
        switch (on)
        {
            case true:
                foreach (var force in TacticsBattleManager.Instance.PlayerTacticsForceList)
                {
                    force.NMAgent.isStopped = false;
                }

                foreach (var force in TacticsBattleManager.Instance.EnemyTacticsForceList)
                {
                    force.NMAgent.isStopped = false;
                }
                break;
            case false:
                foreach (var force in TacticsBattleManager.Instance.PlayerTacticsForceList)
                {
                    force.NMAgent.isStopped = true;
                    force.NMAgent.velocity = Vector3.zero;
                }

                foreach (var force in TacticsBattleManager.Instance.EnemyTacticsForceList)
                {
                    force.NMAgent.isStopped = true;
                    force.NMAgent.velocity = Vector3.zero;
                }
                break;
        }

        NowPlaying = on;
        TacticsBattleManager.Instance.TimerUI.ChangeTimerUI(on);
    }
}
