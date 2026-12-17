using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Threading.Tasks;
using NUnit.Framework.Interfaces;

public class CountryMenu : TacticalMenuBase
{
    [SerializeField] private TextMeshProUGUI m_CountryNameText;
    [SerializeField] private TextMeshProUGUI m_IdeoloryText;
    [SerializeField] private TextMeshProUGUI m_MainCultureText;
    [SerializeField] private TextMeshProUGUI m_AllResourceText;
    [SerializeField] private TextMeshProUGUI m_AllIncomeText;
    [SerializeField] private TextMeshProUGUI m_AllSoldierText;
    [SerializeField] private Image m_CountryFlag;
    [SerializeField] private Image m_LeaderPortrait;
    [SerializeField] private Image m_MainCultureImage;

    [Header("自国との比較")]
    [SerializeField] private GameObject m_CompareParent;
    [Header("イデオロギー比較テキスト")]
    [SerializeField] private TextMeshProUGUI m_CompareIdeologyText;
    [Header("文化比較テキスト")]
    [SerializeField] private TextMeshProUGUI m_CompareCultureText;
    [Header("総収入比較テキスト")]
    [SerializeField] private TextMeshProUGUI m_CompareIncomeText;
    [Header("総産出比較テキスト")]
    [SerializeField] private TextMeshProUGUI m_CompareYieldText;
    [Header("総兵数比較テキスト")]
    [SerializeField] private TextMeshProUGUI m_CompareSoldierText;

    [Header("比較ボタン")]
    [SerializeField] private CustomButton m_CompareButton;

    private void Awake()
    {
        m_CompareButton.onHover.AddListener(() => m_CompareParent.SetActive(true));
        m_CompareButton.onHoverExit.AddListener(() => m_CompareParent.SetActive(false));
    }

    private void LateUpdate()
    {
        SetCountryDataforMenu(BattleSystemManager.Instance.SelectingCountry);
    }

    public override void Init()
    {
        AudioManager.Instance.PlaySE(SEType.Main, SEType.Country);

        SetCountryDataforMenu(BattleSystemManager.Instance.SelectingCountry);
        BattleSystemManager.Instance.ResetOwnedAllStateColor(BattleSystemManager.Instance.SelectingCountry);                        //ステート色を一旦リセット
        BattleSystemManager.Instance.ChangeOwnedAllStateColor(BattleSystemManager.Instance.SelectingCountry, FieldManager.Instance.StateColorDict[StateColorType.Selecting]);   //勢力に属するステート全ての色を変更
    }

    /// <summary>
    /// 勢力情報を更新
    /// </summary>
    /// <param name="country"></param>
    /// <returns></returns>
    public async Task SetCountryDataforMenu(CountryData country)
    {
        var playerCountry = BattleSystemManager.Instance.PlayerCountry;

        m_CountryNameText.SetText(country.CountryName);   //ステート名
        m_IdeoloryText.SetText(country.ForceIdeology);  //資源
        m_IdeoloryText.color = SetTextColorForIdeology(country.LargeIdeology);
        m_MainCultureText.SetText(country.MainCountryCultureJP);

        country.CalculateDateGDP();

        m_AllResourceText.SetText(country.AllResource.ToString());
        m_AllIncomeText.SetText(country.AllIncome.ToString());
        m_AllSoldierText.SetText(country.AllSoldiers.ToString());

        m_CountryFlag.sprite = country.CountryFlag;
        m_LeaderPortrait.sprite = country.LeaderPortrait;
        m_MainCultureImage.sprite = country.CultureImage;

        if (country == playerCountry)
        {
            m_CompareButton.gameObject.SetActive(false);
            m_CompareParent.SetActive(false);
        }
        else
        {
            m_CompareButton.gameObject.SetActive(true);
        }

        if (m_CompareParent.activeSelf)
        {
            playerCountry.CalculateDateGDP();

            var incomeDiff = playerCountry.AllIncome - country.AllIncome;
            var yieldDiff = playerCountry.AllResource - country.AllResource;
            var soldierDiff = playerCountry.AllSoldiers - country.AllSoldiers;

            m_CompareIdeologyText.SetText(playerCountry.ForceIdeology);
            m_CompareIdeologyText.color = SetTextColorForIdeology(playerCountry.LargeIdeology);
            m_CompareCultureText.SetText(playerCountry.MainCountryCultureJP);

            if (incomeDiff >= 0)
            {
                m_CompareIncomeText.SetText("+" + incomeDiff.ToString());
            }
            else
            {
                m_CompareIncomeText.SetText(incomeDiff.ToString());
            }
            m_CompareIncomeText.color = SetTextForDifferValue(incomeDiff);

            if (yieldDiff >= 0)
            {
                m_CompareYieldText.SetText("+" + yieldDiff.ToString());
            }
            else
            {
                m_CompareYieldText.SetText(yieldDiff.ToString());
            }
            m_CompareYieldText.color = SetTextForDifferValue(yieldDiff);

            if (soldierDiff >= 0)
            {
                m_CompareSoldierText.SetText("+" + soldierDiff.ToString());
            }
            else
            {
                m_CompareSoldierText.SetText(soldierDiff.ToString());
            }
            m_CompareSoldierText.color = SetTextForDifferValue(soldierDiff);
        }
    }

    /// <summary>
    /// イデオロギーに応じてイデオロギーテキストの色を変更
    /// </summary>
    /// <param name="ideology"></param>
    /// <returns></returns>
    public Color SetTextColorForIdeology(LIdeology ideology)
    {
        switch (ideology)
        {
            case LIdeology.Liberalism:
                return Color.yellow;
            case LIdeology.Nationalism:
                return Color.purple;
            case LIdeology.Socialism:
                return Color.red;
            case LIdeology.Militarism:
                return Color.gray;
            default:
                return Color.black;
        }
    }

    /// <summary>
    /// 差の値に応じて色を取得
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public Color SetTextForDifferValue(int value)
    {
        if (value >= 0)
        {
            return Color.deepSkyBlue;
        }
        else
        {
            return Color.red;
        }
    }
}
