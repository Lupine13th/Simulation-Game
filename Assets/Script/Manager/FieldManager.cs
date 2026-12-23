using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using static Province;

public enum ProvinceColor
{
    Border,
    Default,
    Selecting
}

public enum TimeType
{
    Year,
    Month,
    Day,
    Hour
}

public enum Culture
{
    Volnia = 0,
    Aurelia = 1,
    Erden = 2,
    Kasara = 3,
    Zarif = 4,
    Varnadi = 5,
    Longhua = 6,
    Manahiri = 7,
    Count
}

public enum ForcePositionType
{
    Border,
    Guarrison,
}

public struct ClickableProvinceData
{
    public ForcePositionType type;
    public List<State> selectableState;
    public Province province;
}

public struct BuildingData
{
    public BuildingType type;
    public string dispName;
    public string value;
    public int fundCost;
    public int resourceCost;
}


public class FieldManager : SingletonManager<FieldManager>
{
    [Header("生成されたステートのリスト")]
    [SerializeField] private List<State> m_StateList  = new List<State>();                                              //全ステートリスト

    public List<CountryData> CountryList { get; private set; } = new List<CountryData>();

    [Header("ステートのプレファブ")]
    [SerializeField] private State m_StatePrefab;

    [Header("プレイヤーデータのプレファブ")]
    [SerializeField] private PlayerData m_PlayerDataPrefab;

    [Header("データオブジェクト置き場")]
    [SerializeField] private Transform m_PlayerDataListParent;

    [Header("ステートの親")]
    [SerializeField] private Transform m_Continent;

    [Header("生成されるステート数(調整用)")]
    [SerializeField] private int m_StateCount;

    [Header("生成される勢力数(調整用)")]
    [SerializeField] private int m_CountryCount;
    [Header("チュートリアルモード(調整用)")]
    [SerializeField] private bool m_TutorialMode = false;

    public List<State> StateList => m_StateList;

    public List<string> UsedFlagID { get; private set; } = new List<string>(); //そのイデオロギーの国家のカウント

    private Dictionary<SpeedState, float> m_UpdateDurationDict = new Dictionary<SpeedState, float>()
    {
        { SpeedState.High, 0.1f },
        { SpeedState.Middle, 0.5f },
        { SpeedState.Slow, 1.0f },
    };


    /// <summary>
    /// プロヴィンスの座標をキーに入っているディクショナリー
    /// </summary>
    public Dictionary<Vector2Int, Province> ProvinceDict { get; private set; } = new Dictionary<Vector2Int, Province>();

    /// <summary>
    /// プロヴィンスの座標をキーに入っているディクショナリー
    /// </summary>
    public Dictionary<Vector2Int, Province> BorderProvinceDict { get; private set; } = new Dictionary<Vector2Int, Province>();

    /// <summary>
    /// 外縁プロヴィンスが入っているディクショナリー
    /// </summary>
    public Dictionary<Vector2Int, Province> OutSideProvinceDict { get; private set; } = new Dictionary<Vector2Int, Province>();

    public Dictionary<int, StateData> StateDataDict { get; private set; } = new Dictionary<int, StateData>();   //ステートデータ
    public Dictionary<LIdeology, List<string>> FOGovermentDict { get; private set; } = new Dictionary<LIdeology, List<string>>();
    public Dictionary<BuildingType, BuildingData> BuildingDataDict { get; private set; } = new Dictionary<BuildingType, BuildingData>();
    public Dictionary<TimeType, int> FieldTime { get; private set; } = new Dictionary<TimeType, int>()
    {
        { TimeType.Year, 2026 },
        { TimeType.Month, 1 },
        { TimeType.Day, 1 },
        { TimeType.Hour, 0 }
    };

    public Dictionary<StateColorType, Vector3> StateColorDict { get; private set; } = new Dictionary<StateColorType, Vector3>()
    {
        { StateColorType.Selecting, new Vector3(0.16f, 1.0f, 0.22f) },
        { StateColorType.Border, new Vector3(1.0f, 0.2f, 0.2f) },
        { StateColorType.Guarrison, new Vector3(0.2f, 0.2f, 1.0f) },
        { StateColorType.AttackDisable, new Vector3(0.8f, 0.0f, 0.8f) },
    };

    public Dictionary<PlayerData, CountryData> CountryDictPlayerKey { get; private set; } = new Dictionary<PlayerData, CountryData>();

    public SpeedState PlayingSpeed { get; private set; } = SpeedState.Slow;

    private float m_Duration = 0;

    /// <summary>
    /// 経過時間計算用
    /// </summary>
    public int TimeCount { get; private set; }

    public bool IsPlaying { get; private set; } = false;


    async void Start()
    {
        BattleSystemManager.Instance.TimeCounterUI.TimerText.SetText(FieldTime[TimeType.Hour].ToString() + ". " + FieldTime[TimeType.Day].ToString() + ". " + FieldTime[TimeType.Month].ToString() + ". " + FieldTime[TimeType.Year].ToString());

        var csv = await AddressableManager.Instance.LoadCsvTextAsync(AddressableManager.Instance.MasterAddress[MasterData.ComCharacteristic]);
        AddressableManager.Instance.ParseCsvCommanderCharacteristicData(csv, BattleSystemManager.Instance.ComCharacteristicDict);               //指揮官特性を取得

        csv = await AddressableManager.Instance.LoadCsvTextAsync(AddressableManager.Instance.MasterAddress[MasterData.Culture]);
        AddressableManager.Instance.ParseCsvCultureData(csv, BattleSystemManager.Instance.CultureDataDict);                                 //文化ステータスを取得

        csv = await AddressableManager.Instance.LoadCsvTextAsync(AddressableManager.Instance.MasterAddress[MasterData.BattleAnalysis]);
        AddressableManager.Instance.ParseCsvBattleAnalysisData(csv, BattleSystemManager.Instance.BattleAnalysisDict);                                 //戦況分析テキストを取得

        //=====================ステート生成フェーズ====================
        List<int> instancedId = new List<int>();
        string stateMasterData = await AddressableManager.Instance.LoadCsvTextAsync(AddressableManager.Instance.MasterAddress[MasterData.State]);
        AddressableManager.Instance.ParseCsvStateData(stateMasterData, StateDataDict);  //stateDataDictにintをキーにデータを入れる

        Vector3 stateBasePosition = Vector3.zero;
        State currentState = null;
        currentState = Instantiate(m_StatePrefab, stateBasePosition, Quaternion.identity, m_Continent);  //原点のステートを生成
        await currentState.Init();                                                                       //ステートの初期化
        await currentState.SetStateData(AddressableManager.Instance.GetRandomStateData(instancedId, StateDataDict)); //ステートデータを入力

        m_StateList.Add(currentState);

        if (!m_TutorialMode)
        {
            for (int i = 1; i < m_StateCount; i++)
            {
                CheckOutSideProvince();

                int random = UnityEngine.Random.Range(0, OutSideProvinceDict.Count);    //ランダム数を出す
                stateBasePosition = OutSideProvinceDict.ElementAt(random).Value.transform.position; //インデックスからランダムで取得
                currentState = Instantiate(m_StatePrefab, stateBasePosition, Quaternion.identity, m_Continent);  //周りのステートを生成
                await currentState.Init();
                await currentState.SetStateData(AddressableManager.Instance.GetRandomStateData(instancedId, StateDataDict)); //ステートデータを入力

                m_StateList.Add(currentState);
            }
        }
        else
        {
            CheckOutSideProvince();

            int count = 0;    //チュートリアル時はベースとするプロヴィンスを固定しどっちの勢力もStateList[0]を中心とするようにする
            stateBasePosition = OutSideProvinceDict.ElementAt(count).Value.transform.position; //インデックスからランダムで取得
            currentState = Instantiate(m_StatePrefab, stateBasePosition, Quaternion.identity, m_Continent);  //周りのステートを生成
            await currentState.Init();
            await currentState.SetStateData(AddressableManager.Instance.GetRandomStateData(instancedId, StateDataDict)); //ステートデータを入力

            m_StateList.Add(currentState);

            count = 7;
            stateBasePosition = OutSideProvinceDict.ElementAt(count).Value.transform.position; //インデックスからランダムで取得
            currentState = Instantiate(m_StatePrefab, stateBasePosition, Quaternion.identity, m_Continent);  //周りのステートを生成
            await currentState.Init();
            await currentState.SetStateData(AddressableManager.Instance.GetRandomStateData(instancedId, StateDataDict)); //ステートデータを入力

            m_StateList.Add(currentState);
        }

        //ステートが隣接する部分に壁を設置
        CheckBorderDirection(); 

        //ステート隣接データを再精査
        CheckAllBorder();

        string buildMasterData = await AddressableManager.Instance.LoadCsvTextAsync(AddressableManager.Instance.MasterAddress[MasterData.Building]);
        AddressableManager.Instance.ParseCsvBuildingData(buildMasterData, BuildingDataDict);  //stateDataDictにintをキーにデータを入れる

        //=====================ステート生成フェーズEnd====================

        //=====================国家生成フェーズ=================

        string foGMasterData = await AddressableManager.Instance.LoadCsvTextAsync(AddressableManager.Instance.MasterAddress[MasterData.FOGoverment]);
        AddressableManager.Instance.ParseCsvIdeologyType(foGMasterData, FOGovermentDict);  //stateDataDictにintをキーにデータを入れる

        for (int i = 0; i < m_CountryCount; i++)
        {
            CountryData country = new CountryData();
            await country.Init(i);
            CountryList.Add(country);

            //ランダムなステートに国家を割り当て
            List<int> emptyStateIDList = new List<int>();
            for (int j = 0; j < m_StateList.Count; j++)
            {
                if (m_StateList[j].OwnedCountry == null) emptyStateIDList.Add(j);
            }
            int randomIndex = UnityEngine.Random.Range(0, emptyStateIDList.Count);
            int randomEmptyStateID = emptyStateIDList[randomIndex];

            if (!m_TutorialMode)
            {
                m_StateList[randomEmptyStateID].SetOwner(country);  //そのステートに国家を割り当て
                country.SetCapital(randomEmptyStateID);             //国家の首都を割り当て
            }
            else                                        //チュートリアル時
            {
                m_StateList[i + 1].SetOwner(country);   //ど真ん中のステートだけ空くように
                country.SetCapital(i + 1);              //国家の首都を割り当て
            }

            PlayerData playerData = Instantiate(m_PlayerDataPrefab, m_PlayerDataListParent);    //プレイヤー生成

            playerData.SetCountryData(country);     //プレイヤーに国家データを持たせる
            country.SetPlayerData(playerData);      //国家にもプレイヤーを参照できるように

            CountryDictPlayerKey.Add(playerData, country);  //辞書型に登録

            await country.SetCountryData();     //csvデータから国家のデータを登録

            if (i == 0)
            {
                playerData.SetPlayer(true, i);  //インデックス1番にプレイヤーを当てはめる

                BattleSystemManager.Instance.SetPlayerCountry(country);  //初代インデックスにプレイヤーを入れる

                country.SetInventryUI();
                BattleSystemManager.Instance.InventryUI.Init(); //プレイヤー国家のデータをUIに反映
            }
            else
            {
                playerData.SetPlayer(false, i); //それ以外はAI
            }

            country.InitEnlist();   //初回の徴兵

            WorldUIManager.Instance.InstantiateCountryUI(country);  //UIの生成
        }

        //=====================国家生成フェーズEnd=================



        //=====================カジュアルモード初期化フェーズ=================

        if (GameManager.Instance.BattleSystemMode == SystemMode.Casual)
        {
            TacticsBattleManager.Instance.DebugInit();
        }

        //=====================カジュアルモード初期化フェーズEnd=================

        //ステートUIの初期化
        WorldUIManager.Instance.Init();

        BattleSystemManager.Instance.TimeCounterUI.UpdateGage(FieldTime[TimeType.Hour]);    //タイマーのゲージを更新

        GameManager.Instance.ChangeLoadingCanvas(false);    //ローディングキャンバス削除
    }

    void Update()
    {
        if (IsPlaying)
        {
            if (m_UpdateDurationDict[PlayingSpeed] > m_Duration)  //再生中
            {
                m_Duration += Time.deltaTime;
            }
            else
            {
                m_Duration = 0.0f;
                UpdateBattleField();
            }
        }
    }

    public void ChangePlayingSpeed()
    {
        var currentSpeed = (int)PlayingSpeed;   //現在のプレイスピード

        if (currentSpeed + 1 >= (int)SpeedState.Count)  //最速時に押すと
        {
            PlayingSpeed = (SpeedState)0;
        }
        else
        {
            PlayingSpeed = (SpeedState)(currentSpeed + 1);  //それ以外は順に更新
        }

        BattleSystemManager.Instance.TimeCounterUI.ChangeSpeedText(PlayingSpeed);
    }

    public Province GetProvince(int x, int y)
    {
        if (!ProvinceDict.ContainsKey(new Vector2Int(x, y)))
        {
            return null;
        }
        return ProvinceDict[new Vector2Int(x, y)];
    }

    public void SetProvince(Vector2Int position, Province province)
    {
        ProvinceDict[position] = province;
    }

    public void SetBorderProvince(Vector2Int position, Province province)
    {
        BorderProvinceDict[position] = province;
    }

    public void SetOutSideProvince(Vector2Int position, Province province)
    {
        OutSideProvinceDict[position] = province;
    }

    public List<State> GetStateList()
    {
        return m_StateList;
    }

    /// <summary>
    /// 現在登録中の外縁プロヴィンスに外縁じゃなくなっているのが要れば排除する
    /// </summary>
    /// <returns></returns>
    public void CheckOutSideProvince()
    {
        List<Vector2Int> removeList = new List<Vector2Int>();

        foreach (var prov in OutSideProvinceDict)       //排除リストにブチ込む
        {
            if (prov.Value.CheckNeighborAllDirection())
            {
                prov.Value.SetOutSideProvince(false);   //外縁プロヴィンス剥奪
                removeList.Add(prov.Key);               //排除リストへ
            }
        }

        foreach (var prov in removeList)                //排除開始！
        {
            OutSideProvinceDict.Remove(prov);
        }
    }

    public void CheckBorderDirection()
    {
        foreach (var prov in BorderProvinceDict)
        {
            for (int i = 0; i < (int)Direction.Count; i++)
            {
                Direction direction = (Direction)i;
                if (prov.Value.CheckNeighborProvinceIsDifferentState(direction))
                    prov.Value.SetBorderObject(direction);
            }
        }
    }

    /// <summary>
    /// そのプロヴィンスが本当に他のステートに接しているか
    /// </summary>
    public void CheckAllBorder()
    {
        BorderProvinceDict.Clear(); //一旦これまでの国境プロヴィンスをクリア

        foreach (var prov in ProvinceDict)
        {
            for (int i = 0; i < (int)Direction.Count; i++)  //方角ことにチェック
            {
                Direction direction = (Direction)i;
                if (prov.Value.GetNeighborProvinceState(direction) != null) //隣のステートがnullじゃない＆自分のステートじゃない
                {
                    prov.Value.SetNeighberState(direction, prov.Value.GetNeighborProvinceState(direction)); //そのプロヴィンスの隣接ステートをセット
                    BorderProvinceDict[prov.Key] = prov.Value; //国境プロヴィンスとして登録
                }
            }

            prov.Value.OwnedState.AddBorderProv(prov.Value);    //それぞれの方角の隣接ステートをセットする
        }
    }

    public void AddUsedFlag(string flagId)
    {
        UsedFlagID.Add(flagId);
    }

    /// <summary>
    /// 戦場を更新する(ゲーム内で言うと一時間ごとに更新)
    /// </summary>
    private async Task UpdateBattleField()
    {
        TimeCount++;                        //時間カウント(おそらくイベントのカウントとかで使う用)

        FieldTime[TimeType.Hour]++;         //1時間更新

        foreach (var country in CountryList.ToArray())
        {
            country.UpdateCountryDataOnHour();    //国家ごとの情報更新(時毎)
            country.LateUpdateCountryDataOnHour();    //国家ごとの情報更新(時毎)
        }

        foreach (var state in StateList.ToArray())
        {
            state.UpdateStateOnDate();
        }

        WorldUIManager.Instance.UpdateStateUI();    //ステートUI更新
        WorldUIManager.Instance.UpdateBattleUIOnHour();    //戦闘UI(日毎)更新

        if (BattleSystemManager.Instance.MenuDict[MenuType.BattleInfo] is BattleInfomationWindow menu)
        {
            menu.UpdateUI();
        }

        if (FieldTime[TimeType.Hour] >= 24) //24時以降になると
        {
            FieldTime[TimeType.Hour] = 0;   //0時に
            FieldTime[TimeType.Day]++;      //1日更新

            foreach (var country in CountryList)
            {
                country.UpdateCountryDataOnDate();//国家ごとの情報更新(日毎)
            }

            AudioManager.Instance.PlaySE(SEType.Chime, SEType.Chime);
        }

        if (FieldTime[TimeType.Day] >= 31)  //31日以降になると
        {
            FieldTime[TimeType.Day] = 1;    //1日に
            FieldTime[TimeType.Month]++;    //1月更新
        }

        if (FieldTime[TimeType.Month] >= 13)//13月以降になると
        {
            FieldTime[TimeType.Month] = 1;  //1月に
            FieldTime[TimeType.Year]++;     //1年更新
        }

        //行進した時間をテキストにセット
        BattleSystemManager.Instance.TimeCounterUI.TimerText.SetText(FieldTime[TimeType.Hour].ToString() + ". " + FieldTime[TimeType.Day].ToString() + ". " + FieldTime[TimeType.Month].ToString() + ". " + FieldTime[TimeType.Year].ToString());
        BattleSystemManager.Instance.TimeCounterUI.UpdateGage(FieldTime[TimeType.Hour]);    //タイマーのゲージを更新
    }

    public CountryData GetCountryFromPlayer(PlayerData player)
    {
        if (CountryDictPlayerKey.TryGetValue(player, out var country))
        {
            return country;
        }
        return null;    //見つからなかった場合
    }

    public PlayerData GetPlayerFromCountry(CountryData country)
    {
        //Valueが一致する最初の要素（KeyValuePair）を探し、そのKeyを返す
        return CountryDictPlayerKey.FirstOrDefault(pair => pair.Value == country).Key;  //見つからない場合は型に応じたデフォルト値（null）が返る
    }

    public void PlayTimeCount()
    {
        IsPlaying = true;
        AudioManager.Instance.PlayBGM(BGMType.Timer, BGMType.Timer);
    }

    public void StopTimeCount()
    {
        IsPlaying = false;
        AudioManager.Instance.StopBGM(BGMType.Timer);
    }

    public void ChangeTimePlaying()
    {
        switch (IsPlaying)
        {
            case false:
                PlayTimeCount();
                BattleSystemManager.Instance.TimeCounterUI.ChangeTimeImage(true);
                break;
            case true:
                StopTimeCount();
                BattleSystemManager.Instance.TimeCounterUI.ChangeTimeImage(false);
                break;
        }
    }

    /// <summary>
    /// この国家にとって駐屯可能なステートと侵攻先の国境のデータをCountryDataに取得させる
    /// </summary>
    public void GetBorderAndStateData(CountryData country)
    {
        SearchNeighborStateForDict(country.RelateStateDict, country);     //隣接ステートの情報を取得

        GetSettableBorderAndStateList(country, country.RelateStateDict);  //隣接ステート
    }

    public void HighLightProvince()
    {
        foreach (var state in m_StateList)
        {
            if (state.OwnedCountry == null)
                continue;

            if (GetPlayerFromCountry(state.OwnedCountry).IsPlayer)  //国境プロヴィンスの中でもプレイヤーのステートをマーク
            {
                ChangeProvinceColorFromStateDict(state.OwnedCountry.RelateStateDict);    //プロヴィンスの色を非カーソル時の色に戻す
            }
        }
    }

    /// <summary>
    /// 命令メニュー内のボタンにカーソルを合わせた時に光るようになる処理
    /// </summary>
    public void HighLightProvinceOnUI()
    {
        //トリガー消去
        BattleSystemManager.Instance.ChangeIsPointingUI(false);

        foreach (var state in m_StateList)
        {
            if (state.OwnedCountry == null)
                continue;

            if (GetPlayerFromCountry(state.OwnedCountry).IsPlayer)  //国境プロヴィンスの中でもプレイヤーのステートをマーク
            {
                ChangeProvinceColorFromStateDict(state.OwnedCountry.RelateStateDict);    //プロヴィンスの色を非カーソル時の色に戻す
            }
        }
    }

    /// <summary>
    /// 隣接プロヴィンスを取得
    /// </summary>
    /// <param name="neighberList"></param>
    /// <returns></returns>
    public List<State> PickUpNeighberStates(List<NeighberProvince> neighberList)
    {
        List<State> list = new List<State>();

        foreach (var prov in neighberList)
        {
            list.Add(prov.state);
        }

        return list;
    }

    /// <summary>
    /// 国境赴任任務を設定
    /// </summary>
    /// <param name="state">移動先ステート</param>
    /// <param name="force">移動する軍団</param>
    public void SetForceOnBorder(State state, Force force)
    {
        CountryData country = force.OwnerCountry; //国のデータ
        State beforeState = force.CurrentGuarrisonState;  //この軍団が前にいた駐屯ステート
        State beforeBorder = force.CurrentTargetState;    //この軍団が前にいた国境

        force.SetTargetState(state);                //攻撃目標を設定
        force.SetGuarrisonState(null);              //駐屯ステートを初期化

        if (country == BattleSystemManager.Instance.PlayerCountry)  //このメソッドを呼んだのがプレイヤーの場合
        {
            force.LinkedUI.RefreshPositionName();       //UIの現在地を更新
        }

        country.RefreshBattleModelDict();       //モデル用の辞書型を更新

        if (beforeState != null)
        {
            if (country.CheckForceOnThisState(beforeState).Count == 0)          //移動前の駐屯ステートに兵が居なければ
            {
                if (country.GuardingForceGroupDict.ContainsKey(beforeState))    //ヌルチェック
                {
                    country.GuardingForceGroupDict.Remove(beforeState);         //大軍団データ削除
                }
                ModelManager.Instance.ChangeGuarrisonModel(false, StateList[beforeState.StateID], force.BelongGroup);   //マス上のモデルを削除
            }
            else
            {
                country.GuardingForceGroupDict[beforeState].ThisPlaceForceList.Remove(force);   //もとの位置の部隊を消す
            }
        }

        if (beforeBorder != null)
        {
            if (country.CheckForceOnThisStatesBorder(beforeBorder).Count == 0)         //移動前の国境に兵が居なければ
            {
                if (country.AttackingForceGroupDict.ContainsKey(beforeBorder))    //ヌルチェック
                {
                    country.AttackingForceGroupDict.Remove(beforeBorder);         //大軍団データ削除
                }
                ModelManager.Instance.ChangeBattleModel(false, StateList[beforeBorder.StateID], country, force.BelongGroup); //国境のモデルを削除
            }
            else
            {
                country.AttackingForceGroupDict[beforeBorder].ThisPlaceForceList.Remove(force); //もとの位置の部隊を消す
            }
        }

        //--------------------大軍団に関する処理--------------------
        if (country.BattleModelDict.ContainsKey(state))
        {
            if (country.BattleModelDict[state] == null) //モデルが配置されていない(まだこのステートに対する前線に軍団がいない)
            {
                var group = new ForceGroup();

                group.BorderGroupInit(state, force, country);

                country.AttackingForceGroupDict.Add(state, group);            //駐屯中のステートにおける大軍団データを生成

                force.SetBelongGroup(country.AttackingForceGroupDict[state]);           //軍団側に大軍団ポインタを与える
                ModelManager.Instance.ChangeBattleModel(true, state, country, force.BelongGroup);   //国境沿いに侵攻アニメーションのモデルを配置

                var attackingState = new List<State>(); //現在攻撃を何処から行っているか

                foreach (var relatestate in country.RelateStateDict)
                {
                    if (relatestate.Key == state)   //攻撃するステートと合致した場合
                    {
                        foreach (var borderprov in relatestate.Value)   //そのステートの国境線のプロヴィンスのリストを取得
                        {
                            if (!attackingState.Contains(borderprov.province.OwnedState))    //既出のステートじゃなければ
                            {
                                attackingState.Add(borderprov.province.OwnedState);             //追加
                            }
                        }
                    }
                }

                group.SetCurrentForcesAttacingStateList(attackingState);    //現在攻撃を何処から行っているかのリストに追加する

                if (state.OwnedCountry == BattleSystemManager.Instance.PlayerCountry && force.IsEnemyAttackingThisForcePlace(state.OwnedCountry) == null)   //進行先がプレイヤー勢力で国境に軍隊がいなければ
                {
                    NotificationManager.Instance.InstanciateTakeAttackNotice(country, state);   //通知ポップアップ生成
                }
            }
            else
            {
                country.AttackingForceGroupDict[state].ThisPlaceForceList.Add(force);   //この軍団を大軍団に加える
                country.AttackingForceGroupDict[state].AlignmentForces();
                country.AttackingForceGroupDict[state].SetAttackState(state);           //攻撃ステートを登録
                force.SetBelongGroup(country.AttackingForceGroupDict[state]);           //軍団側に大軍団ポインタを与える
            }
        }
        //--------------------大軍団に関する処理END--------------------

        if (BattleSystemManager.Instance.PlayerCountry == force.OwnerCountry)   //プレイヤー国家なら
        {
            BattleSystemManager.Instance.MenuDict[MenuType.Forces].GetComponent<ForcesMenu>().ChangeEditMenu(false);        //メニューを閉じる
            BattleSystemManager.Instance.MenuDict[MenuType.Forces].GetComponent<ForcesMenu>().AllForceUiSelectingDefuse();  //メニューを閉じる
        }

        WorldUIManager.Instance.UpdateForceUI();    //軍団情報更新
    }

    /// <summary>
    /// 駐屯任務を設定
    /// </summary>
    /// <param name="state">移動先ステート</param>
    /// /// <param name="force">移動する軍団</param>
    public void SetForceOnState(State state, Force force)
    {
        CountryData country = force.OwnerCountry; //国のデータ
        State beforeState = force.CurrentGuarrisonState;  //この軍団が前にいた駐屯ステート
        State beforeBorder = force.CurrentTargetState;    //この軍団が前にいた国境

        force.SetTargetState(null);                     //攻撃目標を設定
        force.SetGuarrisonState(state);                 //駐屯ステートを初期化

        //===========モデルに関する処理==========
        
        if (country == BattleSystemManager.Instance.PlayerCountry)  //このメソッドを呼んだのがプレイヤーの場合
        {
            if (force.LinkedUI != null)
            {
                force.LinkedUI.RefreshPositionName();       //UIの現在地を更新
            }
        }

        country.RefreshBattleModelDict();       //モデル用の辞書型を更新

        if (beforeState != null)
        {
            if (country.CheckForceOnThisState(beforeState).Count == 0)         //移動前の駐屯ステートに兵が居なければ
            {
                if (country.GuardingForceGroupDict.ContainsKey(beforeState))    //ヌルチェック
                {
                    country.GuardingForceGroupDict.Remove(beforeState);         //大軍団データ削除
                }
                ModelManager.Instance.ChangeGuarrisonModel(false, StateList[beforeState.StateID], force.BelongGroup);//マス上のモデルを削除
            }
            else
            {
                country.GuardingForceGroupDict[beforeState].ThisPlaceForceList.Remove(force);   //もとの位置の部隊を消す
            }
        }

        if (beforeBorder != null)
        {
            if (country.CheckForceOnThisStatesBorder(beforeBorder).Count == 0)  //移動前の国境に兵が居なければ
            {
                if (country.AttackingForceGroupDict.ContainsKey(beforeBorder))    //ヌルチェック
                {
                    country.AttackingForceGroupDict.Remove(beforeBorder);         //大軍団データ削除
                }
                ModelManager.Instance.ChangeBattleModel(false, StateList[beforeBorder.StateID], country, force.BelongGroup); //国境のモデルを削除
            }
            else
            {
                country.AttackingForceGroupDict[beforeBorder].ThisPlaceForceList.Remove(force); //もとの位置の部隊を消す
            }
        }

        //--------------------大軍団に関する処理--------------------
        if (state.GuarrisonModel == null)       //駐屯モデルが居なければ
        {
            var group = new ForceGroup();
            group.GuarrisonGroupInit(state, force, country);

            country.GuardingForceGroupDict.Add(state, group);            //駐屯中のステートにおける大軍団データを生成

            force.SetBelongGroup(country.GuardingForceGroupDict[state]);            //軍団側に大軍団ポインタを与える
            ModelManager.Instance.ChangeGuarrisonModel(true, state, force.BelongGroup);    //マス上に駐屯モデルアニメーションを配置
        }
        else
        {
            country.GuardingForceGroupDict[state].ThisPlaceForceList.Add(force);    //この軍団を大軍団に加える
            country.GuardingForceGroupDict[state].AlignmentForces();
            country.GuardingForceGroupDict[state].SetGuarrisonState(state);         //駐屯ステートを登録
            force.SetBelongGroup(country.GuardingForceGroupDict[state]);            //軍団側に大軍団ポインタを与える
        }
        //--------------------大軍団に関する処理END--------------------

        //===========モデルに関する処理==========

        if (BattleSystemManager.Instance.PlayerCountry == force.OwnerCountry)
        {
            BattleSystemManager.Instance.MenuDict[MenuType.Forces].GetComponent<ForcesMenu>().ChangeEditMenu(false);        //メニューを閉じる
            BattleSystemManager.Instance.MenuDict[MenuType.Forces].GetComponent<ForcesMenu>().AllForceUiSelectingDefuse();  //メニューを閉じる
        }

        WorldUIManager.Instance.UpdateForceUI();    //軍団情報更新
    }

    /// <summary>
    /// 国家が持っている州のリストを返す
    /// </summary>
    /// <param name="country"></param>
    /// <returns></returns>
    public List<State> GetOwnedStateList(CountryData country)
    {
        if (country == null)
        {
            return null;
        }

        List<State> states = new List<State>(); //この国家の持つ州を一旦入れるバッファ

        foreach (var state in m_StateList)      //州ごとに検索
        {
            if (state.OwnedCountry == country)
            {
                states.Add(state);  //「所有しているステート」に入れる
            }
        }

        if (states.Count == 0)  //所有している州が無ければ
        {
            Debug.LogWarning("所有している州を発見できず");
            return null;
        }
        else                    //所有している州があれば
        {
            return states;      //リストを返す
        }
    }

    /// <summary>
    /// ワールドの全てのステートから第二引数の勢力に領有されているステートを割り出す
    /// その後、そのステートにおける国境プロヴィンスリストを手に入れて、
    /// ステートが持つプロヴィンスごとに国境プロヴィンスか駐屯プロヴィンスかを仕分けする。
    /// </summary>
    /// <param name="dict">keyのステートに対して国境から攻め入るためのプロヴィンスとそのステートを守る為のプロヴィンスのデータがそれぞれ入る</param>
    /// <param name="country"></param>
    public void SearchNeighborStateForDict(Dictionary<State, List<ClickableProvinceData>> dict, CountryData country)
    {
        dict.Clear();   //一旦クリア

        var disableList = country.AttackDisableStateList;
        disableList.Clear();

        foreach (var state in m_StateList)  //ステートリストからcountryが持つステートを割り出す
        {
            if (state.OwnedCountry == null)
                continue;

            if (state.OwnedCountry == country)  //現在のステートが指定した勢力に属している
            {
                foreach (var prov in state.ProvinceList)
                {
                    prov.ResetCurrentColorInEditMode(); //ステートの色変更情報が前に編集メニューを展開したときのままになっている為リセット

                    if (BorderProvinceDict.ContainsValue(prov))  //国境プロヴィンスは国境として登録
                    {
                        foreach (var nState in prov.NeighberStateList)  //そのプロヴィンスが隣接しているステートの数分、回す(複数のステートと隣接している場合にしっかりとUIとデータに反映するため)
                        {
                            if (nState.state.OwnedCountry != null)  //そのステートはどこかの勢力に領有されている
                            {
                                if (!state.OwnedCountry.EnemyCountryList.Contains(nState.state.OwnedCountry))   //かつ、その隣接しているステートの勢力と現在のステートの勢力が戦争状態に無い
                                {
                                    disableList.Add(nState.state);

                                    //-----------国境プロヴィンスだけど隣の勢力と戦争状態じゃないばあい、そのプロヴィンス自体は駐屯プロヴィンスとして扱う-----------

                                    if (SearchBorderProvinceData(dict, prov.ProvincePosition))  //既に戦線プロヴィンスとして存在していれば
                                    {
                                        Debug.Log(prov.ProvincePosition.x.ToString() + ", " + prov.ProvincePosition.y.ToString() + "は存在しているのでスキップします");
                                        continue;
                                    }

                                    if (dict.ContainsKey(prov.OwnedState))  //既にそのステートデータで辞書が作られているか
                                    {
                                        dict[prov.OwnedState].Add(new ClickableProvinceData() { type = ForcePositionType.Guarrison, selectableState = new List<State>() { prov.OwnedState }, province = prov });
                                    }
                                    else
                                    {
                                        dict.Add(prov.OwnedState, new List<ClickableProvinceData>() { new ClickableProvinceData() { type = ForcePositionType.Guarrison, selectableState = new List<State>() { prov.OwnedState }, province = prov } });
                                    }

                                    continue;                       //戦争状態じゃない勢力には攻め込めないため、無視
                                }
                            }

                            if (dict.ContainsKey(nState.state))    //既にそのステートデータで辞書が作られているか
                            {
                                dict[nState.state].Add(new ClickableProvinceData() { type = ForcePositionType.Border, selectableState = PickUpNeighberStates(prov.NeighberStateList), province = prov });
                            }
                            else
                            {
                                dict.Add(nState.state, new List<ClickableProvinceData>() { new ClickableProvinceData() { type = ForcePositionType.Border, selectableState = PickUpNeighberStates(prov.NeighberStateList), province = prov } });
                            }

                            DeleteGuarrisonProvinceData(dict, prov.ProvincePosition);   //既に駐屯プロヴィンスとして登録されていたらそっちを削除
                        }
                    }
                    else                                    //国境プロヴィンスじゃない場合は駐屯地として登録
                    {
                        if (dict.ContainsKey(prov.OwnedState))      //既にそのステートデータで辞書が作られているか
                        {
                            dict[prov.OwnedState].Add(new ClickableProvinceData() { type = ForcePositionType.Guarrison, selectableState = new List<State>() { prov.OwnedState }, province = prov });
                        }
                        else
                        {
                            dict.Add(prov.OwnedState, new List<ClickableProvinceData>() { new ClickableProvinceData() { type = ForcePositionType.Guarrison, selectableState = PickUpNeighberStates(prov.NeighberStateList), province = prov } });
                        }
                    }
                }
            }
        }   //指定した勢力のステート内のプロヴィンスを仕分け完了

    }

    /// <summary>
    /// 部隊配置時に必要なデータを取得させる
    /// </summary>
    /// <param name="borders"></param>
    /// <param name="guarrison"></param>
    public void GetSettableBorderAndStateList(CountryData country, Dictionary<State, List<ClickableProvinceData>> relateStateDict)
    {
        var borders = country.BorderStateList;
        var guarrison = country.GuarrisonStateList;

        borders.Clear();
        guarrison.Clear();

        foreach (var state in relateStateDict.Keys)    //関連しているステートの中から
        {
            if (state.OwnedCountry == country)  //自国のステートは駐屯地として
            {
                guarrison.Add(state);
            }
            else                                //それ以外は国境として登録する
            {
                borders.Add(state);
            }
        }
    }

    /// <summary>
    /// 隣接ステートから隣接している勢力を割り出してリスト化する
    /// </summary>
    /// <param name="states"></param>
    /// <returns></returns>
    public List<CountryData> GetNeighborCountryList(List<State> states, CountryData owner)
    {
        var countryList = new List<CountryData>();

        foreach (var state in states.ToArray())
        {
            if (!countryList.Contains(state.OwnedCountry) && owner != state.OwnedCountry)   //隣の勢力リストに含まれて無くて、自分自身じゃなければ
            {
                countryList.Add(state.OwnedCountry);
            }
        }

        if (countryList.Count == 0) //無ければ
        {
            Debug.Log("隣国はありません");
            return countryList;
        }
        else
        {
            Debug.Log("隣国は" + countryList.Count + "個あります");
            return countryList;
        }
    }

    /// <summary>
    /// この勢力を削除する
    /// </summary>
    public void DeleteCountry(CountryData country)
    {
        foreach (var count in CountryList)
        {
            count.AlliesCountryList.Remove(country);            //同盟リストから削除
            count.EnemyCountryList.Remove(country);             //敵対リストから削除
        }
        CountryList.Remove(country);                            //マネージャから国家を削除
        CountryDictPlayerKey.Remove(country.OwnedPlayerData);   //プレイヤーから検索できる辞書型も削除

        if (CheckPlayerIsDead())    //もしプレイヤー国家が無ければ
        {
            BattleSystemManager.Instance.GameOver(false);   //プレイヤー敗北時演出
        }
        else if (CheckPlayerIsOnlyAlive())
        {
            BattleSystemManager.Instance.GameOver(true);    //プレイヤー勝利時演出
        }
    }

    /// <summary>
    /// プレイヤー勢力がまだ残っているかを確認する trueで残っていない
    /// </summary>
    public bool CheckPlayerIsDead()
    {
        foreach (var country in CountryDictPlayerKey.Keys)
        {
            if (country.IsPlayer)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// フィールドにいるのがプレイヤーのみかを確認　trueでプレイヤーのみ
    /// </summary>
    public bool CheckPlayerIsOnlyAlive()
    {
        foreach (var country in CountryDictPlayerKey.Keys)
        {
            if (!country.IsPlayer)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// プレイヤーが編集モード時にステート内のプロヴィンスの色を変更する
    /// </summary>
    /// <returns></returns>
    public void ChangeProvinceColorFromStateDict(Dictionary<State, List<ClickableProvinceData>> provDict)
    {
        foreach(var provList in provDict.Values)
        {
            foreach (var prov in provList) 
            {
                switch (prov.type)
                {
                    case ForcePositionType.Border:      //「国境」で登録されているプロヴィンスは
                        prov.province.SetProvinceColorInEditMode(StateColorType.Border);  //赤色に
                        break;
                    case ForcePositionType.Guarrison:
                        if (prov.province.CurrentColorInEditMode == StateColorType.Border)  //既に国境プロヴィンスの色になっていたら
                        {
                            break;                                                          //そっちを優先
                        }
                        prov.province.SetProvinceColorInEditMode(StateColorType.Guarrison); //青色に
                        break;
                }
            }
            
        }
    }

    /// <summary>
    /// 既に駐屯プロヴィンスとして登録されたプロヴィンスを削除する
    /// </summary>
    /// <param name="provDict"></param>
    public void DeleteGuarrisonProvinceData(Dictionary<State, List<ClickableProvinceData>> provDict, Vector2Int pos)
    {
        foreach (var provList in provDict.Values)
        {
            for (int i = 0; i < provList.Count; i++)
            {
                if (provList[i].province.ProvincePosition == pos && provList[i].type == ForcePositionType.Guarrison)  //探している座標が一致していて、それが駐屯プロヴィンスである
                {
                    provList.Remove(provList[i]);  //そのデータを削除
                }
            }
        }
    }

    /// <summary>
    /// pos座標の軍団が既に駐屯プロヴィンスとして登録されているか
    /// </summary>
    /// <param name="provDict"></param>
    /// <param name="pos"></param>
    /// <returns></returns>
    public bool SearchBorderProvinceData(Dictionary<State, List<ClickableProvinceData>> provDict, Vector2Int pos)
    {
        foreach (var provList in provDict.Values)
        {
            for (int i = 0; i < provList.Count; i++)
            {
                if (provList[i].province.ProvincePosition == pos && provList[i].type == ForcePositionType.Border)  //探している座標が一致していて、それが駐屯プロヴィンスである
                {
                    return true;
                }
            }
        }

        return false;
    }
}
