using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public struct InventryUIContainer
{
    public float fundRatio;
    public float resourceRatio;
    public string fund;
    public string resource;
    public string population;
}

public class InventryUI : MonoBehaviour
{
    [Header("総資金のバー")]
    [SerializeField] private RectTransform m_FundBarValue;

    [Header("総資源のバー")]
    [SerializeField] private RectTransform m_ResourceBarValue;

    [Header("総資金のテキスト")]
    [SerializeField] private TextMeshProUGUI m_FundText;

    [Header("総資源のテキスト")]
    [SerializeField] private TextMeshProUGUI m_ResourceText;

    [Header("徴兵可能人口のテキスト")]
    [SerializeField] private TextMeshProUGUI m_PopulationText;

    [Header("プレイヤー勢力名のテキスト")]
    [SerializeField] private TextMeshProUGUI m_PlayerCountryNameText;

    [Header("プレイヤー勢力の国旗イメージ")]
    [SerializeField] private Image m_PlayerCountryFlagImage;
    [Header("プレイヤー勢力の国旗イメージ")]
    [SerializeField] private CustomButton m_FlagButton;

    private const float kMaxBarWidth = 400f;

    public void Init()
    {
        m_PlayerCountryNameText.SetText(BattleSystemManager.Instance.PlayerCountry.CountryName);
        m_PlayerCountryFlagImage.sprite = BattleSystemManager.Instance.PlayerCountry.CountryFlag;

        m_FlagButton.onClick.AddListener(() => BattleSystemManager.Instance.SetSelectingState(FieldManager.Instance.StateList[BattleSystemManager.Instance.PlayerCountry.CapitalStateID]));
        m_FlagButton.onClick.AddListener(() => BattleSystemManager.Instance.OpenCountryMenu());
    }

    public void UpdateUI(InventryUIContainer container)
    {
        m_FundBarValue.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, kMaxBarWidth * container.fundRatio);        //資金ゲージを更新
        m_ResourceBarValue.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, kMaxBarWidth * container.resourceRatio);//資源ゲージを更新
        m_FundText.SetText(container.fund);         //資金テキスト更新
        m_ResourceText.SetText(container.resource); //資源テキスト更新
        m_PopulationText.SetText(container.population);
    }
}
