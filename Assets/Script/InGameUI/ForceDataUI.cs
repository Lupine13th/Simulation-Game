using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ForceDataUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI m_ForceNameText;
    [SerializeField] private TextMeshProUGUI m_SoldiersText;
    [SerializeField] private TextMeshProUGUI m_MoraleText;
    [SerializeField] private TextMeshProUGUI m_AttackText;
    [SerializeField] private TextMeshProUGUI m_DefenseText;
    [SerializeField] private TextMeshProUGUI m_PositionNameText;
    [SerializeField] private TextMeshProUGUI m_PositionConstantText;
    [SerializeField] private List<TextMeshProUGUI> m_CommanderPowerTextList;
    [SerializeField] private Image m_CountryFlagImage;
    [SerializeField] private Image m_CommanderPortraitImage;
    [Header("選択/解除時のマーク")]
    [SerializeField] private Image m_CheckMarkImage;
    [SerializeField] private CustomButton m_ChangeCommanderButton;
    [Header("兵数のゲージ")]
    [SerializeField] private Image m_SoldiersGage;
    [Header("士気のゲージ")]
    [SerializeField] private Image m_MoraleGage;
    [Header("兵種のイメージ")]
    [SerializeField] private Image m_SoldierTypeImage;
    [Header("ここ以下はハードコア用")]
    [Header("特性のテキストのリスト")]
    [SerializeField] private List<TextMeshProUGUI> m_BuffTextList = new List<TextMeshProUGUI>();
    [Header("特性のテキストの背景")]
    [SerializeField] private List<Image> m_BuffTextBGList = new List<Image>();
    [Header("兵士民族のイメージ")]
    [SerializeField] private Image m_SoldierCultureImage;

    public Force ForceData { get; private set; }

    public bool IsSelecting { get; private set; } = false;

    private const float kMaxGageWidth = 275.0f;

    /// <summary>
    /// この軍団のステータス
    /// </summary>
    /// <param name="force"></param>
    public void SetForceDataUI(Force force)
    {
        ForceData = force;
        ForceData.SetLinkedUI(this);
        UpdateUI();

        var button = GetComponent<CustomButton>();  //ボタンを取得

        button.onHover.AddListener(() => WorldUIManager.Instance.ForceUIDict[force.BelongGroup].SetActiveArrowMark(true));      //マウスポインタが上にある時に大軍団のワールドUIの矢印をオン
        button.onHoverExit.AddListener(() => WorldUIManager.Instance.ForceUIDict[force.BelongGroup].SetActiveArrowMark(false)); //マウスポインタが外れた時に大軍団のワールドUIの矢印をオフ

        if (GameManager.Instance.BattleSystemMode == SystemMode.HardCore)
        {
            m_ChangeCommanderButton.onClick.AddListener(() => BattleSystemManager.Instance.OpenCommanderMenuFromForcesMenu(this));  //指揮官のポートレートを押したときに指揮官メニューを展開
        }
        
    }

    /// <summary>
    /// UI更新
    /// </summary>
    public void UpdateUI()
    {
        m_ForceNameText.SetText(ForceData.ForcesName);                              //軍団名テキスト
        m_SoldiersText.SetText(ForceData.Soldiers + "/" + ForceData.MaxSoldiers);   //兵数テキスト
        m_MoraleText.SetText(ForceData.Morale + "/" + ForceData.MaxMorale);         //士気テキスト
        m_AttackText.SetText(ForceData.AttackPower.ToString());                     //攻撃力テキスト
        m_DefenseText.SetText(ForceData.DefensePower.ToString());                   //防御力テキスト
        m_CountryFlagImage.sprite = ForceData.OwnerCountry.CountryFlag;             //国旗イメージ
        m_SoldierTypeImage.sprite = BattleSystemManager.Instance.SoldierTypeMarkList[(int)ForceData.ForceType]; //兵科イメージ
        m_CommanderPortraitImage.sprite = ForceData.Commander.Portrait; //指揮官ポートレート
        for (int i = 0; i < m_CommanderPowerTextList.Count; i++)        //指揮官ステータス
        {
            switch (i)
            {
                case 0:
                    m_CommanderPowerTextList[i].SetText(ForceData.Commander.Attack.ToString());
                    break;
                case 1:
                    m_CommanderPowerTextList[i].SetText(ForceData.Commander.Defense.ToString());
                    break;
                case 2:
                    m_CommanderPowerTextList[i].SetText(ForceData.Commander.Logitics.ToString());
                    break;
                case 3:
                    m_CommanderPowerTextList[i].SetText(ForceData.Commander.Supply.ToString());
                    break;
            }
        }

        m_SoldiersGage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ((float)ForceData.Soldiers / (float)ForceData.MaxSoldiers) * kMaxGageWidth);
        m_MoraleGage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ((float)ForceData.Morale / (float)ForceData.MaxMorale) * kMaxGageWidth);

        if (GameManager.Instance.BattleSystemMode == SystemMode.HardCore)
        {
            SetBuffText();
            m_SoldierCultureImage.sprite = ForceData.SoldiersCulture.mark;
        }
    }

    /// <summary>
    /// プレイヤー用部隊配置メソッド
    /// </summary>
    public void PlaceForce()
    {
        BattleSystemManager.Instance.MenuDict[MenuType.Forces].GetComponent<ForcesMenu>().AllForceUiSelectingDefuse();  //選択中UIを削除
        SelectingOn();
        FieldManager.Instance.GetBorderAndStateData(BattleSystemManager.Instance.PlayerCountry);    //国境と自ステートをハイライト
        BattleSystemManager.Instance.OpenOrderMenu(new List<Force>() { ForceData });                //命令メニュー出現＆Manager内での編集ステートを変更
    }

    public void RefreshPositionName()
    {
        if (ForceData.CurrentTargetState != null)
        {
            m_PositionNameText.SetText(ForceData.CurrentTargetState.StateNameJP + "にて");
            m_PositionConstantText.SetText("攻防中");
            m_PositionConstantText.color = Color.red;
        }
        else if (ForceData.CurrentGuarrisonState != null)
        {
            m_PositionNameText.SetText(ForceData.CurrentGuarrisonState.StateNameJP + "にて");
            m_PositionConstantText.SetText("駐屯中");
            m_PositionConstantText.color = Color.blue;
        }
    }

    public void DeleteLink()
    {
        ForceData.SetLinkedUI(null);
        ForceData = null;
    }

    /// <summary>
    /// -----ボタン用-----この軍団の選択状態を切り替え
    /// </summary>
    public void ChangeSelecting()
    {
        switch (IsSelecting)
        {
            case false:
                SelectingOn();
                break;
            case true:
                SelectingOff();
                break;
        }
    }

    /// <summary>
    /// 選択中状態にする
    /// </summary>
    public void SelectingOn()
    {
        IsSelecting = true;
        m_CheckMarkImage.gameObject.SetActive(true);
    }

    /// <summary>
    /// 非選択状態にする
    /// </summary>
    public void SelectingOff()
    {
        IsSelecting = false;
        m_CheckMarkImage.gameObject.SetActive(false);
    }

    //----------以下ハードコア用メソッド----------

    /// <summary>
    /// 特性リストにバフ・デバフを入力する
    /// </summary>
    public void SetBuffText()
    {
        /*m_BuffTextList[0].SetText(ForceData.Commander.OwnCharacteristic.buff.valueInfo);    //指揮官特性
        m_BuffTextList[1].SetText(ForceData.Commander.OwnCulture.comBuff.valueInfo);        //指揮官民族特性
        m_BuffTextList[2].SetText(ForceData.SoldiersCulture.comBuff.valueInfo);   //民族特性*/

        for (int i = 0; i < 3; i++)
        {
            switch (i)
            {
                default:
                    break;
                case 0:
                    m_BuffTextList[i].SetText(ForceData.Commander.OwnCharacteristic.buff.valueInfo);    //指揮官特性
                    if (ForceData.ForceType == ForceData.Commander.OwnCharacteristic.buff.buffTarget)   //適性があれば
                    {
                        m_BuffTextBGList[i].color = Color.deepSkyBlue;
                    }
                    else
                    {
                        m_BuffTextBGList[i].color = Color.gray2;
                    }
                        break;
                case 1:
                    m_BuffTextList[i].SetText(ForceData.Commander.OwnCulture.comBuff.valueInfo);    //指揮官民族
                    if (ForceData.ForceType == ForceData.Commander.OwnCulture.comBuff.buffTarget)   //適性があれば
                    {
                        m_BuffTextBGList[i].color = Color.deepSkyBlue;
                    }
                    else
                    {
                        m_BuffTextBGList[i].color = Color.gray2;
                    }
                    break;
                case 2:
                    m_BuffTextList[i].SetText(ForceData.SoldiersCulture.solBuff.valueInfo);    //兵士民族
                    if (ForceData.ForceType == ForceData.SoldiersCulture.solBuff.buffTarget)   //適性があれば
                    {
                        m_BuffTextBGList[i].color = Color.deepSkyBlue;
                    }
                    else
                    {
                        m_BuffTextBGList[i].color = Color.gray2;
                    }
                    break;
            }
        }
    }

    /// <summary>
    /// 徴兵後に指揮官を交代する
    /// </summary>
    public void SetCommanderInField(CommanderButton button)
    {

    }
}
