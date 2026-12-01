using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.UI;

public class LoadingCanvas : MonoBehaviour
{
    [Header("一つ目の背景")]
    [SerializeField] private Image m_BackGround_1;
    [Header("二つ目の背景")]
    [SerializeField] private Image m_BackGround_2;
    [Header("背景が切り替わる間隔")]
    [SerializeField] private float m_MaxDuration = 3.0f;
    [Header("TIPS本体")]
    [SerializeField] private GameObject m_TipsObject;
    [Header("TIPSテキスト")]
    [SerializeField] private TextMeshProUGUI m_TipsText;

    private List<Sprite> m_BackGroundList = new List<Sprite>();

    private Image m_CurrentMainSprite;

    private float m_Duration = 0.0f;
    private const float kChangingDuration = 0.5f;

    private void Awake()
    {
        m_CurrentMainSprite = m_BackGround_1;
    }

    async void Start()
    {
        if (m_BackGroundList == null)
        {
            m_BackGroundList = new List<Sprite>();
        }

        //"Loading" ラベルが付いたリソースの場所一覧を取得
        AsyncOperationHandle<IList<IResourceLocation>> locationsHandle =
            Addressables.LoadResourceLocationsAsync("Loading", typeof(Texture2D));

        await locationsHandle.Task;

        if (locationsHandle.Status != AsyncOperationStatus.Succeeded || locationsHandle.Result == null)
        {
            Debug.LogWarning("Loading ラベルのアセットが見つかりませんでした。");
            Addressables.Release(locationsHandle);
            return;
        }

        int totalCount = locationsHandle.Result.Count;
        int randomIndex = totalCount > 0 ? Random.Range(0, totalCount) : 0;
        Debug.Log($"対象件数: {totalCount}, ランダム値: {randomIndex}");

        for (int i = 0; i < totalCount; i++)
        {
            string address = $"Loading{i}";
            if (AddressableManager.Instance == null)
            {
                Debug.LogError("AddressableManager.Instance が null です。");
                break;
            }

            Sprite sprite = await AddressableManager.Instance.LoadSpriteAsync(address);
            if (sprite != null)
            {
                m_BackGroundList.Add(sprite);
            }
        }

        Addressables.Release(locationsHandle);
    }

    private void Update ()
    {
        m_Duration += Time.deltaTime;

        if (m_Duration < kChangingDuration)         //フェードアウト期間中
        {
            Color c = Color.white;
            c.a = m_Duration / kChangingDuration;
            m_CurrentMainSprite.color = c;          //透明度をじわじわ上げる
        }
        else
        {
            Color c = Color.white;
            c.a = 1.0f;
            m_CurrentMainSprite.color = c;          //透明度を1に

            if (m_CurrentMainSprite == m_BackGround_1)
            {
                m_BackGround_2.gameObject.SetActive(false); //メインじゃない方を消す
            }
            else
            {
                m_BackGround_1.gameObject.SetActive(false); //メインじゃない方を消す
            }
        }

        if (m_Duration > m_MaxDuration)
        {
            m_Duration = 0.0f;

            if (m_BackGround_1.gameObject.activeSelf)   //1番のスプライトがオンの時
            {
                m_CurrentMainSprite = m_BackGround_2;
                m_BackGround_2.gameObject.SetActive(true);
                m_BackGround_2.transform.SetSiblingIndex(1);    //メインの画像を上に
                m_BackGround_1.transform.SetSiblingIndex(0);    //前の画像を下に
                m_BackGround_2.sprite = GetRandomBackGround();
            }
            else                                        //2番のスプライトがオンの時
            {
                m_CurrentMainSprite = m_BackGround_1;
                m_BackGround_1.gameObject.SetActive(true);
                m_BackGround_1.transform.SetSiblingIndex(1);    //メインの画像を上に
                m_BackGround_2.transform.SetSiblingIndex(0);    //前の画像を下に
                m_BackGround_1.sprite = GetRandomBackGround();
            }

            Color c = Color.white;
            c.a = 0;
            m_CurrentMainSprite.color = c;              //透明度を0に
        }
    }

    /// <summary>
    /// 画像取得
    /// </summary>
    /// <returns></returns>
    private Sprite GetRandomBackGround()
    {
        return m_BackGroundList[Random.Range(0, m_BackGroundList.Count)];
    }

    public void ChangeTips(bool on)
    {
        m_TipsObject.SetActive(on);
    }
}
