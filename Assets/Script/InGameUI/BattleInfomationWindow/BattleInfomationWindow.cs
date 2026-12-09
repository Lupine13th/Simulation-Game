using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleInfomationWindow : TacticalMenu
{
    [Header("プレイヤーの優勢ゲージ")]
    [SerializeField] private Image m_PlayerGageImage;
    [Header("プレイヤーの兵数")]
    [SerializeField] private TextMeshProUGUI m_PlayerSoldiers;
    [Header("敵の兵数")]
    [SerializeField] private TextMeshProUGUI m_EnemySoldiers;
    [Header("戦闘中の地形イメージ")]
    [SerializeField] private Image m_BattleTerrainImage;
    [Header("プレイヤーポートレート")]
    [SerializeField] private Image m_PlayerPortraitImage;
    [Header("敵ポートレート")]
    [SerializeField] private Image m_EnemyPortraitImage;

    [Header("プレイヤー指揮官攻撃")]
    [SerializeField] private TextMeshProUGUI m_PlayerCommanderAttackText;
    [Header("プレイヤー指揮官防御")]
    [SerializeField] private TextMeshProUGUI m_PlayerCommanderDefenseText;
    [Header("プレイヤー指揮官策謀")]
    [SerializeField] private TextMeshProUGUI m_PlayerCommanderLogiticsText;
    [Header("プレイヤー指揮官補給")]
    [SerializeField] private TextMeshProUGUI m_PlayerCommanderSupplyText;
    [Header("プレイヤー攻撃ダイス")]
    [SerializeField] private TextMeshProUGUI m_PlayerAttackDiceText;
    [Header("プレイヤー防御ダイス")]
    [SerializeField] private TextMeshProUGUI m_PlayerDefenseDiceText;
    [Header("プレイヤー与ダメテキスト")]
    [SerializeField] private TextMeshProUGUI m_PlayerDamageDealtText;
    [Header("プレイヤー被ダメテキスト")]
    [SerializeField] private TextMeshProUGUI m_PlayerDamageTakenText;
    [Header("プレイヤーの1時間における勝利を表すマーク")]
    [SerializeField] private GameObject m_PlayerWinMark;
    [Header("敵指揮官攻撃")]
    [SerializeField] private TextMeshProUGUI m_EnemyCommanderAttackText;
    [Header("敵指揮官防御")]
    [SerializeField] private TextMeshProUGUI m_EnemyCommanderDefenseText;
    [Header("敵指揮官策謀")]
    [SerializeField] private TextMeshProUGUI m_EnemyCommanderLogiticsText;
    [Header("敵指揮官補給")]
    [SerializeField] private TextMeshProUGUI m_EnemyCommanderSupplyText;
    [Header("敵攻撃ダイス")]
    [SerializeField] private TextMeshProUGUI m_EnemyAttackDiceText;
    [Header("敵防御ダイス")]
    [SerializeField] private TextMeshProUGUI m_EnemyDefenseDiceText;
    [Header("敵与ダメテキスト")]
    [SerializeField] private TextMeshProUGUI m_EnemyDamageDealtText;
    [Header("敵被ダメテキスト")]
    [SerializeField] private TextMeshProUGUI m_EnemyDamageTakenText;
    [Header("敵の1時間における勝利を表すマーク")]
    [SerializeField] private GameObject m_EnemyWinMark;

    [Header("-----ログ-----")]
    [Header("ログのプレファブ")]
    [SerializeField] private AnalysisLog m_LogPrefab;
    [Header("ログのプレファブ")]
    [SerializeField] private Transform m_LogParent;

    public List<AnalysisLog> LogList { get; private set; } = new List<AnalysisLog>();

    private const float kMaxPlayerGageWidth = 580f;

    private WorldSpaceUI_Battle m_SelectingBattle; 

    public void Init(WorldSpaceUI_Battle selectBattle)
    {
        m_SelectingBattle = selectBattle;

        UpdateUI();
    }

    public void UpdateUI()
    {
        if (m_SelectingBattle == null)
        {
            return;
        }

        Force playerForce = m_SelectingBattle.PlayerForceGroup.GetListHead();
        Force enemyForce = m_SelectingBattle.EnemyForceGroup.GetListHead();
        BattleLog currentPLog;                                              //現在映しているバトルログリスト
        BattleLog currentELog;                                              //現在映しているバトルログリスト

        if (playerForce.BattleLogList.Count != 0)
        {
            currentPLog = playerForce.BattleLogList[playerForce.BattleLogList.Count - 1];
        }
        else
        {
            return;
        }

        if (enemyForce.BattleLogList.Count != 0)
        {
            currentELog = enemyForce.BattleLogList[enemyForce.BattleLogList.Count - 1];
        }
        else
        {
            return;
        }

        m_PlayerGageImage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, kMaxPlayerGageWidth * ((float)m_SelectingBattle.PlayerForceGroup.AllSoldier / (float)(m_SelectingBattle.PlayerForceGroup.AllSoldier + m_SelectingBattle.EnemyForceGroup.AllSoldier)));

        m_PlayerSoldiers.SetText(m_SelectingBattle.PlayerForceGroup.AllSoldier.ToString()); //味方の全兵力
        m_EnemySoldiers.SetText(m_SelectingBattle.EnemyForceGroup.AllSoldier.ToString());  //敵の全兵力

        m_BattleTerrainImage.sprite = m_SelectingBattle.PlayerForceGroup.AttackingState.TerrainUI;  //戦闘中の地形

        m_PlayerPortraitImage.sprite = playerForce.Commander.Portrait;  //ポートレート割り当て
        m_EnemyPortraitImage.sprite = playerForce.Commander.Portrait;

        var totalPlayerDamageDealt = currentPLog.damage;
        var totalEnemyDamageDealt = currentPLog.takenDamage;
        totalPlayerDamageDealt += currentELog.takenDamage;
        totalEnemyDamageDealt += currentELog.damage;

        //--------------------プレイヤー側情報--------------------

        m_PlayerCommanderAttackText.SetText(currentPLog.commander.Attack.ToString());       //指揮官攻撃
        m_PlayerCommanderDefenseText.SetText(currentPLog.commander.Defense.ToString());     //指揮官防御
        m_PlayerCommanderLogiticsText.SetText(currentPLog.commander.Logitics.ToString());   //指揮官策謀
        m_PlayerCommanderSupplyText.SetText(currentPLog.commander.Supply.ToString());       //指揮官補給
        m_PlayerAttackDiceText.SetText(currentPLog.dice01.Item1.ToString());                //攻撃ダイス
        m_PlayerDefenseDiceText.SetText(currentPLog.dice01.Item2.ToString());               //防御ダイス
        m_PlayerDamageDealtText.SetText(totalPlayerDamageDealt.ToString());               //与ダメージ
        m_PlayerDamageTakenText.SetText(m_SelectingBattle.PlayerDeathCount.ToString());               //被ダメージ

        //--------------------プレイヤー側情報END--------------------


        //--------------------敵側情報--------------------

        m_EnemyCommanderAttackText.SetText(currentELog.commander.Attack.ToString());        //指揮官攻撃
        m_EnemyCommanderDefenseText.SetText(currentELog.commander.Defense.ToString());      //指揮官防御
        m_EnemyCommanderLogiticsText.SetText(currentELog.commander.Logitics.ToString());    //指揮官策謀
        m_EnemyCommanderSupplyText.SetText(currentELog.commander.Supply.ToString());        //指揮官補給
        m_EnemyAttackDiceText.SetText(currentELog.dice01.Item1.ToString());                 //攻撃ダイス
        m_EnemyDefenseDiceText.SetText(currentELog.dice01.Item2.ToString());                //防御ダイス
        m_EnemyDamageDealtText.SetText(totalEnemyDamageDealt.ToString());                 //与ダメージ
        m_EnemyDamageTakenText.SetText(m_SelectingBattle.EnemyDeathCount.ToString());                 //被ダメージ

        //--------------------敵側情報END--------------------
    }

    public void End()
    {
        m_SelectingBattle = null;
    }
}
