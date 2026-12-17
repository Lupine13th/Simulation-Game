using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleInfomationWindow : TacticalMenuBase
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
    [Header("プレイヤー兵士イメージ")]
    [SerializeField] private Image m_PlayerSoldiersImage;
    [Header("敵兵士イメージ")]
    [SerializeField] private Image m_EnemySoldiersImage;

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
    [Header("ログの親")]
    [SerializeField] private Transform m_LogParent;
    [Header("ログの横にいる教官")]
    [SerializeField] private Image m_LogL_E_Tips;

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

        m_PlayerSoldiersImage.sprite = BattleSystemManager.Instance.SoldiersTextureDict[playerForce.ForceType]; //兵士テクスチャも割り当て
        m_EnemySoldiersImage.sprite = BattleSystemManager.Instance.SoldiersTextureDict[enemyForce.ForceType];   //兵士テクスチャも割り当て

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
        m_PlayerDamageDealtText.SetText(totalPlayerDamageDealt.ToString());                 //与ダメージ
        m_PlayerDamageTakenText.SetText(m_SelectingBattle.PlayerDeathCount.ToString());     //与ダメージ

        //--------------------プレイヤー側情報END--------------------


        //--------------------敵側情報--------------------

        m_EnemyCommanderAttackText.SetText(currentELog.commander.Attack.ToString());        //指揮官攻撃
        m_EnemyCommanderDefenseText.SetText(currentELog.commander.Defense.ToString());      //指揮官防御
        m_EnemyCommanderLogiticsText.SetText(currentELog.commander.Logitics.ToString());    //指揮官策謀
        m_EnemyCommanderSupplyText.SetText(currentELog.commander.Supply.ToString());        //指揮官補給
        m_EnemyAttackDiceText.SetText(currentELog.dice01.Item1.ToString());                 //攻撃ダイス
        m_EnemyDefenseDiceText.SetText(currentELog.dice01.Item2.ToString());                //防御ダイス
        m_EnemyDamageDealtText.SetText(totalEnemyDamageDealt.ToString());                   //与ダメージ
        m_EnemyDamageTakenText.SetText(m_SelectingBattle.EnemyDeathCount.ToString());      //与ダメージ

        //--------------------敵側情報END--------------------


        //--------------------戦況分析ログ--------------------

        var validLogList = new List<LogType>();
        var validLogDataList = new List<LogData>();

        if (playerForce.Commander.OwnCulture.comBuff.buffTarget == playerForce.ForceType)   //指揮官の民族特性と兵科の相性
        {
            validLogList.Add(LogType.CommanderCulture_Good);
        }
        else
        {
            validLogList.Add(LogType.CommanderCulture_Bad);
        }

        if (playerForce.Commander.OwnCharacteristic.buff.buffTarget == playerForce.ForceType)   //指揮官の特性と兵科の相性
        {
            validLogList.Add(LogType.CommanderCharacteristic_Good);
        }
        else
        {
            validLogList.Add(LogType.CommanderCharacteristic_Bad);
        }

        if (playerForce.Commander.OwnCulture.solBuff.buffTarget == playerForce.ForceType)   //兵士の民族特性と兵科の相性
        {
            validLogList.Add(LogType.SoldierCulture_Good);
        }
        else
        {
            validLogList.Add(LogType.SoldierCulture_Bad);
        }

        if (playerForce.BelongGroup.CalculateSupportDamage() != 0)  //味方に砲兵支援がついている
        {
            validLogList.Add(LogType.PlayerCanon);
        }

        if (enemyForce.Commander.OwnCulture.comBuff.buffTarget == enemyForce.ForceType) //敵の指揮官民族と軍団の相性がいい
        {
            validLogList.Add(LogType.EnemyCommanderCulture);
        }

        if (enemyForce.Commander.OwnCharacteristic.buff.buffTarget == enemyForce.ForceType) //敵の指揮官特性と軍団の相性がいい
        {
            validLogList.Add(LogType.EnemyCharacteristic);
        }

        if (enemyForce.Commander.OwnCulture.solBuff.buffTarget == enemyForce.ForceType) //敵の兵士民族と軍団の相性がいい
        {
            validLogList.Add(LogType.EnemySoldierCulture);
        }

        foreach (var log in validLogList)
        {
            validLogDataList.Add(BattleSystemManager.Instance.BattleAnalysisDict[log]);
        }

        validLogDataList.Sort((a, b) => a.priority.CompareTo(b.priority));

        SetLog(validLogDataList);
        //--------------------戦況分析ログEND--------------------
    }

    public void SetLog(List<LogData> list)
    {
        var goodCount = 0;
        var badCount = 0;

        for (int i = 0; i < LogList.Count; i++)
        {
            Destroy(LogList[i].gameObject);
            Destroy(LogList[i]);
        }

        LogList.Clear();

        for (int i = 0; i < 3; i++)
        {
            if (list.Count > i)
            {
                var log = Instantiate(m_LogPrefab, m_LogParent);
                log.SetLog(list[i]);
                if (list[i].isGood)
                {
                    goodCount++;
                }
                else
                {
                    badCount++;
                }
                LogList.Add(log);
            }
        }

        if (goodCount >= badCount)  //良いログが悪いログの数以上
        {
            m_LogL_E_Tips.sprite = BattleSystemManager.Instance.L_E_TipsTextureDict[L_E_Tips.Happy];    //教官が喜んでいる画像に
        }
        else
        {
            m_LogL_E_Tips.sprite = BattleSystemManager.Instance.L_E_TipsTextureDict[L_E_Tips.Angry];    //教官が喜んでいる画像に
        }
    }

    public void End()
    {
        m_SelectingBattle = null;
    }
}
