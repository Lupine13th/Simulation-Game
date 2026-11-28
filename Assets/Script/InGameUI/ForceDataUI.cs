using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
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
    [SerializeField] private GameObject Buttons;
    [Header("兵数のゲージ")]
    [SerializeField] private Image m_SoldiersGage;
    [Header("士気のゲージ")]
    [SerializeField] private Image m_MoraleGage;

    public Force ForceData { get; private set; }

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
        m_CommanderPortraitImage.sprite = force.Commander.Portrait;

        m_CommanderPortraitImage.SetAllDirty();

        for (int i = 0; i < m_CommanderPowerTextList.Count; i++)
        {
            switch (i)
            {
                case 0:
                    m_CommanderPowerTextList[i].SetText(force.Commander.Attack.ToString());
                    break;
                case 1:
                    m_CommanderPowerTextList[i].SetText(force.Commander.Defence.ToString());
                    break;
                case 2:
                    m_CommanderPowerTextList[i].SetText(force.Commander.Logitics.ToString());
                    break;
                case 3:
                    m_CommanderPowerTextList[i].SetText(force.Commander.Supply.ToString());
                    break;
            }
        }

        var button = GetComponent<CustomButton>();  //ボタンを取得

        button.onHover.AddListener(() => WorldUIManager.Instance.ForceUIDict[force.BelongGroup].SetActiveArrowMark(true));      //マウスポインタが上にある時に大軍団のワールドUIの矢印をオン
        button.onHoverExit.AddListener(() => WorldUIManager.Instance.ForceUIDict[force.BelongGroup].SetActiveArrowMark(false)); //マウスポインタが外れた時に大軍団のワールドUIの矢印をオフ
    }

    /// <summary>
    /// UI更新
    /// </summary>
    public void UpdateUI()
    {
        m_ForceNameText.SetText(ForceData.ForcesName);
        m_SoldiersText.SetText(ForceData.Soldiers + "/" + ForceData.MaxSoldiers);
        m_MoraleText.SetText(ForceData.Morale + "/" + ForceData.MaxMorale);
        m_AttackText.SetText(ForceData.AttackPower.ToString());
        m_DefenseText.SetText(ForceData.DefensePower.ToString());
        m_CountryFlagImage.sprite = ForceData.OwnerCountry.CountryFlag;

        m_SoldiersGage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ((float)ForceData.Soldiers / (float)ForceData.MaxSoldiers) * kMaxGageWidth);
        m_MoraleGage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ((float)ForceData.Morale / (float)ForceData.MaxMorale) * kMaxGageWidth);
    }

    public void OpenEditButton()
    {
        Buttons.SetActive(true);
    }

    public void CloseEditButton()
    {
        Buttons.SetActive(false);
    }

    /// <summary>
    /// プレイヤー用部隊配置メソッド
    /// </summary>
    public void PlaceForce()
    {
        FieldManager.Instance.GetBorderAndStateData(BattleSystemManager.Instance.PlayerCountry);    //国境と自ステートをハイライト
        BattleSystemManager.Instance.OpenOrderMenu(ForceData);                                      //命令メニュー出現＆Manager内での編集ステートを変更
    }

    public void RefreshPositionName()
    {
        if (ForceData.CurrentTargetState != null)
        {
            m_PositionNameText.SetText(ForceData.CurrentTargetState.StateNameJP);
            m_PositionConstantText.SetText("にて戦闘中");
        }
        else if (ForceData.CurrentGuarrisonState != null)
        {
            m_PositionNameText.SetText(ForceData.CurrentGuarrisonState.StateNameJP);
            m_PositionConstantText.SetText("にて駐屯中");
        }
    }

    public void DeleteLink()
    {
        ForceData.SetLinkedUI(null);
        ForceData = null;
    }
}
