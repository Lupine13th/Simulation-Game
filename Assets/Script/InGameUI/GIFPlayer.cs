using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class GIFPlayer : MonoBehaviour
{
    [SerializeField] private RawImage m_TargetRawImage;
    [SerializeField] private string m_GifFileName = "sample.gif";

    // 事前ロードしたテクスチャリストを保持するキャッシュ
    private List<UniGif.GifTexture> m_CachedGifTextures;
    private Coroutine m_PlayCoroutine;

    private void Awake()
    {
        // ロード完了前は RawImage を非表示にしておく
        if (m_TargetRawImage != null)
        {
            m_TargetRawImage.enabled = false;
        }
    }

    private void Start()
    {
        // 1. ゲーム/シーン開始時に前もってロード（事前ロード）しておく
        StartCoroutine(PreloadGifCoroutine());
    }

    /// <summary>
    /// 事前にGIFをデコードしてメモリ（キャッシュ）に保持する
    /// </summary>
    private IEnumerator PreloadGifCoroutine()
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, m_GifFileName);
        if (!File.Exists(filePath)) yield break;

        byte[] bytes = File.ReadAllBytes(filePath);

        // UniGifでデコード処理だけを先に行っておく
        yield return StartCoroutine(UniGif.GetTextureListCoroutine(bytes, (gifTexList, loopCount, width, height) =>
        {
            if (gifTexList != null && gifTexList.Count > 0)
            {
                // デコード完了したテクスチャリストを保持
                m_CachedGifTextures = gifTexList;
                Debug.Log($"GIFの事前ロード完了: {m_GifFileName}");
            }
        }));
    }

    /// <summary>
    /// 好きなタイミングで呼び出して即時再生する（ロード待ちゼロ）
    /// </summary>
    public void PlayGif()
    {
        if (m_CachedGifTextures == null || m_CachedGifTextures.Count == 0)
        {
            Debug.LogWarning("まだGIFのロードが完了していません。");
            return;
        }

        // 既に動いている再生コルーチンがあれば停止
        if (m_PlayCoroutine != null) StopCoroutine(m_PlayCoroutine);

        // RawImage を表示して即時再生スタート
        m_TargetRawImage.enabled = true;
        m_PlayCoroutine = StartCoroutine(PlayLoopCoroutine());
    }

    private IEnumerator PlayLoopCoroutine()
    {
        int index = 0;
        while (true)
        {
            var gifTex = m_CachedGifTextures[index];
            m_TargetRawImage.texture = gifTex.m_texture2d;

            yield return new WaitForSeconds(gifTex.m_delaySec);
            index = (index + 1) % m_CachedGifTextures.Count;
        }
    }
}
