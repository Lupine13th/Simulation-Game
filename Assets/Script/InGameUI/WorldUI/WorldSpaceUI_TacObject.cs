using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WorldSpaceUI_TacObject : MonoBehaviour
{
    [Header("HPテキスト")]
    [SerializeField] private TextMeshProUGUI m_HPCountText;
    [Header("HPゲージ")]
    [SerializeField] private Image m_HPGage;
    [Header("ダメージテキストのアニメーション")]
    [SerializeField] private Animator m_DamageTextAnimation;
    [Header("ダメージテキスト")]
    [SerializeField] private TextMeshProUGUI m_DamageText;
    [Header("アイコン本体")]
    [SerializeField] private GameObject m_IconParent;
    [Header("アイコン背景")]
    [SerializeField] private Image m_IconBackGround;
    [Header("アイコンテクスチャ")]
    [SerializeField] private Image m_IconImage;
    [Header("アイコンテキスト")]
    [SerializeField] private TextMeshProUGUI m_IconText;
    [Header("ポインタが触れたら展開する部分")]
    [SerializeField] private CustomButton m_ClickableRect;

    public TacticsFieldObject ObjectData { get; private set; }

    private const float kGageMaxWidth = 90.0f;

    public Animator DamageTextAnimation => m_DamageTextAnimation;

    public void Init()
    {
        m_ClickableRect.onHover.AddListener(() => SetActiveIcon(true));
        m_ClickableRect.onHoverExit.AddListener(() => SetActiveIcon(false));
    }

    /// <summary>
    /// 補給拠点用のUIを設定
    /// </summary>
    /// <param name="supply"></param>
    public void SetSupplyBaseData(SupplyBase supply)
    {
        ObjectData = supply;
        m_IconImage.sprite = BattleSystemManager.Instance.FieldObjectIconTextureDict[ObjectType.SupplyBase];    //画像を取得
        m_IconText.SetText("補給拠点");
    }

    /// <summary>
    /// 補給拠点用のUIを設定
    /// </summary>
    /// <param name="supply"></param>
    public void SetTowerData(Tower tower)
    {
        ObjectData = tower;
        m_IconImage.sprite = BattleSystemManager.Instance.FieldObjectIconTextureDict[ObjectType.Tower];    //画像を取得
        m_IconText.SetText("狙撃やぐら");
    }

    public void UpdateUI()
    {
        m_HPCountText.SetText(ObjectData.HP.ToString());

        var HPPer = (float)ObjectData.HP / (float)ObjectData.MaxHP;

        m_HPGage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, HPPer * kGageMaxWidth);

        switch (ObjectData.TacState)
        {
            case TacticsState.Player:
                m_HPGage.color = Color.blue;
                m_IconBackGround.color = Color.blue;
                break;
            case TacticsState.Enemy:
                m_HPGage.color = Color.red;
                m_IconBackGround.color = Color.red;
                break;
            case TacticsState.None:
                m_HPGage.color = Color.gray;
                m_IconBackGround.color = Color.gray;
                break;
        }
    }

    public void InstantiateDamageText(int damage)
    {
        m_DamageText.SetText(damage.ToString());
        m_DamageTextAnimation.Play("DamageText", 0, 0.0f);
    }

    public void SetActiveIcon(bool on)
    {
        m_IconParent.SetActive(on);
    }
}
