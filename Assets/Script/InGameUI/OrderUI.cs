using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OrderUI : MonoBehaviour
{
    [Header("ボタン")]
    [SerializeField] private CustomButton m_OrderButton;
    [Header("どの勢力に対する行動か")]
    [SerializeField] private TextMeshProUGUI m_CountryText;
    [Header("ターゲットとするステート名")]
    [SerializeField] private TextMeshProUGUI m_TargetText;
    [Header("味方勢力の兵数")]
    [SerializeField] private TextMeshProUGUI m_PlayerSoldierText;
    [Header("敵勢力の兵数")]
    [SerializeField] private TextMeshProUGUI m_EnemySoldierText;
    [Header("自勢力に対する攻撃等の警告")]
    [SerializeField] private GameObject m_WarningImage;
    [Header("プレイヤー国旗")]
    [SerializeField] private Image m_PlayerFlag;
    [Header("敵国旗")]
    [SerializeField] private Image m_EnemyFlag;
    [Header("敵国旗アウトライン")]
    [SerializeField] private Image m_EnemyFlagBG;
    [Header("背景")]
    [SerializeField] private Image m_BackGround;

    public ForceGroup CurrentOrderingForceGroup { get; private set; }
    public ForcePositionType PosType { get; private set; }
    public State TargetState { get; private set; }

    public CustomButton OrderButton => m_OrderButton;
    public TextMeshProUGUI TargetText => m_TargetText;

        

    /// <summary>
    /// 命令メニュー内のボタンからユニット位置を設定する
    /// </summary>
    public void SetForcePositionForButton()
    {
        switch (PosType)
        {
            default:
                break;
            case ForcePositionType.Border:
                foreach (var force in BattleSystemManager.Instance.CurrentEditingForceList)
                {
                    FieldManager.Instance.SetForceOnBorder(TargetState, force);
                }
                break;
            case ForcePositionType.Guarrison:
                foreach (var force in BattleSystemManager.Instance.CurrentEditingForceList)
                {
                    FieldManager.Instance.SetForceOnState(TargetState, force);
                }
                break;
        }
    }

    /// <summary>
    /// UIオブジェクトに配置される国境データを持たせる
    /// </summary>
    /// <param name="state"></param>
    public void SetBorderData(State state)
    {
        PosType = ForcePositionType.Border;
        TargetState = state;

        CurrentOrderingForceGroup = BattleSystemManager.Instance.PlayerCountry.GetThisOrderGroup(state);    //この命令を既に行っている大軍団を取得

        if (state.OwnedCountry != null) //敵勢力のステートの場合
        {
            m_CountryText.SetText(state.OwnedCountry.CountryName);  //攻防する勢力名
            m_TargetText.SetText(state.StateNameJP + "への攻防戦を行う");
            m_EnemyFlag.sprite = state.OwnedCountry.CountryFlag;        //敵勢力の旗を割り当て
            m_EnemySoldierText.SetText(BattleSystemManager.Instance.PlayerCountry.GetThisEnemysBorderSoldiers(state.OwnedCountry).ToString());  //対峙すると思われる敵兵数
        }
        else                            //空ステートの場合
        {
            m_CountryText.SetText("中立地帯");  
            m_TargetText.SetText(state.StateNameJP + "に領土を拡げる");
            m_EnemyFlag.gameObject.SetActive(false);                    //敵旗削除
            m_EnemyFlagBG.gameObject.SetActive(false);
            m_EnemySoldierText.gameObject.SetActive(false);             //敵兵力削除
        }

        m_PlayerFlag.sprite = BattleSystemManager.Instance.PlayerCountry.CountryFlag;   //プレイヤー勢力の旗を割り当て
        
        m_BackGround.color = Color.lightPink;                                           //薄ピンク色に

        if (CurrentOrderingForceGroup != null)                                          //この命令を既に行っている大軍団がいれば
        {
            m_PlayerSoldierText.SetText(CurrentOrderingForceGroup.AllSoldier.ToString());   //既にこのステートに対する侵攻を行っている兵数
        }
        else　                                                                          //居なければ
        {
            m_PlayerSoldierText.SetText("0");                                           //0人で
        }
            
        m_OrderButton.onClick.AddListener(() => SetForcePositionForButton());
        m_OrderButton.onHover.AddListener(() => BattleSystemManager.Instance.HighLightPointingBorderOnUI(state));
        m_OrderButton.onHoverExit.AddListener(() => FieldManager.Instance.HighLightProvinceOnUI());
    }

    /// <summary>
    /// UIオブジェクトに配置される駐屯ステートデータを持たせる
    /// </summary>
    /// <param name="state"></param>
    public void SetGurrisontData(State state)
    {
        PosType = ForcePositionType.Guarrison;
        TargetState = state;

        CurrentOrderingForceGroup = BattleSystemManager.Instance.PlayerCountry.GetThisOrderGroup(state);    //この命令を既に行っている大軍団を取得

        m_CountryText.SetText("自勢力");  //自勢力
        m_TargetText.SetText(state.StateNameJP + "に駐屯する");
        m_PlayerFlag.sprite = BattleSystemManager.Instance.PlayerCountry.CountryFlag;   //プレイヤー勢力の旗を割り当て
        m_EnemyFlag.gameObject.SetActive(false);                                        //敵の表示は要らないため非表示に
        m_EnemyFlagBG.gameObject.SetActive(false);
        m_BackGround.color = Color.lightSkyBlue;                                         //空色に

        if (CurrentOrderingForceGroup != null)                                          //この命令を既に行っている大軍団がいれば
        {
            m_PlayerSoldierText.SetText(CurrentOrderingForceGroup.AllSoldier.ToString());   //既にこのステートに対する侵攻を行っている兵数
        }
        else　                                                                          //居なければ
        {
            m_PlayerSoldierText.SetText("0");                                           //0人で
        }

        m_EnemySoldierText.gameObject.SetActive(false);                                 //敵の表示は要らないため非表示に


        m_OrderButton.onClick.AddListener(() => SetForcePositionForButton());
        m_OrderButton.onHover.AddListener(() => BattleSystemManager.Instance.HighLightPointingBorderOnUI(state));
        m_OrderButton.onHoverExit.AddListener(() => FieldManager.Instance.HighLightProvinceOnUI());
    }
}
