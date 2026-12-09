using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum SpeedState
{
    Slow,
    Middle,
    High,
    Count
}

public class TimeCounterUI : MonoBehaviour
{
    [SerializeField] private Image m_NowStateImage;
    [SerializeField] private Image m_TimerGage;
    [SerializeField] private Sprite m_PlaySprite;
    [SerializeField] private Sprite m_StopSprite;
    [Header("再生速度テキスト")]
    [SerializeField] private TextMeshProUGUI m_SpeedText;
    [SerializeField] private TextMeshProUGUI m_TimerText;
    [SerializeField] private AudioSource m_ChaimSESource;
    [SerializeField] private AudioSource m_HandSESource;

    private const float kMaxWidth = 710f;
    private const int kMaxWidthValue = 24;

    private float m_Percent = 0.0f;

    public TextMeshProUGUI TimerText => m_TimerText;

    private void Start()
    {
        AudioManager.Instance.AddSEAudioSource(SEType.Chime, m_ChaimSESource);
        AudioManager.Instance.AddBGMAudioSource(BGMType.Timer, m_HandSESource);
    }

    /// <summary>
    /// 再生中UIの切り替え
    /// </summary>
    /// <param name="play"></param>
    public void ChangeTimeImage(bool play)
    {
        switch(play)
        {
            case true:
                m_NowStateImage.sprite = m_PlaySprite;
                break;
            case false:
                m_NowStateImage.sprite = m_StopSprite;
                break;
        }
    }

    /// <summary>
    /// 再生中UIの切り替え
    /// </summary>
    /// <param name="play"></param>
    public void ChangeSpeedText(SpeedState state)
    {
        switch (state)
        {
            case SpeedState.Slow:
                m_SpeedText.SetText("遅");
                break;
            case SpeedState.Middle:
                m_SpeedText.SetText("並");
                break;
            case SpeedState.High:
                m_SpeedText.SetText("速");
                break;
            default:
                break;
        }
    }

    public void UpdateGage(int hour)
    {
        m_TimerGage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, kMaxWidth * ((float)hour / kMaxWidthValue));
    }
}
