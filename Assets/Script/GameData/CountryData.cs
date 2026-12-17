using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class CountryData
{
    /// <summary>
    /// 国家のID
    /// </summary>
    public int CountryID { get; private set; }

    /// <summary>
    /// 首都州のID
    /// </summary>
    public int CapitalStateID {  get; private set; }

    /// <summary>
    /// 全兵力
    /// </summary>
    public int AllSoldiers {  get; private set; }

    /// <summary>
    /// 最大総資金
    /// </summary>
    public int MaxFund { get; private set; } = 100000;

    /// <summary>
    /// 現在の総資金
    /// </summary>
    public int Fund { get; private set; } = 10000;

    /// <summary>
    /// 総収入
    /// </summary>
    public int AllIncome { get; private set; }

    /// <summary>
    /// 最大総資源
    /// </summary>
    public int MaxResource {  get; private set; } = 100000;

    /// <summary>
    /// 現在の総資源
    /// </summary>
    public int Resource {  get; private set; } = 10000;

    /// <summary>
    /// 総資源採掘量
    /// </summary>
    public int AllResource { get; private set; }

    /// <summary>
    /// 現在の総人口
    /// </summary>
    public int Population { get; private set; }

    /// <summary>
    /// 合計死傷者数
    /// </summary>
    public int DeathCount { get; private set; }

    /// <summary>
    /// 取得したステート数
    /// </summary>
    public int StateGetCount { get; private set; }

    /// <summary>
    /// 倒した勢力の数
    /// </summary>
    public int CountryKillCount { get; private set; }

    /// <summary>
    /// 大枠のイデオロギー
    /// </summary>
    public LIdeology LargeIdeology { get; private set; }

    /// <summary>
    /// 大枠内の細かいイデオロギー
    /// </summary>
    public string ForceIdeology { get; private set; }

    /// <summary>
    /// 国家名
    /// </summary>
    public string CountryName { get; private set; }

    /// <summary>
    /// 主要文化
    /// </summary>
    public Culture MainCountryCulture { get; private set; }

    /// <summary>
    /// 主要文化(日本語名)
    /// </summary>
    public string MainCountryCultureJP { get; private set; }

    /// <summary>
    /// 国旗ポートレート
    /// </summary>
    public Sprite CountryFlag { get; private set; }

    /// <summary>
    /// リーダーポートレート
    /// </summary>
    public Sprite LeaderPortrait { get; private set; }

    /// <summary>
    /// 文化のイメージ
    /// </summary>
    public Sprite CultureImage { get; private set; }

    /// <summary>
    /// 国家のステート上の色
    /// </summary>
    public Vector3 CountryColor { get; private set; }

    /// <summary>
    /// 軍団のリスト
    /// </summary>
    public List<Force> ForceList { get; private set; } = new List<Force>();

    /// <summary>
    /// 攻撃中の大軍団のリスト
    /// </summary>
    public Dictionary<State, ForceGroup> AttackingForceGroupDict { get; private set; } = new Dictionary<State, ForceGroup>();

    /// <summary>
    /// 駐屯中の大軍団のリスト
    /// </summary>
    public Dictionary<State, ForceGroup> GuardingForceGroupDict { get; private set; } = new Dictionary<State, ForceGroup>();

    /// <summary>
    /// 戦争中の勢力のリスト
    /// </summary>
    public List<CountryData> EnemyCountryList { get; private set; } = new List<CountryData>();

    /// <summary>
    /// 同盟中の勢力のリスト
    /// </summary>
    public List<CountryData> AlliesCountryList { get; private set; } = new List<CountryData>();

    /// <summary>
    /// 攻撃部隊を配置可能なリスト(プレイヤーが使用)
    /// </summary>
    public List<State> BorderStateList { get; private set; } = new List<State>();

    /// <summary>
    /// 防御部隊を配置可能なステートのリスト
    /// </summary>
    public List<State> GuarrisonStateList { get; private set; } = new List<State>();

    /// <summary>
    /// この勢力にいる指揮官のリスト
    /// </summary>
    public List<CommanderData> CommanderList { get; private set; } = new List<CommanderData>();

    /// <summary>
    /// 攻撃不可能なステートのリスト
    /// </summary>
    public List<State> AttackDisableStateList { get; private set; } = new List<State>();

    /// <summary>
    /// 国境ごとの戦闘モデル用辞書型
    /// </summary>
    public Dictionary<State, GameObject> BattleModelDict { get; private set; } = new Dictionary<State, GameObject>();

    /// <summary>
    /// 関係する周辺のステートの情報が入っている辞書型
    /// key:ターゲットとするステート value:そのステートを攻撃する国境プロヴィンスorそのステートの防衛を行う駐屯プロヴィンスのデータ
    /// </summary>
    public Dictionary<State, List<ClickableProvinceData>> RelateStateDict { get; private set; } = new Dictionary<State, List<ClickableProvinceData>>();

    /// <summary>
    /// 自分の所有している領内の民族ごとの人口データ
    /// </summary>
    public Dictionary<Culture, int> CulturePopulationDict { get; private set; } = new Dictionary<Culture, int>();

    /// <summary>
    /// この国家のプレイヤー
    /// </summary>
    public PlayerData OwnedPlayerData { get; private set; }

    /// <summary>
    /// 隣のステート
    /// </summary>
    public List<State> NeighborStateList { get; private set; } = new List<State>();

    private const string kLeaderPortraitFolderPath = "Assets/Texture/Portrait/Leader";

    /// <summary>
    /// インスタンス生成時に一番最初に呼ばれる
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public async Task Init(int index)
    {
        CountryID = index;

        int ideologyIndex = Random.Range(0, (int)LIdeology.Count);
        LargeIdeology = (LIdeology)ideologyIndex;                   //ランダムでイデオロギー設定

        Dictionary<LIdeology, List<string>> ideoloryTextDict = new Dictionary<LIdeology, List<string>>();   //イデオロギーごとの文字列

        string csvText = await AddressableManager.Instance.LoadCsvTextAsync(AddressableManager.Instance.MasterAddress[MasterData.Ideology]);    //勢力イデオロギーをcsvからリスト化して取得
        AddressableManager.Instance.ParseCsvIdeologyType(csvText, ideoloryTextDict);                        //勢力イデオロギーをcsvからリスト化して取得

        ForceIdeology = AddressableManager.Instance.GetRandomTextIdeoloryType(LargeIdeology, ideoloryTextDict); //勢力イデオロギーを入力

        //====================ステート上での色を設定======================
        float redValue = 0.1f * Random.Range(0, 10);
        float greenValue = 0.1f * Random.Range(0, 10);
        float blueValue = 0.1f * Random.Range(0, 10);

        CountryColor = new Vector3(redValue, greenValue, blueValue);
        //====================ステート上での色を設定End======================

        if (GameManager.Instance.BattleSystemMode == SystemMode.HardCore)   //戦闘システムがハードコアの時のみ、民族ごとの人口データを初期化する
        {
            CulturePopulationDict = new Dictionary<Culture, int>()
            {
                { Culture.Volnia, 0 },
                { Culture.Aurelia, 0 },
                { Culture.Erden, 0 },
                { Culture.Kasara, 0 },
                { Culture.Zarif, 0 },
                { Culture.Varnadi, 0 },
                { Culture.Longhua, 0 },
                { Culture.Manahiri, 0 },
            };
        }

        Debug.Log("この国家IDは" + CountryID + "で、イデオロギーは" + ForceIdeology + "です。");
    }

    public void InitEnlist()
    {
        ForceData force = BattleSystemManager.Instance.SetEnlistData(ForceType.Infantry);

        force.Soldiers = 1000;      //兵数セット
        force.OwnerCountry = this;  //所有勢力をセット
        force.Culture = BattleSystemManager.Instance.CultureDataDict[MainCountryCulture];

        EventEnlist(force);
        EventEnlist(force); //2000人徴兵しておく
    }

    /// <summary>
    /// 国家データを取得
    /// </summary>
    /// <returns></returns>
    public async Task SetCountryData()
    {
        //====================イデオロギーに応じた設定======================
        string foGoverment = AddressableManager.Instance.GetRandomTextIdeoloryType(LargeIdeology, FieldManager.Instance.FOGovermentDict); //国号を取得
        string Name = FieldManager.Instance.StateList[CapitalStateID].StateNameJP;    //国家の固有名を取得
        if (LargeIdeology == LIdeology.Nationalism)
        {
            Name = FieldManager.Instance.StateList[CapitalStateID].StateCultureJP;    //民族主義国家なら民族に
        }

        CountryName = Name + foGoverment;   //固有名＋政府形態

        CountryFlag = await GetRandomFlag(LargeIdeology);   //イデオロギーに応じた国旗を選択
        //====================イデオロギーに応じた設定End======================

        LeaderPortrait = await GetRandomLeader();   //リーダー割り当て

        MainCountryCulture = FieldManager.Instance.StateList[CapitalStateID].StateCulture;        //主要文化を首都に合わせる
        MainCountryCultureJP = FieldManager.Instance.StateList[CapitalStateID].StateCultureJP;

        CultureImage = FieldManager.Instance.StateList[CapitalStateID].CultureMark;
    }

    /// <summary>
    /// ランダムな国旗を取得
    /// </summary>
    /// <param name="ideology"></param>
    /// <returns></returns>
    public async Task<Sprite> GetRandomFlag(LIdeology ideology)
    {
        string flagId = "";
        do
        {
            string flagIndex = Random.Range(0, 4).ToString();

            switch (ideology)
            {
                case LIdeology.Liberalism:
                    flagId = "L" + flagIndex;
                    break;
                case LIdeology.Nationalism:
                    flagId = "N" + flagIndex;
                    break;
                case LIdeology.Socialism:
                    flagId = "S" + flagIndex;
                    break;
                case LIdeology.Militarism:
                    flagId = "M" + flagIndex;
                    break;
            }
        }
        while (FieldManager.Instance.UsedFlagID.Contains(flagId));    //もし既にこのIDが使用されていればdoに戻る

        FieldManager.Instance.AddUsedFlag(flagId);    //既に使用されている国旗リストに入れる

        return await AddressableManager.Instance.LoadSpriteAsync(flagId);
    }

    /// <summary>
    /// ランダムなリーダーを取得
    /// </summary>
    /// <returns></returns>
    public async Task<Sprite> GetRandomLeader()
    {
        int maxIndex = await AddressableManager.Instance.GetAddressableTextureCountAsync("Leader");
        int randomIndex = Random.Range(0, maxIndex);
        string leaderId = "Leader" + randomIndex;
        return await AddressableManager.Instance.LoadSpriteAsync(leaderId);
    }

    /// <summary>
    /// ランダムな指揮官を取得
    /// </summary>
    /// <returns></returns>
    public Sprite GetRandomCommanderPortrait()
    {
        int randomIndex = Random.Range(0, BattleSystemManager.Instance.CommanderPortraitList.Count);

        return BattleSystemManager.Instance.CommanderPortraitList[randomIndex];
    }

    /// <summary>
    /// 首都を設定
    /// </summary>
    /// <param name="id"></param>
    public void SetCapital(int id)
    {
        CapitalStateID = id;
    }

    /// <summary>
    /// 構造体データをもとに徴兵を行う
    /// </summary>
    /// <param name="data"></param>
    public void Enlist(ForceData data)
    {
        FieldManager manager = FieldManager.Instance;   //マネージャのインスタンス取得

        Force force = new Force();  //軍団インスタンス生成
        force.SetForceData(data);   //軍団情報をセット

        if (force.ForcesName == "" || force.ForcesName == null)
        {
            force.ChangeForceName("第" + (ForceList.Count + 1).ToString() + "軍団");
        }

        force.SetCommander(data.Commander); //指揮官をセット
        ForceList.Add(force);       //リストに追加

        Fund -= data.FundCost * data.Soldiers;          //資金消費
        Resource -= data.ResourceCost * data.Soldiers;  //資源消費

        if (GameManager.Instance.BattleSystemMode == SystemMode.HardCore)
        {
            ChangeCulturePopulationValue(-data.Soldiers, data.Culture.type);
        }
        else
        {
            ChangePopulationValue(-data.Soldiers);
        }


        if (OwnedPlayerData.IsPlayer)   //プレイヤーの時だけ
        {
            SetInventryUI();    //所持リソースUI更新

            BattleSystemManager.Instance.GetMenuDict()[MenuType.Forces].GetComponent<ForcesMenu>().UpdateForceUI(this); //プレイヤーの軍団メニューを更新
        }

        manager.SetForceOnState(manager.StateList[CapitalStateID], force);  //首都に駐屯部隊として出す

        //Debug.Log("徴兵完了:  兵種:" + data.ForceType + "  兵数:" + data.Soldiers + "  使用資金(残り):" + data.FundCost * data.Soldiers + "(" + Fund + ")" +"  使用資源(残り):" + data.ResourceCost * data.Soldiers + "(" + Resource + ")");
    }

    /// <summary>
    /// イベントで徴兵を行う　資源と資金の消費は無し
    /// </summary>
    /// <param name="data"></param>
    public void EventEnlist(ForceData data)
    {
        FieldManager manager = FieldManager.Instance;   //マネージャのインスタンス取得

        Force force = new Force();  //軍団インスタンス生成
        force.SetForceData(data);   //軍団情報をセット
        force.ChangeForceName("第" + (ForceList.Count + 1).ToString() + "軍団");
        force.SetCommander(InstantiateRandomCommander());
        ForceList.Add(force);       //リストに追加

        manager.SetForceOnState(manager.StateList[CapitalStateID], force);  //首都に駐屯部隊として出す
    }

    /// <summary>
    /// 対象の勢力と戦争状態になる
    /// </summary>
    /// <param name="enemydata"></param>
    public void DeclareWar(CountryData enemydata)
    {
        if (EnemyCountryList.Contains(enemydata) || enemydata.EnemyCountryList.Contains(this))  //お互いに既に戦争状態だった場合
        {
            return; //無視
        }

        Debug.Log(CountryName + "が" + enemydata.CountryName + "に対して宣戦布告");

        EnemyCountryList.Add(enemydata);        //この勢力の「戦争中の勢力リスト」に対象の勢力を加える
        enemydata.EnemyCountryList.Add(this);   //対象の勢力の「戦争中の勢力リスト」にこの勢力を加える

        NotificationManager.Instance.InstanciateDeclareWarNotice(this, enemydata);  //宣戦布告通知を生成
    }

    /// <summary>
    /// 対象の勢力と同盟状態になる
    /// </summary>
    /// <param name="targetdata"></param>
    public void FormAlliance(CountryData targetdata)
    {
        if (AlliesCountryList.Contains(targetdata) || targetdata.AlliesCountryList.Contains(this))  //お互いに既に同盟状態だった場合
        {
            return; //無視
        }

        AlliesCountryList.Add(targetdata);        //この勢力の「同盟中の勢力リスト」に対象の勢力を加える
        targetdata.AlliesCountryList.Add(this);   //対象の勢力の「同盟中の勢力リスト」にこの勢力を加える
    }

    /// <summary>
    /// プレイヤーのデータを取得
    /// </summary>
    /// <param name="data"></param>
    public void SetPlayerData(PlayerData data)
    {
        OwnedPlayerData = data;
    }

    /// <summary>
    /// 隣のステートを取得
    /// </summary>
    /// <param name="state"></param>
    public void SetNeighberState(State state)
    {
        if (!NeighborStateList.Contains(state))
        {
            NeighborStateList.Add(state);
        }
    }

    /// <summary>
    /// 1時間ごとの国家情報を更新
    /// </summary>
    public void UpdateCountryDataOnHour()
    {
        //====================「兵力」に関する情報の更新===================

        int currentAllSoldiers = 0;                     //現在の勢力の総兵数

        foreach (var force in AttackingForceGroupDict.Values.ToArray()) //攻撃部隊の処理
        {
            currentAllSoldiers += force.AllSoldier;     //軍団ごとの値を入力

            if (force.AttackingState != null && !force.InBattle)        //戦闘を行ったフラグを削除)           //現在侵略中のステートがあれば
            {
                force.GetListHead().Conquest();         //先頭の軍団に侵略を行わせる
            }

            if (!force.InBattle)                    //この時間に戦闘を行っていない
            {
                force.HealAllForces();                  //全部隊回復
            }
        }

        foreach (var force in GuardingForceGroupDict.ToArray())  //防御部隊の処理
        {
            currentAllSoldiers += force.Value.AllSoldier;   //軍団ごとの値を入力

            force.Key.ChangeStateStability(1.0f);

            if (!force.Value.InBattle)                      //この時間に戦闘を行っていない
            {
                force.Value.HealAllForces();                //全部隊回復
            }
        }

        AllSoldiers = currentAllSoldiers;                   //国家の全兵力のステータスに更新

        //====================「兵力」に関する情報の更新End===================


        //====================「AI思考」の更新===================

        if (!OwnedPlayerData.IsPlayer)    //もしプレイヤー国家じゃなかったら
        {
            OwnedPlayerData.UpdateAIThinkingOnHour();  //AIの思考を更新
        }

        //====================「AI思考」の更新===================
    }

    /// <summary>
    /// UpdateCountryDataOnHourの後に起きて欲しいこと
    /// </summary>
    public void LateUpdateCountryDataOnHour()
    {
        foreach (var force in AttackingForceGroupDict.Values.ToArray()) //攻撃部隊の処理
        {
            force.SetInBattle(false);
        }

        foreach (var force in GuardingForceGroupDict.Values.ToArray()) //攻撃部隊の処理
        {
            force.SetInBattle(false);
        }
    }


    /// <summary>
    /// 1日ごとの国家情報を更新
    /// </summary>
    public void UpdateCountryDataOnDate()
    {
        //====================「兵力」に関する情報の更新===================

        foreach (var force in AttackingForceGroupDict.Values.ToArray()) //攻撃部隊の処理
        {
            var result = force.CheckBattleResultOnDate();   //前日の全戦闘の結果を出す

            switch (result)    
            {
                case BattleResult.Win:                  //この一日は勝利
                    force.GetListHead().HealMorale(30); //士気が30回復する
                    break;
                case BattleResult.Lose:                 //この一日は敗北
                    force.GetListHead().DamagedMorale(10); //10パーセントの士気を失う
                    break;
                default:
                    break;
            }

            if (WorldUIManager.Instance.ForceUIDict.ContainsKey(force) && (result == BattleResult.Win || result == BattleResult.Lose))  //nullチェック&勝ちか負けの時だけ
            {
                WorldUIManager.Instance.ForceUIDict[force].SetResultText(result);   //この軍団用のUI
            }

            force.ResetBattleResult();
        }

        foreach (var force in GuardingForceGroupDict.Values.ToArray())  //防御部隊の処理
        {
            force.ResetBattleResult();  //戦闘履歴のリセットだけでいい
        }

        //====================「兵力」に関する情報の更新===================




        //====================「リソース」に関する情報の更新===================

        CalculateDateGDP();         //総出力を計算

        Fund += AllIncome;
        Resource += AllResource;

        if (Fund > MaxFund)     //最大資金を越えると
        {
            Fund = MaxFund;     //最大資金と同じ量になる
        }

        if (Resource > MaxResource) //最大資源を越えると
        {
            Resource = MaxResource; //最大資源と同じ量になる
        }

        if (OwnedPlayerData.IsPlayer)    //もしプレイヤー国家だったら
        {
            SetInventryUI();
        }

        //====================「リソース」に関する情報の更新End===================


        //====================「指揮官」に関する情報の更新===================

        foreach (var com in CommanderList)
        {
            com.UpdateCommanderDataOnDate();
        }

        //====================「指揮官」に関する情報の更新End===================


        //====================「AI思考」の更新===================

        if (!OwnedPlayerData.IsPlayer)    //もしプレイヤー国家じゃなかったら
        {
            OwnedPlayerData.UpdateAIThinkingOnDate();  //AIの思考を更新
        }

        //====================「AI思考」の更新End===================
    }

    /// <summary>
    /// インベントリUIに反映
    /// </summary>
    public void SetInventryUI()
    {
        InventryUIContainer container = new InventryUIContainer();  //リソースUIに反映する情報を作る

        container.fundRatio = (float)Fund / (float)MaxFund;
        container.resourceRatio = (float)Resource / (float)MaxResource;
        container.fund = Fund + "/" + MaxFund;
        container.resource = Resource + "/" + MaxResource;
        container.population = Population.ToString();

        BattleSystemManager.Instance.InventryUI.UpdateUI(container);   //UIに反映
    }

    /// <summary>
    /// 戦闘モデルのポインタをセット
    /// </summary>
    /// <param name="obj"></param>
    public void SetBattleModel(GameObject obj, State target)
    {
        BattleModelDict[target] = obj;
    }

    /// <summary>
    /// 隣接しているステート情報を取得するタイミングで辞書型のサイズを変更する
    /// </summary>
    public void RefreshBattleModelDict()
    {
        List<State> garbageStateList = new List<State>();

        foreach (var state in BattleModelDict.Keys)     //まずは要らないキーを排除する
        {
            if (BorderStateList.Contains(state))      //現在のステートが隣接ステートリスト内にある
            {
                continue;                               //無視
            }
            else                                        //現在のステートが隣接ステートリスト内にない
            {
                garbageStateList.Add(state);            //ゴミ箱に入れる
            }
        }

        for (int i = 0; i < garbageStateList.Count; i++)
        {
            BattleModelDict.Remove(garbageStateList[i]);//中身を削除
        }

        foreach (var state in BorderStateList)
        {
            if (BattleModelDict.ContainsKey(state)) //もし国境用のキーがあれば
            {
                continue;
            }
            else                                    //なければ
            {
                BattleModelDict.Add(state, null);   //空のキーを作る
            }
        }
    }

    /// <summary>
    /// この国家がこのステート上に駐屯部隊をおいているか
    /// </summary>
    /// <param name="state"></param>
    public List<Force> CheckForceOnThisState(State state)
    {
        List<Force> guarrisonList = new List<Force>();

        foreach (var force in ForceList)
        {
            if (force.CurrentGuarrisonState == state) //駐屯ステートと一致する
            {
                guarrisonList.Add(force);
            }
        }

        return guarrisonList;
    }

    /// <summary>
    /// この国家がこの国境上に侵攻部隊をおいているか
    /// </summary>
    /// <param name="state"></param>
    public List<Force> CheckForceOnThisStatesBorder(State state)
    {
        List<Force> forceList = new List<Force>();

        foreach (var force in ForceList)
        {
            if (force.CurrentTargetState == state)    //侵攻ステートと一致する
            {
                forceList.Add(force);
            }
        }

        return forceList;
    }

    /// <summary>
    /// 駐屯中の軍団でランダムな軍団を返す
    /// </summary>
    /// <returns></returns>
    public Force GetRandomFreeForce()
    {
        List<Force> freeForceList = new List<Force>();  //現在、駐屯中の軍団

        foreach(var force in ForceList)
        {
            if (force.CurrentTargetState == null)   //ターゲットが無い軍団の場合
            {
                freeForceList.Add(force);   //リストに追加
            }
        }

        if (freeForceList.Count == 0)   //自由な部隊が無ければ
        {
            return null;
        }

        var randomindex = Random.Range(0, freeForceList.Count); //インデックス内で乱数を取る

        return freeForceList[randomindex];
    }

    /// <summary>
    /// とあるステートを攻撃中の大軍団が所属しているステートをリスト化して返す
    /// </summary>
    /// <param name="targetState"></param>
    /// <returns></returns>
    public List<State> GetForceGroupAttackingBase(State targetState)
    {
        if (targetState == null)
        {
            return null;
        }

        if (!RelateStateDict.ContainsKey(targetState))
        {
            return null;
        }

        var attackingBaseList = new List<State>();  //この勢力がtargetStateに攻撃を行うラインがあるステートのリスト

        foreach (var prov in RelateStateDict[targetState])
        {
            if (!attackingBaseList.Contains(prov.province.OwnedState)) //まだリストにはいっていない
            {
                attackingBaseList.Add(prov.province.OwnedState);       //リストに追加
            }
        }

        return attackingBaseList;   //返す
    }

    /// <summary>
    /// この勢力が一日で取得する資金＆資源量を計算してAllIncomeとAllResourceに入れる
    /// </summary>
    public void CalculateDateGDP()
    {
        var stateList = FieldManager.Instance.GetOwnedStateList(this);    //所有している州を取得

        AllIncome = 0;
        AllResource = 0;

        if (stateList == null)
        {
            return;
        }

        foreach (var state in stateList)
        {
            AllIncome += state.Income;   //収入を追加
            AllResource += state.Yield; //資源を追加
        }

        AllSoldiers = 0;

        foreach (var force in ForceList)
        {
            AllSoldiers += force.Soldiers;
        }
    }

    /// <summary>
    /// 人口を追加
    /// </summary>
    public void AddStatePopulation(State state)
    {
        var statePop = state.Population;

        if (GameManager.Instance.BattleSystemMode == SystemMode.HardCore)
        {
            ChangeCulturePopulationValue(statePop, state.StateCulture);
        }
        else
        {
            ChangePopulationValue(statePop);
        }
    }

    /// <summary>
    /// 人口を減少
    /// </summary>
    public void RemoveStatePopulation(State state)
    {
        var statePop = state.Population;

        if (GameManager.Instance.BattleSystemMode == SystemMode.HardCore)
        {
            ChangeCulturePopulationValue(-statePop, state.StateCulture);
        }
        else
        {
            ChangePopulationValue(-statePop);
        }
    }

    /// <summary>
    /// ステート所有数の最大数を更新
    /// </summary>
    public void AddStateGetCount()
    {
        if (StateGetCount < FieldManager.Instance.GetOwnedStateList(this).Count)    //現在所有中のステートが過去の最大領域より大きい
        {
            StateGetCount = FieldManager.Instance.GetOwnedStateList(this).Count;    //その値に
        }
    }

    /// <summary>
    /// 崩壊させた勢力を追加
    /// </summary>
    public void AddCountryKillCount()
    {
        CountryKillCount++;
    }

    /// <summary>
    /// 崩壊させた勢力を追加
    /// </summary>
    public void AddDeathCount(int value)
    {
        DeathCount += value;
    }

    /// <summary>
    /// 資金の量を変更
    /// </summary>
    /// <param name="i"></param>
    public bool ChangeFund(int i)
    {
        if (Fund + i < 0)   //消費後に0未満になるならば
        {
            return false;
        }
        else if (Fund + i > MaxFund)    //最大値を越えるなら
        {
            Fund = MaxFund;
        }
        else
        {
            Fund += i;
        }

        if (this == BattleSystemManager.Instance.PlayerCountry)
        {
            SetInventryUI();
        }

        return true;
    }

    /// <summary>
    /// 資源の量を変更
    /// </summary>
    /// <param name="i"></param>
    public bool ChangeResource(int i)
    {
        if (Resource + i < 0)   //消費後に0未満になるならば
        {
            return false;
        }
        else if (Resource + i > MaxResource)    //最大値を越えるなら
        {
            Resource = MaxResource;
        }
        else
        {
            Resource += i;
        }

        if (this == BattleSystemManager.Instance.PlayerCountry)
        {
            SetInventryUI();
        }

        return true;
    }

    /// <summary>
    /// ランダムな指揮官を生成&リストに追加
    /// </summary>
    /// <returns></returns>
    public CommanderData InstantiateRandomCommander()
    {
        var data = new CommanderData();
        data.Init();
        data.SetPortrait(BattleSystemManager.Instance.PlayerCountry.GetRandomCommanderPortrait());       //ランダムなポートレートを割り当て
        CommanderList.Add(data);
        return data;
    }

    /// <summary>
    /// 人口値を変更(実際に変更した値を返す)
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public int ChangePopulationValue(int value)
    {
        var returnvalue = value;    //実際に変わった値
        var latePop = Population;   //変更前の人口

        if (Population + value < 0)    //0未満になる場合
        {
            Population = 0;
            returnvalue = latePop;
        }
        else
        {
            Population += value;
        }

        return returnvalue;
    }

    /// <summary>
    /// 民族ごとの人口値を変更(実際に変更した値を返す)
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public int ChangeCulturePopulationValue(int value, Culture culture)
    {
        var returnvalue = ChangePopulationValue(value);    //実際に変わった値
        var latePop = CulturePopulationDict[culture];   //変更前の人口

        if (CulturePopulationDict[culture] + returnvalue < 0)    //0未満になる場合
        {
            CulturePopulationDict[culture] = 0;
            returnvalue = latePop;
        }
        else
        {
            CulturePopulationDict[culture] += value;
        }

        return returnvalue;
    }

    /// <summary>
    /// このステートに対する命令を行っている大軍団
    /// </summary>
    /// <param name="state"></param>
    /// <returns></returns>
    public ForceGroup GetThisOrderGroup(State state)
    {
        foreach (var force in ForceList)
        {
            if (force.CurrentTargetState == state)
            {
                return force.BelongGroup;
            }
            else if (force.CurrentGuarrisonState == state)
            {
                return force.BelongGroup;
            }
        }

        return null;
    }

    /// <summary>
    /// この相手勢力が自勢力に対しての国境にどれだけ軍団を置いているか
    /// </summary>
    /// <param name="enemy"></param>
    /// <returns></returns>
    public int GetThisEnemysBorderSoldiers(CountryData enemy)
    {
        var frontSoldiers = 0;

        foreach (var relateState in enemy.RelateStateDict.Keys) //敵の抱えている国境を取得
        {
            if (relateState.OwnedCountry == this)   //この勢力に対する国境を発見
            {
                frontSoldiers += GetThisOrderGroup(relateState).AllSoldier;
            }
        }

        return frontSoldiers;
    }
}

public enum LIdeology
{
    Liberalism = 0,
    Nationalism = 1,
    Socialism = 2,
    Militarism = 3,
    Count = 4
}
