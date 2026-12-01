using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Slider = UnityEngine.UI.Slider;

[Serializable]
public struct EnlistData
{
    public ForceType ForceType;
    public int MaxSoldiers;
    public int MaxMorales;
    public int Attack;
    public int Defence;
    public int Occupy;
    public float MoveSpeed;
    public int FundCost;
    public int ResourceCost;
    public string ForceInfo;
}

public enum EnlistMenuWarning
{
    Fund,
    Resource,
    Both
}

public class EnlistMenu : TacticalMenu
{
    [Header("軍団名入力フィールド")]
    [SerializeField] private TMP_InputField m_ForcesNameInput;
    [Header("兵科テキスト")]
    [SerializeField] private TextMeshProUGUI m_ForcesTypeText;
    [Header("攻撃テキスト")]
    [SerializeField] private TextMeshProUGUI m_AttackText;
    [Header("防御テキスト")]
    [SerializeField] private TextMeshProUGUI m_DefenceText;
    [Header("占領テキスト")]
    [SerializeField] private TextMeshProUGUI m_OccupyText;
    [Header("速度テキスト")]
    [SerializeField] private TextMeshProUGUI m_SpeedText;
    [Header("兵科説明テキスト")]
    [SerializeField] private TextMeshProUGUI m_ForceInfoText;
    [Header("最大兵数テキスト")]
    [SerializeField] private TextMeshProUGUI m_MaxSoldierValueText;
    [Header("必要資金量テキスト")]
    [SerializeField] private TextMeshProUGUI m_NeedFundText;
    [Header("必要資源量テキスト")]
    [SerializeField] private TextMeshProUGUI m_NeedResourceText;
    [Header("残り資金量テキスト")]
    [SerializeField] private TextMeshProUGUI m_RestFundText;
    [Header("残り資源量テキスト")]
    [SerializeField] private TextMeshProUGUI m_RestResourceText;
    [Header("警告テキスト")]
    [SerializeField] private TextMeshProUGUI m_WarningText;
    [Header("警告ポップアップ")]
    [SerializeField] private GameObject m_WarningPopup;
    [Header("兵数入力フィールド")]
    [SerializeField] private TMP_InputField m_SoldierValueInput;
    [Header("兵数入力スライダー")]
    [SerializeField] private Slider m_SoldierSlider;
    [Header("攻撃ゲージ")]
    [SerializeField] private UnityEngine.UI.Image m_AttackGage;
    [Header("防御ゲージ")]
    [SerializeField] private UnityEngine.UI.Image m_DefenceGage;
    [Header("占領ゲージ")]
    [SerializeField] private UnityEngine.UI.Image m_OccupyGage;
    [Header("速度ゲージ")]
    [SerializeField] private UnityEngine.UI.Image m_SpeedGage;

    [Header("選択中の軍団を強調するシャドウ")]
    [SerializeField] private List<GameObject> m_SelectTypeShadowList = new List<GameObject>();

    [SerializeField] private ForcesMenu m_ForcesMenu;

    public int SoldierValue { get; private set; }

    public ForceData NewForcesData { get; private set; } = new ForceData();

    private ForceType m_SelectingType;

    private bool m_IsUpdating = false;

    private float m_WarninigTime = 0.0f;
    private const float kMaxWarninigTime = 3.0f;

    private const float kMaxGageWidth = 150.0f;
    private const float kMaxAttackPercent = 60.0f;
    private const float kMaxDefencePercent = 75.0f;
    private const float kMaxOccupyPercent = 30.0f;
    private const float kMaxSpeedkPercent = 10.0f;

    private void Start()
    {
        m_SoldierValueInput.onEndEdit.AddListener(OnSoldierInputEndEdit);  //兵数インプットをチェック
        m_SoldierValueInput.onValueChanged.AddListener(OnSoldierInputChanged);  //兵数インプットの値をスライダーに適応
        m_SoldierSlider.onValueChanged.AddListener(OnSliderValueChanged);     //スライダーの値を兵数インプットに適応
    }

    private void Update()
    {
        m_MaxSoldierValueText.SetText("/" + NewForcesData.MaxSoldiers);

        if (m_WarningPopup.activeSelf)
        {
            m_WarninigTime += Time.deltaTime;
        }

        if (m_WarninigTime > kMaxWarninigTime)  //3秒立てば
        {
            m_WarningPopup.SetActive(false);    //消す
        }
    }

    /// <summary>
    /// 兵科を選択する
    /// </summary>
    /// <param name="i"></param>
    public void SelectSoldierTyoe(int i)
    {
        var type = (ForceType)i;

        switch (type)
        {
            case ForceType.Infantry:
                m_ForcesTypeText.SetText("歩兵");
                break;
            case ForceType.Militia:
                m_ForcesTypeText.SetText("民兵");
                break;
            case ForceType.Artillery:
                m_ForcesTypeText.SetText("砲兵");
                break;
            case ForceType.Cavalry:
                m_ForcesTypeText.SetText("竜騎兵");
                break;
            case ForceType.Tank:
                m_ForcesTypeText.SetText("戦車兵");
                break;
        }

        UpdateSliderAndInputText(0);

        NewForcesData = BattleSystemManager.Instance.SetEnlistData(type);   //軍団データ更新

        m_AttackText.SetText(NewForcesData.Attack.ToString());      //攻撃力テキスト
        m_DefenceText.SetText(NewForcesData.Defense.ToString());    //防御力テキスト
        m_OccupyText.SetText(NewForcesData.Occupy.ToString());      //占領力テキスト
        m_SpeedText.SetText(NewForcesData.MoveSpeed.ToString());    //速度テキスト
        m_ForceInfoText.SetText(NewForcesData.ForceInfo.ToString());//解説テキスト

        m_AttackGage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ((float)NewForcesData.Attack / kMaxAttackPercent) * kMaxGageWidth);
        m_DefenceGage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ((float)NewForcesData.Defense / kMaxDefencePercent) * kMaxGageWidth);
        m_OccupyGage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ((float)NewForcesData.Occupy / kMaxOccupyPercent) * kMaxGageWidth);
        m_SpeedGage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ((float)NewForcesData.MoveSpeed / kMaxSpeedkPercent) * kMaxGageWidth);

        SetActiveSelectTypeShadow(type);
    }

    //-----------------|ボタン用|プレイヤーの調整項目に応じて徴兵を行うコマンド------------------
    public void EnlistCustomForce()
    {
        if (NewForcesData.FundCost * SoldierValue > BattleSystemManager.Instance.PlayerCountry.Fund && NewForcesData.ResourceCost * SoldierValue > BattleSystemManager.Instance.PlayerCountry.Resource)
        {
            SetActiveWarning(EnlistMenuWarning.Both);                                                               //両方足りなければ
            return;
        }
        else if (NewForcesData.FundCost * SoldierValue > BattleSystemManager.Instance.PlayerCountry.Fund)           //徴兵資金が足りなければ
        {
            SetActiveWarning(EnlistMenuWarning.Fund);
            return;
        }
        else if (NewForcesData.ResourceCost * SoldierValue > BattleSystemManager.Instance.PlayerCountry.Resource)    //徴兵資金が足りなければ
        {
            SetActiveWarning(EnlistMenuWarning.Resource);
            return;
        }

        CountryData countryData = BattleSystemManager.Instance.PlayerCountry;

        ForceData newforce = NewForcesData; //新しい軍団のバッファ

        newforce.ForcesName = m_ForcesNameInput.text;   //軍団名入力
        newforce.Soldiers = SoldierValue;               //兵数入力
        newforce.MaxSoldiers = SoldierValue;            //兵数入力
        newforce.OwnerCountry = countryData;

        NewForcesData = newforce;

        countryData.Enlist(NewForcesData);       //徴兵コマンド実行

        m_ForcesMenu.CloseEnlistMenu(); //徴兵メニュークローズ
    }

    /// <summary>
    /// メニュー初期化
    /// </summary>
    public void ResetEnlistMenu()
    {
        m_ForcesNameInput.text = "第" + (BattleSystemManager.Instance.PlayerCountry.ForceList.Count + 1).ToString() + "軍団"; ;
        SelectSoldierTyoe(0);
        m_SoldierSlider.value = 0;
    }

    /// <summary>
    /// スライダー変更時にテキストと連動する
    /// </summary>
    /// <param name="value"></param>
    private void OnSliderValueChanged(float value)
    {
        if (m_IsUpdating || m_SoldierValueInput.isFocused) 
            return;

        SoldierValue = (int)(value * NewForcesData.MaxSoldiers);  //最大値に対する割合をデータとして取得
        UpdateSliderAndInputText(SoldierValue);   //それをテキストに入力
    }

    /// <summary>
    /// 兵数インプットを入力完了時に発動
    /// 最大値、最小値以内かを確認
    /// </summary>
    /// <param name="text"></param>
    private void OnSoldierInputEndEdit(string text)
    {
        //もし何も入力されて無ければ、返す
        if (string.IsNullOrEmpty(text)) return;

        //数字しか取らないようにしてるけど一応数字化可能かチェック
        if (int.TryParse(text, out int value))
        {
            //兵数が最大よりも大きくないかクランプ
            int clampedValue = Mathf.Clamp(value, 0, NewForcesData.MaxSoldiers);

            //もし最大or0未満だったら最大か最小にする
            UpdateSliderAndInputText(clampedValue);
        }
    }

    /// <summary>
    /// 兵数インプット入力中に発動
    /// スライダー側に反映
    /// </summary>
    /// <param name="text"></param>
    private void OnSoldierInputChanged(string text)
    {
        if (m_IsUpdating || string.IsNullOrEmpty(text)) return;

        if (int.TryParse(text, out int value))
        {
            m_IsUpdating = true;
            m_SoldierSlider.value = (float)value / (float)NewForcesData.MaxSoldiers;
            SoldierValue = value;
            m_IsUpdating = false;
        }
    }

    /// <summary>
    /// スライダーとインプットを同期　valueには実数値
    /// </summary>
    /// <param name="value"></param>
    private void UpdateSliderAndInputText(int value)
    {
        m_IsUpdating = true;

        var country = BattleSystemManager.Instance.PlayerCountry;
        var fundDif = country.Fund - (int)value * NewForcesData.FundCost;
        var resourceDif = country.Resource - (int)value * NewForcesData.ResourceCost;

        if (fundDif >= 0)
        {
            m_RestFundText.color = Color.darkGreen;
        }
        else
        {
            m_RestFundText.color = Color.red;
        }

        if (resourceDif >= 0)
        {
            m_RestResourceText.color = Color.darkGreen;
        }
        else
        {
            m_RestResourceText.color = Color.red;
        }

        if (NewForcesData.MaxSoldiers != 0)
        {
            m_SoldierSlider.value = value / NewForcesData.MaxSoldiers;
        }
        else
        {
            m_SoldierSlider.value = 0;
        }
        m_SoldierValueInput.text = ((int)value).ToString(); //兵数テキスト変更
        m_NeedFundText.SetText(((int)value * NewForcesData.FundCost).ToString());          //必要資金テキスト変更
        m_NeedResourceText.SetText(((int)value * NewForcesData.ResourceCost).ToString());  //必要資源テキスト変更
        m_RestFundText.SetText("残り" + fundDif.ToString());
        m_RestResourceText.SetText("残り" + resourceDif.ToString());

        SoldierValue = value;

        m_IsUpdating = false;
    }

    /// <summary>
    /// 警告を出す
    /// </summary>
    /// <param name="warning"></param>
    private void SetActiveWarning(EnlistMenuWarning warning)
    {
        switch (warning)
        {
            case EnlistMenuWarning.Fund:
                m_WarningText.SetText("資金が足りません");
                break;
            case EnlistMenuWarning.Resource:
                m_WarningText.SetText("資源が足りません");
                break;
            case EnlistMenuWarning.Both:
                m_WarningText.SetText("資金・資源が足りません");
                break;
        }

        m_WarninigTime = 0;
        m_WarningPopup.SetActive(true);
    }

    /// <summary>
    /// 選択中の兵科のシャドウのみオンにする
    /// </summary>
    /// <param name="type"></param>
    private void SetActiveSelectTypeShadow(ForceType type)
    {
        var index = (int)type;

        for (int i = 0; i < m_SelectTypeShadowList.Count; i++)
        {
            if (i == index)
            {
                m_SelectTypeShadowList[i].SetActive(true);
            }
            else
            {
                m_SelectTypeShadowList[i].SetActive(false);
            }
        }
    }

    /// <summary>
    /// 現在の資源、資金、人口で徴兵できる限界値に兵数を合わせる
    /// </summary>
    public void AllValue()
    {
        var country = BattleSystemManager.Instance.PlayerCountry;
        float fundLimit = 0;
        float resourceLimit = 0;
        if (NewForcesData.FundCost != 0)
        {
            fundLimit = country.Fund / NewForcesData.FundCost;              //資金による徴兵可能人口
        }
        if (NewForcesData.ResourceCost != 0)
        {
            resourceLimit = country.Resource / NewForcesData.ResourceCost;  //資源による徴兵可能人口
        }
        
        var popLimit = country.Population;                                  //人口による徴兵可能人口

        var list = new List<float>() { fundLimit, resourceLimit, popLimit };
        list.Sort();    //小さい順に並び替え

        if (list[0] < 1000) //最小値が1000以下なら
        {
            UpdateSliderAndInputText((int)list[0]); //その値に
            return;
        }
        else
        {
            UpdateSliderAndInputText(NewForcesData.MaxSoldiers); //Maxの1000に
            return;
        }
    }
}
