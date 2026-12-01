using UnityEngine;
using UnityEngine.UI;

public class TitleManager : SingletonManager<TitleManager>
{
    [SerializeField] private Image m_ThinWhiteBackGround;

    /// <summary>
    /// -----ボタン用-----チュートリアル開始時のメソッド
    /// </summary>
    public void PlayTutorial()
    {
        m_ThinWhiteBackGround.gameObject.SetActive(false);
        GameManager.Instance.LoadTutorialScene();
    }

    /// <summary>
    /// -----ボタン用-----メインゲーム開始時のメソッド
    /// </summary>
    public void PlayInGame()
    {
        m_ThinWhiteBackGround.gameObject.SetActive(false);
        GameManager.Instance.LoadInGameScene();
    }
}
