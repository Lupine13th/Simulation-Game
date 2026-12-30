using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultForceUI : MonoBehaviour
{
    [Header("背景イメージ")]
    [SerializeField] private Image m_BackGround;
    [Header("軍団名テキスト")]
    [SerializeField] private TextMeshProUGUI m_ForceNameText;
    [Header("指揮官イメージ")]
    [SerializeField] private Image m_CommanderPortraitImage;
    [Header("元の兵力")]
    [SerializeField] private TextMeshProUGUI m_BaseSoldierText;
    [Header("現在の兵力")]
    [SerializeField] private TextMeshProUGUI m_CurrentSoldierText;

    public void SetForcesData(Force baseForce, TacticsForce currentForce)
    {
        if (currentForce == null)   //現在の軍団がnull = 壊滅した場合
        {
            m_BackGround.color = Color.pink;
            m_ForceNameText.SetText(baseForce.ForcesName);
            m_CommanderPortraitImage.sprite = baseForce.Commander.Portrait;
            m_BaseSoldierText.SetText(baseForce.Soldiers.ToString());
            m_CurrentSoldierText.SetText("0");
        }
        else                        //そうじゃない場合は兵力差を表示
        {
            m_BackGround.color = Color.deepSkyBlue;
            m_ForceNameText.SetText(baseForce.ForcesName);
            m_CommanderPortraitImage.sprite = baseForce.Commander.Portrait;
            m_BaseSoldierText.SetText(baseForce.Soldiers.ToString());
            m_CurrentSoldierText.SetText(currentForce.Soldiers.ToString());
        }
    }
}
