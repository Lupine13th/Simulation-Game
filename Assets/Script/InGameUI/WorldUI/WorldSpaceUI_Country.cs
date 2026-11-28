using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WorldSpaceUI_Country : MonoBehaviour
{
    [Header("勢力名テキスト")]
    [SerializeField] private TextMeshProUGUI m_CountryNameText;
    [Header("勢力カラーフェード")]
    [SerializeField] private Image m_FadeImage;

    [SerializeField] private float m_MinWidth = 150f;
    [SerializeField] private float m_MaxWidth = 900f;
    [SerializeField] private float m_WidthScale = 12f;
    [SerializeField] private float m_FixedHeight = 80f;
    [SerializeField] private float m_SmoothSpeed = 10f;


    private Vector2 TargetSizeDelta;
    public CountryData Data {  get; private set; }
    public RectTransform LabelRect { get; private set; }
    public Vector2 TargetAncoredPos { get; private set; }
    public Quaternion TargetRot { get; private set; } = Quaternion.identity;
    /// <summary>
    /// 生成時に呼び出す関数
    /// </summary>
    public void Init(CountryData country)
    {
        LabelRect = GetComponent<RectTransform>();
        Data = country;
        m_CountryNameText.SetText(country.CountryName); //テキストを設定
        m_CountryNameText.textWrappingMode = TextWrappingModes.NoWrap;  //改行しないようにする
        m_FadeImage.color = new Color(country.CountryColor.x, country.CountryColor.y, country.CountryColor.z);
    }

    private void LateUpdate()
    {
        UpdateCountryLabel();
    }

    /// <summary>
    /// ラベル更新用の値を取得
    /// </summary>
    /// <param name="points"></param>
    /// <param name="weights"></param>
    public void UpdateCountryLabel()
    {
        var ownedState = FieldManager.Instance.GetOwnedStateList(Data); //所有ステートを取得

        List<Vector3> worldPoints = new List<Vector3>();
        List<float> weights = new List<float>();

        foreach (var state in ownedState)
        {
            worldPoints.Add(state.MidModelPos);    //全ステートの中心地を取得
            weights.Add((float)state.ProvinceList.Count);   //全ステートの大きさを取得
        }

        //----------加重中心を計算----------   //重み付き座標の合計 ÷ 重みの合計 ＝ 中心座標 (cx, cy)
        double weightSum = 0.0;
        double sumX = 0.0, sumZ = 0.0;

        for (int i = 0; i < worldPoints.Count; i++)  
        {
            float w = (weights != null && i < weights.Count) ? Mathf.Max(0.0001f, weights[i]) : 1f;
            sumX += worldPoints[i].x * w;
            sumZ += worldPoints[i].z * w;
            weightSum += w;
        }

        float cx = (float)(sumX / weightSum);
        float cz = (float)(sumZ / weightSum);
        Vector3 worldCenter = new Vector3(cx, worldPoints[0].y, cz);        //ワールド座標を取得
        //----------加重中心を計算END----------

        //----------加重中心からキャンバスローカル座標に変換----------
        Vector3 screenPos = WorldUIManager.Instance.MainCamera.WorldToScreenPoint(worldCenter);
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                WorldUIManager.Instance.CountryUIParent as RectTransform, screenPos, WorldUIManager.Instance.MainCamera, out Vector2 localPoint))
        {
            TargetAncoredPos = localPoint;
        }
        //----------加重中心からキャンバスローカル座標に変換END----------

        //----------共分散から主軸角度(ラジアン)と広がり幅を計算----------- //中心 (cx, cy) を基準にした相対座標 (dx, dy) から分散・共分散 (sxx, syy, sxy) を集計
        //領土がどの方向に伸びているかを求めるための準備段階   
        double sxx = 0.0, syy = 0.0, sxy = 0.0;
        for (int i = 0; i < worldPoints.Count; i++)
        {
            float w = (weights != null && i < weights.Count) ? Mathf.Max(0.0001f, weights[i]) : 1f;
            double dx = worldPoints[i].x - cx;
            double dz = worldPoints[i].z - cz;
            sxx += w * dx * dx;
            syy += w * dz * dz;
            sxy += w * dx * dz;
        }

        float angleDeg = 0f;        //領土が伸びている方向の回転角度
        float spanAlongAxis = 0f;   //主軸方向への投影幅

        if (worldPoints.Count >= 2)      //二つ以上のステートを持っている場合
        {
            double thetaRad = 0.5 * Math.Atan2(2.0 * sxy, sxx - syy);
            angleDeg = (float)(thetaRad * Mathf.Rad2Deg);

            while (angleDeg > 90f) angleDeg -= 180f;    //逆さまにならないように調整
            while (angleDeg < -90f) angleDeg += 180f;

            float rad = angleDeg * Mathf.Deg2Rad;
            float dirX = Mathf.Cos(rad);
            float dirZ = Mathf.Sin(rad);

            float minProj = float.MaxValue;
            float maxProj = float.MinValue;

            for (int i = 0; i < worldPoints.Count; i++)
            {
                float proj = (worldPoints[i].x - cx) * dirX + (worldPoints[i].z - cz) * dirZ;
                if (proj < minProj) minProj = proj;
                if (proj > maxProj) maxProj = proj;
            }

            spanAlongAxis = Mathf.Max(0f, maxProj - minProj);
        }

        TargetRot = Quaternion.Euler(0f, 0f, angleDeg);
        //----------共分散から主軸角度（ラジアン）と広がり幅を計算END-----------

        //----------広がり幅＋総重みからフォントサイズを決定-----------
        float sizeMetric = spanAlongAxis + Mathf.Sqrt((float)weightSum);
        float targetWidth = Mathf.Clamp(sizeMetric * m_WidthScale, m_MinWidth, m_MaxWidth);
        TargetSizeDelta = new Vector2(targetWidth, m_FixedHeight);
        //----------広がり幅＋総重みからフォントサイズを決定END-----------

        float t = 1f - Mathf.Exp(-m_SmoothSpeed * Time.deltaTime);
        LabelRect.anchoredPosition = Vector2.Lerp(LabelRect.anchoredPosition, TargetAncoredPos, t);
        LabelRect.localRotation = Quaternion.Slerp(LabelRect.localRotation, TargetRot, t);
        m_CountryNameText.rectTransform.sizeDelta = Vector2.Lerp(LabelRect.sizeDelta, TargetSizeDelta, t);
    }
}
