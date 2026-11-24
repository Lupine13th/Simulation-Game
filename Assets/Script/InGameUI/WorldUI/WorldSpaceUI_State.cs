using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WorldSpaceUI_State : MonoBehaviour
{
    [Header("所有者国旗イメージ")]
    [SerializeField] private Image m_LargeFlagImage;
    [Header("UI背景")]
    [SerializeField] private Image m_LargeBackGround;
    [Header("占領ゲージ")]
    [SerializeField] private Image m_LargeGage;
    [Header("ステート名")]
    [SerializeField] private TextMeshProUGUI m_LargeStateNameText;
    [Header("UI背景(小)")]
    [SerializeField] private Image m_SmallBackGround;
    [Header("ステート名(小)")]
    [SerializeField] private TextMeshProUGUI m_SmallStateNameText;
    [Header("ボタン")]
    [SerializeField] private CustomButton m_LargeButton;
    [Header("ボタン(小)")]
    [SerializeField] private CustomButton m_SmallButton;
    [Header("大きいUI")]
    [SerializeField] private GameObject m_LargeUI;
    [Header("小さいUI")]
    [SerializeField] private GameObject m_SmallUI;

    /// <summary>
    /// このUIが示すステートの情報
    /// </summary>
    public State StateData { get; private set; }

    private const float kMaxGageWidth = 150f;

    private void Awake()
    {
        m_LargeButton.onHover.AddListener(() => ChangeUISize(true));
        m_LargeButton.onHoverExit.AddListener(() => ChangeUISize(false));
        m_SmallButton.onHover.AddListener(() => ChangeUISize(true));
        m_SmallButton.onHoverExit.AddListener(() => ChangeUISize(false));
    }

    public void SetData(State state)
    {
        StateData = state;
    }

    public void UpdateStateUI(State state)
    {
        if (m_LargeUI.activeSelf)   //大きいほうのUIが展開中
        {
            if (state.OwnedCountry != null)
            {
                m_LargeFlagImage.sprite = state.OwnedCountry.CountryFlag;   //国旗データ入力
            }
            else
            {
                m_LargeFlagImage.sprite = null;
            }

            m_LargeStateNameText.SetText(state.StateNameJP);            //ステート名入力

            if (state.OwnedCountry == BattleSystemManager.Instance.PlayerCountry)   //プレイヤー勢力のステートならば
            {
                m_LargeBackGround.color = Color.darkGreen;
            }
            else if (BattleSystemManager.Instance.PlayerCountry.EnemyCountryList.Contains(state.OwnedCountry))  //敵勢力のステートならば
            {
                m_LargeBackGround.color = Color.red;
            }
            else if (BattleSystemManager.Instance.PlayerCountry.AlliesCountryList.Contains(state.OwnedCountry)) //同盟勢力のステートならば
            {
                m_LargeBackGround.color = Color.blue;
            }
            else
            {
                m_LargeBackGround.color = Color.darkGray;
            }

            if (state.OccupiedCountry != null)  //どこかの勢力に侵攻されている時
            {
                m_LargeGage.gameObject.SetActive(true);
                float oquupiedPercent = (float)state.OccupiedValue / (float)state.MaxOccupiedValue;
                m_LargeGage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, kMaxGageWidth * oquupiedPercent);    //占領度合いのゲージを更新

                if (state.OccupiedCountry == BattleSystemManager.Instance.PlayerCountry)   //プレイヤー勢力のステートならば
                {
                    m_LargeGage.color = Color.darkGreen;
                }
                else if (BattleSystemManager.Instance.PlayerCountry.EnemyCountryList.Contains(state.OccupiedCountry))  //敵勢力のステートならば
                {
                    m_LargeGage.color = Color.red;
                }
                else if (BattleSystemManager.Instance.PlayerCountry.AlliesCountryList.Contains(state.OccupiedCountry)) //同盟勢力のステートならば
                {
                    m_LargeGage.color = Color.blue;
                }
                else
                {
                    m_LargeGage.color = Color.darkGray;
                }
            }
            else
            {   
                m_LargeGage.gameObject.SetActive(false);
            }
        }
        else
        {
            m_SmallStateNameText.SetText(state.StateNameJP);    //ステート名入力

            if (state.OwnedCountry == BattleSystemManager.Instance.PlayerCountry)   //プレイヤー勢力の軍ならば
            {
                m_SmallBackGround.color = Color.darkGreen;
            }
            else if (BattleSystemManager.Instance.PlayerCountry.EnemyCountryList.Contains(state.OwnedCountry))  //敵勢力の軍ならば
            {
                m_SmallBackGround.color = Color.red;
            }
            else if (BattleSystemManager.Instance.PlayerCountry.AlliesCountryList.Contains(state.OwnedCountry)) //同盟勢力の軍ならば
            {
                m_SmallBackGround.color = Color.blue;
            }
            else
            {
                m_SmallBackGround.color = Color.darkGray;
            }
        }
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
}
