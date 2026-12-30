using System.Collections.Generic;
using UnityEngine;

public struct BattlePair
{
    public ForceGroup PlayerForce;
    public ForceGroup EnemyForce;
}

public class WorldUIManager : SingletonManager<WorldUIManager>
{
    [Header("ステート名UIのプレファブ")]
    [SerializeField] private WorldSpaceUI_State m_StateUIPrefab;
    [Header("軍団UIのプレファブ")]
    [SerializeField] private WorldSpaceUI_Force m_ForceUIPrefab;
    [Header("戦闘UIのプレファブ")]
    [SerializeField] private WorldSpaceUI_Battle m_BattleUIPrefab;
    [Header("勢力名UIのプレファブ")]
    [SerializeField] private WorldSpaceUI_Country m_CountryUIPrefab;
    [Header("戦術バトル軍団UIのプレファブ")]
    [SerializeField] private WorldSpaceUI_TacForce m_TacForceUIPrefab;
    [Header("戦術バトルオブジェクトUIのプレファブ")]
    [SerializeField] private WorldSpaceUI_TacObject m_TacObjUIPrefab;
    [Header("ステート名UIの親")]
    [SerializeField] private Transform m_StateUIParent;
    [Header("軍団UIの親")]
    [SerializeField] private Transform m_ForceUIParent;
    [Header("戦闘UIの親")]
    [SerializeField] private Transform m_BattleUIParent;
    [Header("勢力名UIの親")]
    [SerializeField] private Transform m_CountryUIParent;
    [Header("戦術バトル軍団UIの親")]
    [SerializeField] private Transform m_TacForceUIParent;
    [Header("戦術バトルオブジェクトUIの親")]
    [SerializeField] private Transform m_TacObjUIParent;

    /// <summary>
    /// ステートのリスト
    /// </summary>
    private List<State> m_StateList= new List<State>();

    /// <summary>
    /// ステートUIのリスト
    /// </summary>
    private List<WorldSpaceUI_State> m_StateUIList= new List<WorldSpaceUI_State>();

    /// <summary>
    /// 軍団UIの辞書型
    /// </summary>
    public Dictionary<ForceGroup, WorldSpaceUI_Force> ForceUIDict { get; private set; } = new Dictionary<ForceGroup, WorldSpaceUI_Force>();

    /// <summary>
    /// 戦闘UIの辞書型
    /// </summary>
    public Dictionary<BattlePair, WorldSpaceUI_Battle> BattleUIDict { get; private set; } = new Dictionary<BattlePair, WorldSpaceUI_Battle>();

    /// <summary>
    /// 勢力名UIの辞書型
    /// </summary>
    public Dictionary<CountryData, WorldSpaceUI_Country> CountryUIDict { get; private set; } = new Dictionary<CountryData, WorldSpaceUI_Country>();

    /// <summary>
    /// 戦術バトル中の軍団UIの辞書型
    /// </summary>
    public Dictionary<TacticsForce, WorldSpaceUI_TacForce> TacForceUIDict { get; private set; } = new Dictionary<TacticsForce, WorldSpaceUI_TacForce>();

    /// <summary>
    /// 戦術バトル中のオブジェクトUIの辞書型
    /// </summary>
    public Dictionary<TacticsFieldObject, WorldSpaceUI_TacObject> TacObjectUIDict { get; private set; } = new Dictionary<TacticsFieldObject, WorldSpaceUI_TacObject>();

    public Camera MainCamera {  get; private set; }

    public Canvas UICanvas { get; private set; }

    public Transform StateUIParent => m_StateUIParent;
    public Transform ForceUIParent => m_ForceUIParent;
    public Transform CountryUIParent => m_CountryUIParent;
    public Transform TacForceUIParent => m_TacForceUIParent;

    private void Start()
    {
        MainCamera = Camera.main;
        UICanvas = GetComponent<Canvas>();    //キャンバス取得
    }

    /// <summary>
    /// 最初に呼び出される
    /// </summary>
    public void Init()
    {
        m_StateList = FieldManager.Instance.StateList; //ステートリストを取得

        foreach (var state in m_StateList)
        {
            Vector3 screenPos = MainCamera.WorldToScreenPoint(state.MidModelPos);   //カメラから見たステートの位置をキャンバス上の座標に変換

            WorldSpaceUI_State ui = Instantiate(m_StateUIPrefab, screenPos, Quaternion.identity ,m_StateUIParent);  //UI生成

            ui.SetData(state);

            m_StateUIList.Add(ui);  //リストに追加
        }

        UpdateStateUI();

        RefreshUIPosition();
    }

    private void Update()
    {
        RefreshUIPosition();
        UpdateForceUI();
        UpdateStateUI();
        UpdateTacForceUI();
        UpdateTacObjectUI();

        //Debug.Log(BattleUIDict.Count);
    }

    /// <summary>
    /// ワールドUIの位置を更新
    /// </summary>
    public void RefreshUIPosition()
    {

        switch (BattleSystemManager.Instance.ActiveCamera)
        {
            case ActiveCameraState.Main:
                switch (BattleSystemManager.Instance.CurrentMainCameraState)    //カメラの状態によって描画距離を切り替える
                {
                    case MainCamaraState.TopDown:
                        UICanvas.planeDistance = 20;
                        break;
                    case MainCamaraState.Tactical:
                        UICanvas.planeDistance = 10;
                        break;
                    case MainCamaraState.Dramatic:
                        UICanvas.planeDistance = 5;
                        break;
                }
                break;
            case ActiveCameraState.Tactics:
                UICanvas.planeDistance = 10;
                break;
            default:
                break;
        }
        

        //==================ステートUI更新====================

        for (int i = 0; i < m_StateList.Count; i++)
        {
            Vector3 screenPos = MainCamera.WorldToScreenPoint(m_StateList[i].MidModelPos);   //カメラから見たステートの位置をキャンバス上の座標に変換

            RectTransform stateUiPos = m_StateUIList[i].GetComponent<RectTransform>();

            Vector2 localPoint; //キャンバス上のローカル座標

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_StateUIParent as RectTransform, screenPos, MainCamera, out localPoint)) //ワールドUI用キャンバスのアンカーやスケールにフィットさせる
            {
                stateUiPos.localPosition = localPoint;
                stateUiPos.localRotation = Quaternion.identity;
            }
        }

        //==================ステートUI更新End====================


        //==================軍団UI更新====================

        if (ForceUIDict.Count > 0)
        {
            List<WorldSpaceUI_Force> garbageList = new List<WorldSpaceUI_Force>();  //ほんとは破棄されるべきUI

            foreach (var ui in ForceUIDict)
            {
                if (ui.Value.ForceObject == null) //もし連携しているオブジェクトが空ならば
                {
                    garbageList.Add(ui.Value);  //ゴミ箱に入れて
                    continue;                   //スルー
                }

                Vector3 screenPos = MainCamera.WorldToScreenPoint(ui.Value.ForceObject.transform.position);   //カメラから見た軍団モデルの位置をキャンバス上の座標に変換　

                RectTransform forceUiPos = ui.Value.GetComponent<RectTransform>();

                Vector2 localPoint; //キャンバス上のローカル座標

                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_ForceUIParent as RectTransform, screenPos, MainCamera, out localPoint)) //ワールドUI用キャンバスのアンカーやスケールにフィットさせる
                {
                    if (ui.Key.AttackingState != null)  //攻撃中の軍団を表すUIならば
                    {
                        forceUiPos.localPosition = localPoint;  //モデルの座標をそのまま
                    }
                    else                                //駐屯中の軍団を表すUIならば
                    {
                        localPoint.y -= 50;                     //ちょっとしたにズラす
                        forceUiPos.localPosition = localPoint;  //モデルの座標をそのまま
                    }
                    forceUiPos.localRotation = Quaternion.identity;
                }
            }

            for (int i = 0; i < garbageList.Count; i++)
            {
                Destroy(garbageList[i].gameObject); //ゴミ箱の中を処理  
                Destroy(garbageList[i]);            //ゴミ箱の中を処理
            }
        }

        //==================軍団UI更新End====================


        //==================戦闘UI更新==================

        foreach (var ui in BattleUIDict)
        {
            RectTransform battleUiPos = ui.Value.GetComponent<RectTransform>();

            var midPos = new Vector3((ui.Value.PlayerRect.localPosition.x + ui.Value.EnemyRect.localPosition.x) / 2, (ui.Value.PlayerRect.localPosition.y + ui.Value.EnemyRect.localPosition.y) / 2, (ui.Value.PlayerRect.localPosition.z + ui.Value.EnemyRect.localPosition.z) / 2);

            battleUiPos.localPosition = midPos;
            battleUiPos.localRotation = Quaternion.identity;
        }

        //==================戦闘UI更新END==================


        //==================戦術軍団UI更新====================

        if (TacForceUIDict.Count > 0)
        {
            List<WorldSpaceUI_TacForce> garbageList = new List<WorldSpaceUI_TacForce>();  //ほんとは破棄されるべきUI

            foreach (var ui in TacForceUIDict)
            {
                if (ui.Value.TacForceData == null) //もし連携しているオブジェクトが空ならば
                {
                    garbageList.Add(ui.Value);  //ゴミ箱に入れて
                    continue;                   //スルー
                }

                Vector3 screenPos = MainCamera.WorldToScreenPoint(ui.Value.TacForceData.transform.position);   //カメラから見た軍団モデルの位置をキャンバス上の座標に変換　

                RectTransform forceUiPos = ui.Value.GetComponent<RectTransform>();

                Vector2 localPoint; //キャンバス上のローカル座標

                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_ForceUIParent as RectTransform, screenPos, MainCamera, out localPoint)) //ワールドUI用キャンバスのアンカーやスケールにフィットさせる
                {
                    forceUiPos.localPosition = localPoint;  //モデルの座標をそのまま
                    forceUiPos.localRotation = Quaternion.identity;
                }
            }

            for (int i = 0; i < garbageList.Count; i++)
            {
                Destroy(garbageList[i].gameObject); //ゴミ箱の中を処理  
                Destroy(garbageList[i]);            //ゴミ箱の中を処理
            }
        }

        //==================戦術軍団UI更新End====================



        //==================戦術オブジェクトUI更新====================

        if (TacObjectUIDict.Count > 0)
        {
            List<MonoBehaviour> garbageList = new List<MonoBehaviour>();  //ほんとは破棄されるべきUI

            foreach (var ui in TacObjectUIDict)
            {
                if (ui.Value.ObjectData == null) //もし連携しているオブジェクトが空ならば
                {
                    garbageList.Add(ui.Value);  //ゴミ箱に入れて
                    continue;                   //スルー
                }

                Vector3 screenPos = MainCamera.WorldToScreenPoint(ui.Key.transform.position);   //カメラから見た軍団モデルの位置をキャンバス上の座標に変換　

                RectTransform forceUiPos = ui.Value.GetComponent<RectTransform>();

                Vector2 localPoint; //キャンバス上のローカル座標

                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_ForceUIParent as RectTransform, screenPos, MainCamera, out localPoint)) //ワールドUI用キャンバスのアンカーやスケールにフィットさせる
                {
                    forceUiPos.localPosition = localPoint;  //モデルの座標をそのまま
                    forceUiPos.localRotation = Quaternion.identity;
                }
            }

            for (int i = 0; i < garbageList.Count; i++)
            {
                if (garbageList[i] is WorldSpaceUI_TacObject objui)
                {
                    TacObjectUIDict.Remove(objui.ObjectData);
                }

                Destroy(garbageList[i].gameObject); //ゴミ箱の中を処理  
                Destroy(garbageList[i]);            //ゴミ箱の中を処理
            }
        }

        //==================戦術オブジェクトUI更新End====================
    }

    /// <summary>
    /// 軍団が出来た時にこのメソッドを呼び、UIを作る
    /// </summary>
    /// <param name="force">その軍団のデータ</param>
    /// <param name="model">軍団のアニメオブジェクト</param>
    public void InstantiateForceUI(ForceGroup force, GameObject model)
    {
        WorldSpaceUI_Force ui = Instantiate(m_ForceUIPrefab, m_ForceUIParent);  //UI生成
        ForceUIDict[force] = ui;                                              //辞書型に追加

        ui.SetDatas(force, model);  //データをセット

        UpdateForceUI();
    }

    /// <summary>
    /// 軍団が消えた時or移動時にUIを消す
    /// </summary>
    /// <param name="force">その軍団のデータ</param>
    public void RemoveForceUI(ForceGroup force)
    {
        if (ForceUIDict.ContainsKey(force))
        {
            Destroy(ForceUIDict[force].gameObject);
            ForceUIDict.Remove(force);
        }
    }

    /// <summary>
    /// 戦闘UI生成(この組み合わせでの初回戦闘時)
    /// </summary>
    /// <param name="playerForce"></param>
    /// <param name="enemyForce"></param>
    public void InstantiateBattleUI(ForceGroup playerForce, ForceGroup enemyForce)
    {
        //Debug.Log("戦闘UI生成");

        WorldSpaceUI_Battle ui = Instantiate(m_BattleUIPrefab, m_BattleUIParent);
        ui.Init(playerForce, enemyForce);

        BattleUIDict[new BattlePair() { PlayerForce = playerForce , EnemyForce = enemyForce }] = ui;

        ModelManager.Instance.InstantiateBattleEffect(playerForce, enemyForce); //戦闘エフェクト生成
    }

    public WorldSpaceUI_Battle GetWorldBattleUI(ForceGroup group)
    {
        foreach (var ui in BattleUIDict)    //戦闘UIを検索
        {
            if (ui.Key.PlayerForce == group || ui.Key.EnemyForce == group) //この大軍団が表示されている戦闘UIがあれば
            {
                return ui.Value;
            }
        }

        return null;
    }

    /// <summary>
    /// 戦闘UI削除
    /// </summary>
    public void RemoveBattleUI(ForceGroup group)
    {
        foreach (var ui in BattleUIDict)    //戦闘UIを検索
        {
            if (ui.Key.PlayerForce == group || ui.Key.EnemyForce == group) //この大軍団が表示されている戦闘UIがあれば
            {
                Destroy(ui.Value.gameObject);
                Destroy(ui.Value);
                BattleUIDict.Remove(ui.Key);
                break;
            }
        }

        ModelManager.Instance.RemoveBattleEffect(group);    //戦闘エフェクト削除
    }

    /// <summary>
    /// 勢力名UI生成
    /// </summary>
    public void InstantiateCountryUI(CountryData country)
    {
        WorldSpaceUI_Country ui = Instantiate(m_CountryUIPrefab, m_CountryUIParent);
        ui.Init(country);

        CountryUIDict[country] = ui;
    }

    /// <summary>
    /// 勢力名UI生成
    /// </summary>
    public void InstantiateTacForceUI(TacticsForce force)
    {
        WorldSpaceUI_TacForce ui = Instantiate(m_TacForceUIPrefab, m_TacForceUIParent);
        ui.SetUIData(force);

        TacForceUIDict[force] = ui;
    }

    /// <summary>
    /// オブジェクトUI生成
    /// </summary>
    public void InstantiateTacObjectUI(TacticsFieldObject obj)
    {
        WorldSpaceUI_TacObject ui = Instantiate(m_TacObjUIPrefab, m_TacForceUIParent);

        if (obj is SupplyBase supply)
        {
            ui.Init();
            ui.SetSupplyBaseData(supply);
            TacObjectUIDict[supply] = ui;
        }
        else if (obj is Tower tower)
        {
            ui.Init();
            ui.SetTowerData(tower);
            TacObjectUIDict[tower] = ui;
        }
    }


    /// <summary>
    /// ステートUIの情報を更新
    /// </summary>
    public void UpdateStateUI()
    {
        foreach (var stateui in m_StateUIList)
        {
            stateui.UpdateStateUI(stateui.StateData);
        }
    }

    /// <summary>
    /// 軍団UIの情報を更新
    /// </summary>
    public void UpdateForceUI()
    {
        foreach (var force in ForceUIDict)
        {
            var headForce = force.Key.GetListHead();

            force.Key.UpdateDatas();

            force.Value.UpdateForceUI(headForce);
        }
    }

    /// <summary>
    /// 戦闘UIの情報を更新(１時間ごと)
    /// </summary>
    public void UpdateBattleUIOnHour()
    {
        foreach (var ui in BattleUIDict.Values)
        {
            ui.UpdateUIOnHour();
        }
    }

    /// <summary>
    /// 戦術バトルUIの情報を更新
    /// </summary>
    public void UpdateTacForceUI()
    {
        foreach (var ui in TacForceUIDict.Values)
        {
            ui.UpdateUI();
        }
    }

    /// <summary>
    /// 戦術オブジェクトUIの情報を更新
    /// </summary>
    public void UpdateTacObjectUI()
    {
        foreach (var ui in TacObjectUIDict.Values)
        {
            ui.UpdateUI();
        }
    }
}
