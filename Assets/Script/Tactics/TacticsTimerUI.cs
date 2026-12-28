using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TacticsTimerUI : MonoBehaviour
{
    [Header("再生中テキスト")]
    [SerializeField] private TextMeshProUGUI m_Text;
    [Header("UI背景")]
    [SerializeField] private Image m_BackGround;
    [Header("再生イメージ")]
    [SerializeField] private Image m_PlayImage;
    [Header("再生画像")]
    [SerializeField] private Sprite m_PlaySprite;
    [Header("停止画像")]
    [SerializeField] private Sprite m_StopSprite;
    [Header("ボタン")]
    [SerializeField] private CustomButton m_Button;

    private void Start()
    {
        m_Button.onClick.AddListener(() => TacticsFieldManager.Instance.ChangePlaying(!TacticsFieldManager.Instance.NowPlaying));
    }

    public void ChangeTimerUI(bool on)
    {
        switch (on)
        {
            case false:
                m_Text.SetText("停止中");
                m_BackGround.color = Color.red;
                m_PlayImage.sprite = m_StopSprite;
                break;
            case true:
                m_Text.SetText("再生中");
                m_BackGround.color = Color.green;
                m_PlayImage.sprite = m_PlaySprite;
                break;
        }
    }
}
