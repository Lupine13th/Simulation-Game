using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class WorldSpaceUI_Battle : MonoBehaviour
{
    [Header("プレイヤー側の旗")]
    [SerializeField] private Image m_PlayerFlagImage;
    [Header("プレイヤー側の指揮官ポートレート")]
    [SerializeField] private Image m_PlayerCommanderImage;
    [Header("プレイヤー側の総兵力テキスト")]
    [SerializeField] private TextMeshProUGUI m_PlayerAllSoldierText;
    [Header("プレイヤー側の予定ダメージ")]
    [SerializeField] private TextMeshProUGUI m_PlayerAttackText;
    [Header("プレイヤー側の支援攻撃マーク")]
    [SerializeField] private GameObject m_PlayerSupportMark;
    [Header("敵側の旗")]
    [SerializeField] private Image m_EnemyFlagImage;
    [Header("敵側の指揮官ポートレート")]
    [SerializeField] private Image m_EnemyCommanderImage;
    [Header("敵側の総兵力テキスト")]
    [SerializeField] private TextMeshProUGUI m_EnemyAllSoldierText;
    [Header("敵側の予定ダメージ")]
    [SerializeField] private TextMeshProUGUI m_EnemyAttackText;
    [Header("敵側の支援攻撃マーク")]
    [SerializeField] private GameObject m_EnemySupportMark;
    [Header("プレイヤー側の旗(小)")]
    [SerializeField] private Image m_SmallPlayerFlagImage;
    [Header("敵側の旗(小)")]
    [SerializeField] private Image m_SmallEnemyFlagImage;
    [Header("優勢ゲージ(緑)")]
    [SerializeField] private Image m_LargePlayerAdvantageImage;
    [Header("優勢ゲージ(赤)")]
    [SerializeField] private Image m_LargeEnemyAdvantageImage;
    [Header("優勢ゲージ(緑)(小)")]
    [SerializeField] private Image m_SmallPlayerAdvantageImage;
    [Header("優勢ゲージ(赤)(小)")]
    [SerializeField] private Image m_SmallEnemyAdvantageImage;
    [Header("大きいUI")]
    [SerializeField] private GameObject m_LargeUI;
    [Header("小さいUI")]
    [SerializeField] private GameObject m_SmallUI;
    [Header("大きいボタン")]
    [SerializeField] private CustomButton m_LargeButton;
    [Header("小さいボタン")]
    [SerializeField] private CustomButton m_SmallButton;

    public ForceGroup PlayerForceGroup { get; private set; }
    public ForceGroup EnemyForceGroup { get; private set; }
    public RectTransform PlayerRect { get; private set; }
    public RectTransform EnemyRect { get; private set; }
    public Vector3 MidPos { get; private set; }

    public int PlayerDeathCount { get; private set; } = 0;

    public int EnemyDeathCount { get; private set; } = 0;

    /// <summary>
    /// プレイヤーがどれくらい優勢か
    /// </summary>
    public float PlayerAdvantagePercent { get; private set; }

    private const float kMaxAdvantageGageWidth = 450.0f;

    private void Awake()
    {
        m_LargeButton.onHover.AddListener(() => ChangeUISize(true));
        m_LargeButton.onClick.AddListener(() => OpenBattleInfo());
        m_LargeButton.onHoverExit.AddListener(() => ChangeUISize(false));
        m_SmallButton.onHover.AddListener(() => ChangeUISize(true));
        m_SmallButton.onHoverExit.AddListener(() => ChangeUISize(false));
    }

    private void LateUpdate()
    {
        UpdateUI();
    }

    /// <summary>
    /// 生成時の処理
    /// </summary>
    /// <param name="playerGroup"></param>
    /// <param name="enemyGroup"></param>
    public void Init(ForceGroup playerGroup, ForceGroup enemyGroup)
    {
        PlayerForceGroup = playerGroup;
        EnemyForceGroup = enemyGroup;

        PlayerRect = WorldUIManager.Instance.ForceUIDict[playerGroup].GetComponent<RectTransform>();
        EnemyRect = WorldUIManager.Instance.ForceUIDict[enemyGroup].GetComponent<RectTransform>();

        MidPos = new Vector3((PlayerRect.localPosition.x + EnemyRect.localPosition.x) / 2, (PlayerRect.localPosition.y + EnemyRect.localPosition.y) / 2, (PlayerRect.localPosition.z + EnemyRect.localPosition.z) / 2);

        UpdateUI();
    }

    public void UpdateUI()
    {
        if (EnemyForceGroup == null || PlayerForceGroup == null)
        {
            Destroy(gameObject);
            return;
        }

        var playerCountry = BattleSystemManager.Instance.PlayerCountry;
        var enemyCountry = EnemyForceGroup.GetListHead().OwnerCountry;

        if (enemyCountry == null || PlayerForceGroup == null)
        {
            Destroy(gameObject);
            return;
        }

        int playerDealtDamage = 0;
        int enemyDealtDamage = 0;

        if (PlayerForceGroup.GetListHead().BattleLogList.Count != 0 && EnemyForceGroup.GetListHead().BattleLogList.Count != 0)
        {
            playerDealtDamage = (PlayerForceGroup.GetListHead().BattleLogList[0].damage + EnemyForceGroup.GetListHead().BattleLogList[0].takenDamage);
            enemyDealtDamage = (PlayerForceGroup.GetListHead().BattleLogList[0].takenDamage + EnemyForceGroup.GetListHead().BattleLogList[0].damage);
        }

        if (m_LargeUI.activeSelf)
        {
            //----------プレイヤー側の処理----------

            m_PlayerFlagImage.sprite = playerCountry.CountryFlag;                               //国旗適用
            m_PlayerCommanderImage.sprite = PlayerForceGroup.GetListHead().Commander.Portrait;  //指揮官ポートレート適用
            m_PlayerAllSoldierText.SetText(PlayerForceGroup.AllSoldier.ToString());             //全兵数テキスト適用

            if (PlayerForceGroup.GetListHead().BattleLogList.Count == 0)
            {
                m_PlayerAttackText.SetText("0");
            }
            else
            {
                m_PlayerAttackText.SetText(playerDealtDamage.ToString());  //国旗適用
            }

            //----------プレイヤー側の処理END----------


            //----------敵側の処理----------

            m_EnemyFlagImage.sprite = enemyCountry.CountryFlag;                               //国旗適用
            m_EnemyCommanderImage.sprite = EnemyForceGroup.GetListHead().Commander.Portrait;  //指揮官ポートレート適用
            m_EnemyAllSoldierText.SetText(EnemyForceGroup.AllSoldier.ToString());             //全兵数テキスト適用

            if (EnemyForceGroup.GetListHead().BattleLogList.Count == 0)
            {
                m_EnemyAttackText.SetText("0");
            }
            else
            {
                m_EnemyAttackText.SetText(enemyDealtDamage.ToString());  //国旗適用
            }

            //----------敵側の処理END----------

            GetAdvantagePercent(PlayerForceGroup, EnemyForceGroup); //優勢パーセンテージ計算

            m_LargePlayerAdvantageImage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, PlayerAdvantagePercent * kMaxAdvantageGageWidth);        //緑背景の幅を変更
            m_LargeEnemyAdvantageImage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (1.0f - PlayerAdvantagePercent) * kMaxAdvantageGageWidth);//赤背景の幅を変更
        }
        else
        {
            m_SmallPlayerFlagImage.sprite = playerCountry.CountryFlag;
            m_SmallEnemyFlagImage.sprite = enemyCountry.CountryFlag;

            GetAdvantagePercent(PlayerForceGroup, EnemyForceGroup); //優勢パーセンテージ計算

            m_SmallPlayerAdvantageImage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, PlayerAdvantagePercent * kMaxAdvantageGageWidth);        //緑背景の幅を変更
            m_SmallEnemyAdvantageImage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (1.0f - PlayerAdvantagePercent) * kMaxAdvantageGageWidth);//赤背景の幅を変更
        }
    }

    public void UpdateUIOnHour()
    {
        int playerDealtDamage = 0;
        int enemyDealtDamage = 0;

        var battleLogP = PlayerForceGroup.GetListHead().BattleLogList;
        var battleLogE = EnemyForceGroup.GetListHead().BattleLogList;

        if (battleLogP.Count != 0 && battleLogE.Count != 0)
        {
            playerDealtDamage = (battleLogP[battleLogP.Count - 1].damage + battleLogE[battleLogE.Count - 1].takenDamage);
            enemyDealtDamage = (battleLogP[battleLogP.Count - 1].takenDamage + battleLogE[battleLogE.Count - 1].damage);
        }

        Debug.Log("プレイヤーが敵に与えたダメージ数" + playerDealtDamage + "敵がプレイヤーに与えたダメージ数" + enemyDealtDamage);

        PlayerDeathCount += enemyDealtDamage;
        EnemyDeathCount += playerDealtDamage;
    }

    /// <summary>
    /// プレイヤー側の犠牲者数を追加
    /// </summary>
    /// <param name="count"></param>
    public void AddPlayerDeathCount(int count)
    {
        PlayerDeathCount += count;
    }

    /// <summary>
    /// 敵側の犠牲者数を追加
    /// </summary>
    /// <param name="count"></param>
    public void AddEnemyDeathCount(int count)
    {
        EnemyDeathCount += count;
    }

    /// <summary>
    /// 大きいor小さいUIを表示
    /// </summary>
    /// <param name="isLarge"></param>
    public void ChangeUISize(bool isLarge)
    {
        switch (isLarge)
        {
            case false:
                m_SmallUI.SetActive(true);
                m_LargeUI.SetActive(false);
                break;
            case true:
                m_SmallUI.SetActive(false);
                m_LargeUI.SetActive(true);
                break;
        }
    }
    
    /// <summary>
    /// プレイヤーが背後から支援攻撃を受けているかのマーク
    /// </summary>
    /// <param name="on"></param>
    public void SetActivePlayerSupportMark(bool on)
    {
        m_PlayerSupportMark.SetActive(on);
    }

    /// <summary>
    /// 敵が背後から支援攻撃を受けているかのマーク
    /// </summary>
    /// <param name="on"></param>
    public void SetActiveEnemySupportMark(bool on)
    {
        m_EnemySupportMark.SetActive(on);
    }

    /// <summary>
    /// プレイヤー優勢パーセンテージを取得
    /// </summary>
    /// <param name="playerGroup"></param>
    /// <param name="enemyGroup"></param>
    public void GetAdvantagePercent(ForceGroup playerGroup, ForceGroup enemyGroup)
    {
        var playerAdvantage = 0.0f;
        var enemyAdvantage = 0.0f;

        foreach (var pForce in playerGroup.ThisPlaceForceList)
        {
            playerAdvantage += (pForce.AttackPower + pForce.DefensePower) * pForce.Soldiers;    //単純な戦闘力なので簡単に出す
        }

        foreach (var eForce in enemyGroup.ThisPlaceForceList)
        {
            enemyAdvantage += (eForce.AttackPower + eForce.DefensePower) * eForce.Soldiers;    //単純な戦闘力なので簡単に出す
        }

        PlayerAdvantagePercent = playerAdvantage / (playerAdvantage + enemyAdvantage);
    }

    public void OpenBattleInfo()
    {
        BattleSystemManager.Instance.OpenBattleInfoMenu(this);
    }

    private void OnDestroy()
    {
        Debug.Log("このオブジェクトは削除された");
        gameObject.SetActive(false);
        BattleSystemManager.Instance.CloseBattleInfoMenu();
        PlayerForceGroup = null;
        EnemyForceGroup = null;
        Destroy(gameObject);
    }
}
