using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TacForceUI : MonoBehaviour
{
    [Header("兵種イメージ")]
    [SerializeField] private Image m_ForceTypeImage;
    [Header("指揮官イメージ")]
    [SerializeField] private Image m_CommanderPortraitImage;
    [Header("背景フェードイメージ")]
    [SerializeField] private Image m_BackGroundFadeImage;
    [Header("軍団兵数")]
    [SerializeField] private TextMeshProUGUI m_ForceSoldiersText;
    [Header("ボタン")]
    [SerializeField] private CustomButton m_TacForceUIButton;

    /// <summary>
    /// 追跡している軍団のデータ
    /// </summary>
    public TacticsForce TacForceData { get; private set; }

    private bool m_ActiveFlame = false;

    private void Update()
    {
        m_ActiveFlame = !m_ActiveFlame;

        if (m_ActiveFlame)
        {
            UpdateUI();
        }
    }

    /// <summary>
    /// 軍団データを取得
    /// </summary>
    /// <param name="tacforce"></param>
    public void SetDataUI(TacticsForce tacforce)
    {
        TacForceData = tacforce;
        m_TacForceUIButton.onClick.AddListener(() => TacticsBattleManager.Instance.SetSelectingTacForce(WorldUIManager.Instance.TacForceUIDict[TacForceData])); //このUIの指揮官をクリック時、ワールドUIクリック時と同じ選択状態に
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (TacticsBattleManager.Instance.CurrentSelectingForce == TacForceData)
        {
            m_BackGroundFadeImage.gameObject.SetActive(true);
        }
        else
        {
            m_BackGroundFadeImage.gameObject.SetActive(false);
        }

        m_ForceTypeImage.sprite = BattleSystemManager.Instance.SoldierTypeMarkList[(int)TacForceData.ThisForceType];
        m_CommanderPortraitImage.sprite = TacForceData.ThisForceData.Commander.Portrait;
        m_ForceSoldiersText.SetText(TacForceData.Soldiers.ToString());
    }
}
