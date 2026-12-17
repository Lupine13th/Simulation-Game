using UnityEngine;
using UnityEngine.UI;

public class LabelButton : MonoBehaviour
{
    [Header("ボタンクリック判定")]
    [SerializeField] private CustomButton m_Button;
    [Header("アウトライン")]
    [SerializeField] private Image m_Outline;

    private const float kRecoveryTime = 1.0f;

    private float m_RecoveryCount = 0.0f;

    private void Start()
    {
        m_Button.onHover.AddListener(() => SetOutlineColor(LabelOutlineColor.Select));
        m_Button.onHoverExit.AddListener(() => SetOutlineColor(LabelOutlineColor.Black));
    }

    private void Update()
    {
        m_RecoveryCount += Time.deltaTime;

        if (m_RecoveryCount > kRecoveryTime)
        {
            m_RecoveryCount = 0.0f;
            SetOutlineColor(LabelOutlineColor.Black);
        }
    }

    public void SetOutlineColor(LabelOutlineColor color)
    {
        switch (color)
        {
            case LabelOutlineColor.Black:
                m_Outline.color = Color.black;
                break;
            case LabelOutlineColor.Select:
                m_Outline.color = Color.yellow;
                break;
        }
    }
}
