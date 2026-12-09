using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum SceneType
{
    None,
    Title,
    Tutorial,
    InGame
}

public enum SystemMode
{
    Casual,
    HardCore
}

public class GameManager : SingletonManager<GameManager>
{
    [SerializeField] private LoadingCanvas m_LoadingCanvasPrefab;

    [SerializeField] private LoadingCanvas m_LoadingCanvas;

    [SerializeField] private SystemMode m_BattleSystemMode;

    private Scene m_CurrentScene;

    private bool m_IsChangedScene = true;

    public SystemMode BattleSystemMode => m_BattleSystemMode;

    /// <summary>
    /// シーン名(string)が入っている定数
    /// </summary>
    public Dictionary<SceneType, string> SceneNameDict { get; private set; } = new Dictionary<SceneType, string>()
    {
        { SceneType.Title, "TitleScene" },
        { SceneType.Tutorial, "TutorialScene" },
        { SceneType.InGame, "InGameScene" }
    };

    public LoadingCanvas LoadingCanvas => m_LoadingCanvas;

    private void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// シーン移動後最初の1フレームだけとかに利用
    /// </summary>
    private void Update()
    {
        if (m_CurrentScene != SceneManager.GetActiveScene() || m_CurrentScene == null)    //もしシーン変更があれば
        {
            m_CurrentScene = SceneManager.GetActiveScene();

            if (m_CurrentScene.name == SceneNameDict[SceneType.Title]) //タイトルシーンの最初のフレームで何かする？
            {
                ChangeLoadingCanvas(true);  //キャンバスを生成orオン
                m_LoadingCanvas.ChangeTips(false);  //ヒントを非表示
            }
            else if (m_CurrentScene.name == SceneNameDict[SceneType.Tutorial]) //チュートリアルシーンの最初のフレームで何かする？
            {
                ChangeLoadingCanvas(true);  //キャンバスを生成orオン
                m_LoadingCanvas.ChangeTips(true);   //ヒントを表示
            }
            else if (m_CurrentScene.name == SceneNameDict[SceneType.InGame]) //ゲーム本編シーンの最初のフレームで何かする？
            {
                ChangeLoadingCanvas(true);  //キャンバスを生成orオン
                m_LoadingCanvas.ChangeTips(true);   //ヒントを表示
            }
        }
        else
        {
            m_CurrentScene = SceneManager.GetActiveScene();
        }
    }

    /// <summary>
    /// メインゲーム開始時のメソッド
    /// </summary>
    public void LoadInGameScene()
    {
        SceneManager.LoadSceneAsync(SceneNameDict[SceneType.InGame]);
    }

    /// <summary>
    /// チュートリアル開始時のメソッド
    /// </summary>
    public void LoadTutorialScene()
    {
        SceneManager.LoadSceneAsync(SceneNameDict[SceneType.Tutorial]);
    }

    /// <summary>
    /// タイトル開始時のメソッド
    /// </summary>
    public void LoadTitleScene()
    {
        SceneManager.LoadSceneAsync(SceneNameDict[SceneType.Title]);
    }

    public void ChangeLoadingCanvas(bool on)
    {
        if (on && m_LoadingCanvas == null)    //まだロード画面キャンバスが無かったら
        {
            m_LoadingCanvas = Instantiate(m_LoadingCanvasPrefab); //キャンバス生成
            DontDestroyOnLoad(m_LoadingCanvas.gameObject);
        }

        m_LoadingCanvas.gameObject.SetActive(on);
    }
}
