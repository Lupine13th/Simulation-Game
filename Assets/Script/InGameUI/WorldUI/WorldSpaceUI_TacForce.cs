using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WorldSpaceUI_TacForce : MonoBehaviour
{
    [Header("----------小バージョンのコンポーネント---------")]
    [Header("小バージョン本体")]
    [SerializeField] private GameObject m_SmallObject;
    [Header("兵数カウント(小)")]
    [SerializeField] private TextMeshProUGUI m_SmallSoldierCount;
    [Header("背景色")]
    [SerializeField] private Image m_SmallBackGround;
    [Header("ブッシュの中にいるイメージ")]
    [SerializeField] private Image m_SmallUnBushImage;
    [Header("----------大バージョンのコンポーネント---------")]
    [Header("大バージョン本体")]
    [SerializeField] private GameObject m_LargeObject;
    [Header("ポートレート(大)")]
    [SerializeField] private Image m_LargePortrait;
    [Header("攻撃力テキスト(大)")]
    [SerializeField] private TextMeshProUGUI m_LargeAttackText;
    [Header("防御力テキスト(大)")]
    [SerializeField] private TextMeshProUGUI m_LargeDefenseText;
    [Header("速度テキスト(大)")]
    [SerializeField] private TextMeshProUGUI m_LargeSpeedText;
    [Header("兵数テキスト(大)")]
    [SerializeField] private TextMeshProUGUI m_LargeSoldierText;
    [Header("士気テキスト(大)")]
    [SerializeField] private TextMeshProUGUI m_LargeMoraleText;
    [Header("兵数ゲージ")]
    [SerializeField] private Image m_LargeSoldierGage;
    [Header("士気ゲージ")]
    [SerializeField] private Image m_LargeMoraleGage;
    [Header("背景色")]
    [SerializeField] private Image m_LargeBackGround;
    [Header("ブッシュの中にいるイメージ")]
    [SerializeField] private Image m_LargeUnBushImage;
    [Header("-------------------")]
    [Header("UI全体の親(見えるか見えないかを司るもの)")]
    [SerializeField] private GameObject m_UIParent;
    [Header("クリック可能範囲(大小関係なく)")]
    [SerializeField] private CustomButton m_ClickableRect;
    [Header("選択中であることをあらわすUI")]
    [SerializeField] private GameObject m_SelectingImage;
    [Header("ダメージ量のテキストアニメーション")]
    [SerializeField] private Animator m_DamagedTextAnimator;
    [Header("ダメージ量のテキスト")]
    [SerializeField] private TextMeshProUGUI m_DamagedText;
    [Header("撃破時のアニメーション")]
    [SerializeField] private GIFPlayer m_DefeatAnimObj;

    /// <summary>
    /// このUIがどの軍団を表すか
    /// </summary>
    public TacticsForce TacForceData {  get; private set; }

    private float m_DeathCount = 0;

    private const float kGageWidth = 95;
    private const float kDeathCount = 1.5f;

    public CustomButton ClickableRect => m_ClickableRect;

    private void Update()
    {
        if (TacForceData.IsDead)
        {
            m_DeathCount += Time.deltaTime;

            if (kDeathCount < m_DeathCount)
            {
                if (TacticsBattleManager.Instance.PlayerTacticsForceList.Contains(TacForceData))
                {
                    TacticsBattleManager.Instance.PlayerTacticsForceList.Remove(TacForceData);  //軍団オブジェクトをリストから破棄
                    Destroy(TacticsBattleManager.Instance.TacForceUIDict[TacForceData].gameObject); //UIオブジェクトを破壊
                    TacticsBattleManager.Instance.TacForceUIDict.Remove(TacForceData);          //UIも破棄
                }
                else if (TacticsBattleManager.Instance.EnemyTacticsForceList.Contains(TacForceData))
                {
                    TacticsBattleManager.Instance.EnemyTacticsForceList.Remove(TacForceData);
                }

                Destroy(TacForceData.gameObject);
                Destroy(gameObject);
                WorldUIManager.Instance.TacForceUIDict.Remove(TacForceData);

                TacticsBattleManager.Instance.AddDefeatForceCount(TacForceData.TacState);
            }
        }
    }

    /// <summary>
    /// UIにデータを転送
    /// </summary>
    public void SetUIData(TacticsForce data)
    {
        TacForceData = data;

        if (data.TacState == TacticsState.Player)
        {
            m_SmallBackGround.color = Color.deepSkyBlue;
            m_LargeBackGround.color = Color.deepSkyBlue;
            m_ClickableRect.onClick.AddListener(() => TacticsBattleManager.Instance.SetSelectingTacForce(this));
        }
        else
        {
            m_SmallBackGround.color = Color.pink;
            m_LargeBackGround.color = Color.pink;
            m_ClickableRect.onClick.AddListener(() => TacticsBattleManager.Instance.OrderMoveToClickTacForceWorldUI(this));
        }

        UpdateUI();

        m_ClickableRect.onHover.AddListener(() => OpenLargeUI());       //ポイント時、UIを展開
        m_ClickableRect.onHoverExit.AddListener(() => CloseLargeUI());  //離れた時、UIを収縮
    }

    public void UpdateUI()
    {
        if (m_SmallObject.activeSelf)
        {
            m_SmallSoldierCount.SetText(TacForceData.Soldiers.ToString());  //小テキストHP

            if (TacForceData.CurrentTerrain == TacticsTerrain.Bush)
            {
                if (TacForceData.TacState == TacticsState.Enemy)    //敵軍団だったら
                {
                    m_UIParent.gameObject.SetActive(false);
                    return;
                }
                m_SmallUnBushImage.gameObject.SetActive(true);
            }
            else
            {
                if (TacForceData.TacState == TacticsState.Enemy)    //敵軍団だったら
                {
                    m_UIParent.gameObject.SetActive(true);
                }
                m_SmallUnBushImage.gameObject.SetActive(false);
            }
        }

        if (m_LargeObject.activeSelf)
        {
            if (TacForceData.CurrentTerrain == TacticsTerrain.Bush)
            {
                if (TacForceData.TacState == TacticsState.Enemy)    //敵軍団だったら
                {
                    m_UIParent.gameObject.SetActive(false);
                    return;
                }
                m_LargeUnBushImage.gameObject.SetActive(true);
            }
            else
            {
                if (TacForceData.TacState == TacticsState.Enemy)    //敵軍団だったら
                {
                    m_UIParent.gameObject.SetActive(true);
                }
                m_LargeUnBushImage.gameObject.SetActive(false);
            }

            m_LargePortrait.sprite = TacForceData.ThisForceData.Commander.Portrait;
            m_LargeAttackText.SetText(TacForceData.DefaultAttack.ToString());
            m_LargeDefenseText.SetText(TacForceData.DefaultDefense.ToString());
            m_LargeSpeedText.SetText(TacForceData.FinalSpeed.ToString());

            if (TacForceData.FinalSpeed > TacForceData.DefaultSpeed)
            {
                m_LargeSpeedText.color = Color.green;
            }
            else if (TacForceData.FinalSpeed < TacForceData.DefaultSpeed)
            {
                m_LargeSpeedText.color = Color.red;
            }
            else
            {
                m_LargeSpeedText.color = Color.black;
            }

            m_LargeSoldierText.SetText(TacForceData.Soldiers.ToString() + "/" + TacForceData.MaxSoldiers.ToString());
            m_LargeMoraleText.SetText(((int)TacForceData.Morale).ToString() + "/" + ((int)TacForceData.MaxMorale).ToString());

            m_LargeSoldierGage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ((float)TacForceData.Soldiers / (float)TacForceData.MaxSoldiers) * kGageWidth);
            m_LargeMoraleGage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (TacForceData.Morale / TacForceData.MaxMorale) * kGageWidth);
        }
    }

    /// <summary>
    /// 大UIを表示
    /// </summary>
    public void OpenLargeUI()
    {
        m_SmallObject.SetActive(false);
        m_LargeObject.SetActive(true);
    }

    /// <summary>
    /// 大UIを非表示
    /// </summary>
    public void CloseLargeUI()
    {
        m_SmallObject.SetActive(true);
        m_LargeObject.SetActive(false);
    }

    /// <summary>
    /// 選択中を表すテクスチャを変更
    /// </summary>
    /// <param name="on"></param>
    public void ChangeSelectingImage(bool on)
    {
        m_SelectingImage.SetActive(on);
    }

    /// <summary>
    /// ダメージテキスト再生
    /// </summary>
    /// <param name="damage"></param>
    public void InstantiateDamageText(int damage)
    {
        m_DamagedText.SetText(damage.ToString());
        //m_DamagedText.gameObject.SetActive(true);
        m_DamagedTextAnimator.Play("DamageText",0 , 0.0f);
    }

    /// <summary>
    /// 撃破アニメーション再生
    /// </summary>
    public void SetActiveDefeatAnim()
    {
        m_DefeatAnimObj.PlayGif();
    }
}
