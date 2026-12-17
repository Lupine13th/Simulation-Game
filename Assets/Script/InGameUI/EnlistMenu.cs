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
    Both,
    Commander,
    SoldierZero
}

public class EnlistMenu : TacticalMenuBase
{
    [Header("軍団名入力フィールド")]
    [SerializeField] private TMP_InputField m_ForcesNameInput;
    [Header("兵科テキスト")]
    [SerializeField] private TextMeshProUGUI m_ForcesTypeText;
    [Header("攻撃テキスト")]
    [SerializeField] private TextMeshProUGUI m_AttackText;
    [Header("防御テキスト")]
    [SerializeField] private TextMeshProUGUI m_DefenseText;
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
    [SerializeField] private UnityEngine.UI.Image m_DefenseGage;
    [Header("占領ゲージ")]
    [SerializeField] private UnityEngine.UI.Image m_OccupyGage;
    [Header("速度ゲージ")]
    [SerializeField] private UnityEngine.UI.Image m_SpeedGage;

    [Header("以下ハードコア用")]
    [Header("指揮官ポートレート")]
    [SerializeField] private UnityEngine.UI.Image m_CommanderPortrait;
    [Header("指揮官攻撃テキスト")]
    [SerializeField] private TextMeshProUGUI m_ComAttackText;
    [Header("指揮官防御テキスト")]
    [SerializeField] private TextMeshProUGUI m_ComDefenseText;
    [Header("指揮官策謀テキスト")]
    [SerializeField] private TextMeshProUGUI m_ComLogiticsText;
    [Header("指揮官補給テキスト")]
    [SerializeField] private TextMeshProUGUI m_ComSupplyText;
    [Header("指揮官文化名テキスト")]
    [SerializeField] private TextMeshProUGUI m_ComCultureNameText;
    [Header("指揮官文化テキスト")]
    [SerializeField] private TextMeshProUGUI m_ComCultureText;
    [Header("指揮官特性名テキスト")]
    [SerializeField] private TextMeshProUGUI m_ComCharacteristicNameText;
    [Header("指揮官特性テキスト")]
    [SerializeField] private TextMeshProUGUI m_ComCharacteristicText;

    [Header("兵士民族イメージ")]
    [SerializeField] private UnityEngine.UI.Image m_SolCultureImage;
    [Header("兵士民族名テキスト")]
    [SerializeField] private TextMeshProUGUI m_SolCultureNameText;
    [Header("兵士民族特性テキスト")]
    [SerializeField] private TextMeshProUGUI m_SolCultureInfoText;
    [Header("現在選択中の民族がどれだけ住んでいるかテキスト")]
    [SerializeField] private TextMeshProUGUI m_CulturePopulationText;

    [Header("攻撃バフゲージ")]
    [SerializeField] private UnityEngine.UI.Image m_AttackBuffGage;
    [Header("防御バフゲージ")]
    [SerializeField] private UnityEngine.UI.Image m_DefenseBuffGage;
    [Header("占領バフゲージ")]
    [SerializeField] private UnityEngine.UI.Image m_OccupyBuffGage;
    [Header("速度バフゲージ")]
    [SerializeField] private UnityEngine.UI.Image m_SpeedBuffGage;

    [Header("攻撃バフテキスト")]
    [SerializeField] private TextMeshProUGUI m_AttackBuffText;
    [Header("防御バフテキスト")]
    [SerializeField] private TextMeshProUGUI m_DefenseBuffText;
    [Header("占領バフテキスト")]
    [SerializeField] private TextMeshProUGUI m_OccupyBuffText;
    [Header("速度バフテキスト")]
    [SerializeField] private TextMeshProUGUI m_SpeedBuffText;

    [Header("資金コスト削減量テキスト")]
    [SerializeField] private TextMeshProUGUI m_FundCostCutText;
    [Header("資源コスト削減量テキスト")]
    [SerializeField] private TextMeshProUGUI m_ResourceCostCutText;

    [Header("選択中の軍団を強調するシャドウ")]
    [SerializeField] private List<GameObject> m_SelectTypeShadowList = new List<GameObject>();

    [SerializeField] private ForcesMenu m_ForcesMenu;

    public int SoldierValue { get; private set; }

    public ForceData NewForcesData { get; private set; } = new ForceData();

    /// <summary>
    /// 選択中の指揮官のインデックス
    /// </summary>
    public CommanderData SelectingCommander { get; private set; }

    /// <summary>
    /// 徴兵可能な民族をピックアップしたリスト
    /// </summary>
    public List<Culture> OwnCultureList { get; private set; } = new List<Culture>();

    /// <summary>
    /// 現在選択中の民族
    /// </summary>
    public Culture SelectingSoldierCulture { get; private set; }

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
        m_SoldierValueInput.onEndEdit.AddListener(OnSoldierInputEndEdit);       //兵数インプットをチェック
        m_SoldierValueInput.onValueChanged.AddListener(OnSoldierInputChanged);  //兵数インプットの値をスライダーに適応
        m_SoldierSlider.onValueChanged.AddListener(OnSliderValueChanged);       //スライダーの値を兵数インプットに適応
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

    public override void Init()
    {
        if (GameManager.Instance.BattleSystemMode == SystemMode.HardCore)
        {
            SelectingCommander = null;    //指揮官インデックスをリセット

            SetSelectingCommanderData();

            RefreshOwnCultureList();    //徴兵可能な民族リストを更新

            SelectingSoldierCulture = OwnCultureList[0];    //最初の民族を反映

            SetSoldierCulture(SelectingSoldierCulture);     //変更後のデータをUIに反映
        }

        SelectSoldierTyoe(0);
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
        m_DefenseText.SetText(NewForcesData.Defense.ToString());    //防御力テキスト
        m_OccupyText.SetText(NewForcesData.Occupy.ToString());      //占領力テキスト
        m_SpeedText.SetText(NewForcesData.MoveSpeed.ToString());    //速度テキスト
        m_ForceInfoText.SetText(NewForcesData.ForceInfo.ToString());//解説テキスト

        SetSoldierStatusGage(NewForcesData);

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
        else if (SelectingCommander == null)    //指揮官が任命されて無ければ
        {
            SetActiveWarning(EnlistMenuWarning.Commander);
            return;
        }
        else if (SoldierValue == 0)
        {
            SetActiveWarning(EnlistMenuWarning.SoldierZero);
            return;
        }

        CountryData countryData = BattleSystemManager.Instance.PlayerCountry;

        ForceData newforce = NewForcesData; //新しい軍団のバッファ

        newforce.ForcesName = m_ForcesNameInput.text;   //軍団名入力
        newforce.Soldiers = SoldierValue;               //兵数入力
        newforce.MaxSoldiers = SoldierValue;            //兵数入力
        newforce.Culture = BattleSystemManager.Instance.CultureDataDict[SelectingSoldierCulture];   //文化データを取得     
        newforce.OwnerCountry = countryData;
        newforce.Commander = SelectingCommander;

        NewForcesData = newforce;

        countryData.Enlist(NewForcesData);       //徴兵コマンド実行

        m_ForcesMenu.CloseEnlistMenu(); //徴兵メニュークローズ
    }

    /// <summary>
    /// メニュー初期化
    /// </summary>
    public void ResetEnlistMenu()
    {
        m_ForcesNameInput.text = "第" + (BattleSystemManager.Instance.PlayerCountry.ForceList.Count + 1).ToString() + "軍団";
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
            m_SoldierSlider.value = (float)value / (float)NewForcesData.MaxSoldiers;
        }
        else
        {
            m_SoldierSlider.value = 0;
        }
        m_SoldierValueInput.text = ((int)value).ToString(); //兵数テキスト変更

        m_NeedFundText.SetText(((int)(value * NewForcesData.GetFinalFundCost())).ToString());          //必要資金テキスト変更
        m_NeedResourceText.SetText(((int)(value * NewForcesData.GetFinalResourceCost())).ToString());  //必要資源テキスト変更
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
            case EnlistMenuWarning.Commander:
                m_WarningText.SetText("指揮官が任命されていません");
                break;
            case EnlistMenuWarning.SoldierZero:
                m_WarningText.SetText("兵数が０です");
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

        //var popLimit = country.Population;                                  

        var popLimit = 0;

        if (GameManager.Instance.BattleSystemMode == SystemMode.HardCore)   //戦闘システムがハードコアの時
        {
            popLimit = country.CulturePopulationDict[SelectingSoldierCulture];  //その民族の人口が最大値
        }
        else                                                                //カジュアルの時
        {
            popLimit = country.Population;                                  //全体人口による徴兵可能人口
        }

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

    /// <summary>
    /// 兵科のステータスを表すゲージのサイズを調整
    /// </summary>
    /// <param name="data"></param>
    public void SetSoldierStatusGage(ForceData data)
    {
        if (data == null)
        {
            
        }

        m_AttackGage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ((float)data.Attack / kMaxAttackPercent) * kMaxGageWidth);
        m_DefenseGage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ((float)data.Defense / kMaxDefencePercent) * kMaxGageWidth);
        m_OccupyGage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ((float)data.Occupy / kMaxOccupyPercent) * kMaxGageWidth);
        m_SpeedGage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ((float)data.MoveSpeed / kMaxSpeedkPercent) * kMaxGageWidth);

        CalculateBuff(ref data);

        if (GameManager.Instance.BattleSystemMode == SystemMode.HardCore)   //ハードコア時はバフとデバフをUIに反映する
        {
            m_AttackBuffGage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (((float)data.Attack + (float)data.AttackBuff) / kMaxAttackPercent) * kMaxGageWidth);       //バフ側のゲージを更新
            m_DefenseBuffGage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (((float)data.Defense + (float)data.DefenseBuff) / kMaxDefencePercent) * kMaxGageWidth);   

            SetActiveBuffText(m_AttackBuffText, data.AttackBuff);   //バフテキストを更新
            SetActiveBuffText(m_DefenseBuffText, data.DefenseBuff);

            SetActiveBuffText(m_FundCostCutText, data.FundBuffPercent);
            SetActiveBuffText(m_ResourceCostCutText, data.ResourceBuffPercent);
        }
    }

    //-------------------------------ハードコア専用メソッド-------------------------------

    /// <summary>
    /// 選択中の指揮官の情報を反映
    /// </summary>
    public void SetSelectingCommanderData()
    {
        CommanderData data = SelectingCommander;    //現在選択中の指揮官データを取得

        if (data == null)   //選択されている指揮官がいない
        {
            m_CommanderPortrait.sprite = BattleSystemManager.Instance.NullCommanderPortrait;             //ポートレート
            m_ComAttackText.SetText("");        //攻撃
            m_ComDefenseText.SetText("");      //防御
            m_ComLogiticsText.SetText("");    //策謀
            m_ComSupplyText.SetText("");        //補給
            m_ComCultureNameText.SetText("なし"); //民族名
            m_ComCultureText.SetText("なし");    //民族特性
            m_ComCharacteristicNameText.SetText("なし");  //特性名
            m_ComCharacteristicText.SetText("なし");     //特性
        }
        else　               //選択されている指揮官がいる
        {
            m_CommanderPortrait.sprite = data.Portrait;             //ポートレート
            m_ComAttackText.SetText(data.Attack.ToString());        //攻撃
            m_ComDefenseText.SetText(data.Defense.ToString());      //防御
            m_ComLogiticsText.SetText(data.Logitics.ToString());    //策謀
            m_ComSupplyText.SetText(data.Supply.ToString());        //補給
            m_ComCultureNameText.SetText(data.OwnCulture.dispName); //民族名
            m_ComCultureText.SetText(data.OwnCulture.comBuff.valueInfo);    //民族特性
            m_ComCharacteristicNameText.SetText(data.OwnCharacteristic.dispName);  //特性名
            m_ComCharacteristicText.SetText(data.OwnCharacteristic.buff.valueInfo);     //特性
        }

        NewForcesData.Commander = data;

        SetSoldierStatusGage(NewForcesData);
    }

    /// <summary>
    /// 配属する指揮官を変更＆徴兵メニューの表示を更新
    /// </summary>
    /// <param name="index"></param>
    public void SetSelectingCommander(CommanderData data)
    {
        if (data.BelongForce != null)
        {
            return;
        }

        SelectingCommander = data;
        SetSelectingCommanderData();
        CloseCommanderMenu();
    }

    /// <summary>
    /// -----ボタン用-----指揮官メニュー表示＆データを入力
    /// </summary>
    public void OpenCommanderMenu()
    {
        BattleSystemManager.Instance.OpenCommanderWindow();
    }

    /// <summary>
    /// -----ボタン用-----指揮官メニュー非表示
    /// </summary>
    public void CloseCommanderMenu()
    {
        BattleSystemManager.Instance.MenuDict[MenuType.Commander].gameObject.SetActive(false);
    }

    /// <summary>
    /// 兵士の民族UIに適応
    /// </summary>
    public void SetSoldierCulture(Culture culture)
    {
        var data = BattleSystemManager.Instance.CultureDataDict[culture];

        m_SolCultureImage.sprite = data.mark;
        m_SolCultureNameText.SetText(data.dispName); //効果名
        m_SolCultureInfoText.SetText(data.solBuff.valueInfo);//効果内容
        m_CulturePopulationText.SetText(BattleSystemManager.Instance.PlayerCountry.CulturePopulationDict[data.type] + "人");

        SetSoldierStatusGage(NewForcesData);
    }

    /// <summary>
    /// 徴兵可能な民族リストを更新
    /// </summary>
    public void RefreshOwnCultureList()
    {
        OwnCultureList.Clear();

        foreach (var pop in BattleSystemManager.Instance.PlayerCountry.CulturePopulationDict)   //プレイヤー国家の民族ごとの徴兵可能人口を取得
        {
            if (pop.Value != 0)
            {
                OwnCultureList.Add(pop.Key);    //人口が要ればリストに追加
            }
        }

        m_SoldierSlider.value = 0;
        SoldierValue = 0;
    }

    /// <summary>
    /// -----ボタン用-----兵士の民族切り替えボタン押下時に現在選択中の民族を変更
    /// </summary>
    public void ChangeCulturebutton()
    {
        var currentIndex = 0;

        for (int i = 0; i < OwnCultureList.Count; i++)
        {
            if (SelectingSoldierCulture == OwnCultureList[i])   //現在のインデックスを取得
            {
                currentIndex = i;
                break;
            }
        }

        if (currentIndex + 1 > OwnCultureList.Count - 1)
        {
            currentIndex = 0;
        }
        else
        {
            currentIndex++;
        }

        SelectingSoldierCulture = OwnCultureList[currentIndex]; //選択中の民族をひとつ進める

        SetSoldierCulture(SelectingSoldierCulture); //変更後のデータをUIに反映
    }

    /// <summary>
    /// 徴兵前に確認可能なバフを計算
    /// </summary>
    public void CalculateBuff(ref ForceData data)
    {
        if (!gameObject.activeSelf)
        {
            return;
        }

        data.ResetBuff();

        BuffData characteristicBuff = default;
        BuffData comCultureBuff = default;

        if(SelectingCommander != null)
        {
            characteristicBuff = SelectingCommander.OwnCharacteristic.buff;
            comCultureBuff = SelectingCommander.OwnCulture.comBuff;
        }

        var solCultureBuff = BattleSystemManager.Instance.CultureDataDict[SelectingSoldierCulture].solBuff;

        if (data.ForceType == characteristicBuff.buffTarget) //指揮官特性
        {
            GetBuffTypeValue(characteristicBuff, ref data);
        }

        if (data.ForceType == comCultureBuff.buffTarget)
        {
            GetBuffTypeValue(comCultureBuff, ref data);
        }

        if (data.ForceType == solCultureBuff.buffTarget)
        {
            GetBuffTypeValue(solCultureBuff, ref data);
        }
    }

    /// <summary>
    /// バフの種類によって返す値を変える
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    public void GetBuffTypeValue(BuffData data, ref ForceData fdata)
    {
        var type = data.type;

        switch (type)
        {
            case BuffType.Attack:
                fdata.AttackBuff += (float)fdata.Attack * (float)data.percent;
                break;
            case BuffType.Defense:
                fdata.DefenseBuff += (float)fdata.Defense * (float)data.percent;
                break;
            case BuffType.Occupy:
                break;
            case BuffType.Speed:
                break;
            case BuffType.Cost:
                fdata.FundBuffPercent += data.percent;
                fdata.ResourceBuffPercent += data.percent;
                break;
        }
    }

    /// <summary>
    /// バフ量テキストをオンorオフ
    /// </summary>
    /// <param name="text"></param>
    /// <param name="value"></param>
    public void SetActiveBuffText(TextMeshProUGUI text, float value)
    {
        if (value == 0) //バフもデバフもない場合
        {
            text.gameObject.SetActive(false);   //テキストを非表示
            return;
        }

        int valueInt = (int)value;      //整数値

        text.gameObject.SetActive(true);//テキストをオン

        if (valueInt > 0)   //強化の場合
        {
            text.color = Color.skyBlue; //水色に設定

            text.SetText("+" + valueInt.ToString());  //テキストを設定
        }
        else
        {
            text.color = Color.red; //赤色に設定

            text.SetText(valueInt.ToString());  //テキストを設定
        }

        if (valueInt == 0)  //コスト側の処理
        {
            if (value < 0)      //コスト減の場合
            {
                text.color = Color.darkGreen; //深緑色に設定

                text.SetText((value * 100f).ToString() + "%");  //テキストを設定
            }
            else                //コスト増の場合
            {
                text.color = Color.red; //赤色に設定

                text.SetText("+" + (value * 100f).ToString());  //テキストを設定
            }
        }
    }
}
