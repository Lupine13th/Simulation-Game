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
            m_TacticsBattleRefreshCount += Time.deltaTime;

            if (m_TacticsBattleRefreshCount > kTacticsBattleRefreshCount)
            {
                m_TacticsBattleRefreshCount = 0;
                UpdateTacticsField();
            }

            m_AIThinkingCount += Time.deltaTime;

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
            force.Battle();
            force.Break();
            force.ChangeMorale(0.5f);
        }

        foreach (var force in TacticsBattleManager.Instance.EnemyTacticsForceList)
        {
            force.Battle();
            force.Break();
            force.ChangeMorale(0.5f);
        }
    }

    /// <summary>
    /// AI思考更新
    /// </summary>
    public void UpdateAIThinking()
    {
        foreach (var force in TacticsBattleManager.Instance.EnemyTacticsForceList)  //敵軍団だけAI思考を回す
        {
            force.AIThinking();
        }
    }
}
