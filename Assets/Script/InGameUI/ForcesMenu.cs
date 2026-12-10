using System.Collections.Generic;
using System.Xml.Schema;
using TMPro;
using UnityEngine;

public class ForcesMenu : TacticalMenu
{
    [Header("軍団の親")]
    [SerializeField] private Transform m_ListContent;
    [Header("複数選択ボタン")]
    [SerializeField] private TextMeshProUGUI m_MultipleSelectButtonText;
    [Header("軍団UIプレファブ")]
    [SerializeField] private ForceDataUI m_ForcePrehab;
    [Header("軍団UIプレファブ(ハードコア)")]
    [SerializeField] private ForceDataUI m_HardCoreForcePrehab;
    [Header("徴兵メニュー")]
    [SerializeField] private EnlistMenu m_EnlistMenu;

    public List<ForceDataUI> ForceUIList { get; private set; } = new List<ForceDataUI>();

    /// <summary>
    /// ワールド軍団UIを押して展開したときのトリガー
    /// </summary>
    public bool FromWorldUiTrigger { get; private set; } = false;

    /// <summary>
    /// ワールド軍団UIから取得するデータ
    /// </summary>
    public List<Force> FromWorldUiDataList { get; private set; } = new List<Force>();

    public override void Init()
    {
        AudioManager.Instance.PlaySE(SEType.Main, SEType.Force);

        UpdateForceUI(BattleSystemManager.Instance.SelectingCountry);   //軍隊メニューを更新
        //CloseEnlistMenu();                                              //徴兵メニューを閉じる
        BattleSystemManager.Instance.ResetOwnedAllStateColor(BattleSystemManager.Instance.SelectingCountry);                        //ステート色を一旦リセット
        BattleSystemManager.Instance.SelectingState.SetStateColor(FieldManager.Instance.StateColorDict[StateColorType.Selecting]);  //選択ステートのみ色変更

        if (FromWorldUiTrigger)
        {
            FromWorldUiTrigger = false;

            foreach (var ui in ForceUIList)
            {
                if (FromWorldUiDataList.Contains(ui.ForceData))
                {
                    ui.SelectingOn();
                }
            }
        }
    }

    private void LateUpdate()
    {
        RefreshForceMenu();
    }

    /// <summary>
    /// この勢力が所有する軍団分のUIを生成する
    /// </summary>
    /// <param name="country"></param>
    public void InstanciateForceDataUI(CountryData country)
    {
        foreach (var force in country.ForceList)
        {
            ForceDataUI currentForceObj = null;  //ListにForce情報が記入されたUIオブジェクトを配置していく

            if (GameManager.Instance.BattleSystemMode == SystemMode.Casual)
            {
                currentForceObj = Instantiate(m_ForcePrehab, m_ListContent);
            }
            else
            {
                currentForceObj = Instantiate(m_HardCoreForcePrehab, m_ListContent);
            }

            currentForceObj.SetForceDataUI(force);
            currentForceObj.RefreshPositionName();
            ForceUIList.Add(currentForceObj);
        }
    }

    /// <summary>
    /// 軍団メニューを更新
    /// </summary>
    public void RefreshForceMenu()
    {
        var garbageList = new List<ForceDataUI>();
        int selectCount = 0;

        foreach (var forceUi in ForceUIList)
        {
            if (forceUi.ForceData != null)
            {
                forceUi.UpdateUI();  //情報更新
                if (forceUi.IsSelecting)
                {
                    selectCount++;
                }
            }
            else
            {
                garbageList.Add(forceUi);   //ゴミ箱へ
            }
        }

        m_MultipleSelectButtonText.SetText("現在選択中の軍団(" + selectCount.ToString() + ")を配置換え");

        for (int i = 0; i < garbageList.Count; i++)
        {
            Destroy(garbageList[i].gameObject);     //オブジェクト削除
            ForceUIList.Remove(garbageList[i]);   //ゴミ箱の中を処理
        }
    }

    /// <summary>
    /// -----ボタン用-----選択中の軍団全ての配置を変える命令メニューを展開する
    /// </summary>
    public void OpenOrderMenuInMultipleButton()
    {
        var list = new List<Force>();       //選択中の軍団リスト

        foreach (var ui in ForceUIList)
        {
            if (ui.IsSelecting)             //選択中なら
            {
                list.Add(ui.ForceData);     //リストに追加
            }
        }

        FieldManager.Instance.GetBorderAndStateData(BattleSystemManager.Instance.PlayerCountry);//国境と自ステートをハイライト
        BattleSystemManager.Instance.OpenOrderMenu(list);                                       //命令メニュー出現＆Manager内での編集ステートを変更
    }

    public void OpenEnlistMenu()
    {
        if (BattleSystemManager.Instance.MenuDict[MenuType.Enlist] is EnlistMenu menu && GameManager.Instance.BattleSystemMode == SystemMode.Casual)    //カジュアル時
        {
            menu.gameObject.SetActive(true);
            menu.Init();
        }
        else if (BattleSystemManager.Instance.MenuDict[MenuType.Enlist_Hard] is EnlistMenu hmenu && GameManager.Instance.BattleSystemMode == SystemMode.HardCore)   //ハードコア時
        {
            hmenu.gameObject.SetActive(true);
            hmenu.Init();
        }
    }

    public void CloseEnlistMenu()
    {
        /*m_EnlistMenu.ResetEnlistMenu();
        m_EnlistMenu.gameObject.SetActive(false);*/

        if (BattleSystemManager.Instance.MenuDict[MenuType.Enlist] is EnlistMenu menu && GameManager.Instance.BattleSystemMode == SystemMode.Casual)
        {
            menu.ResetEnlistMenu();
            BattleSystemManager.Instance.MenuDict[MenuType.Enlist].gameObject.SetActive(false);
        }

        if (BattleSystemManager.Instance.MenuDict[MenuType.Enlist_Hard] is EnlistMenu hmenu && GameManager.Instance.BattleSystemMode == SystemMode.HardCore)
        {
            hmenu.ResetEnlistMenu();
            BattleSystemManager.Instance.MenuDict[MenuType.Enlist_Hard].gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// 軍団編集ボタン押したとき
    /// </summary>
    public void ChangeEditMenu()
    {
        var bsManager = BattleSystemManager.Instance;

        if (bsManager.CurrentEditState == EditState.None)    //編集モードになる前
        {
            foreach (var UI in ForceUIList)
            {
                UI.GetComponent<ForceDataUI>().OpenEditButton();                //編集ボタン出現
            }

            bsManager.ChangeEditingState(EditState.Force);   //編集モードに移行
        }
        else if (bsManager.CurrentEditState == EditState.Force)  //編集モード後
        {
            foreach (var UI in ForceUIList)
            {
                UI.GetComponent<ForceDataUI>().CloseEditButton();               //編集ボタン消去
            }

            bsManager.MenuDict[MenuType.Order].GetComponent<OrderMenu>().ClearButtonList();  //命令ボタンを全消去
            bsManager.CloseOrderMenu();                      //命令メニュー消去

            foreach (var state in FieldManager.Instance.GetOwnedStateList(bsManager.PlayerCountry).ToArray())
            {
                if (state == bsManager.SelectingState)   //選択中のステートの場合
                {
                    state.SetStateColor(FieldManager.Instance.StateColorDict[StateColorType.Selecting]);    //選択カラーに戻す
                }
                else
                {
                    state.SetStateColor(bsManager.PlayerCountry.CountryColor);           //国家カラーに戻す
                }
            }

            bsManager.ChangeEditingState(EditState.None);    //編集モードオフ
        } 
    }

    /// <summary>
    /// 軍団編集ボタン押したとき
    /// </summary>
    public void ChangeEditMenu(bool on)
    {
        var bsManager = BattleSystemManager.Instance;

        if (on)     //編集モード:オン
        {
            bsManager.ChangeEditingState(EditState.Force);   //編集モードに移行
        }
        else if (!on)  //編集モード:オフ
        {
            bsManager.MenuDict[MenuType.Order].GetComponent<OrderMenu>().ClearButtonList();  //命令ボタンを全消去
            bsManager.CloseOrderMenu();                      //命令メニュー消去

            foreach (var state in FieldManager.Instance.GetOwnedStateList(bsManager.PlayerCountry).ToArray())
            {
                if (state == bsManager.SelectingState)   //選択中のステートの場合
                {
                    state.SetStateColor(FieldManager.Instance.StateColorDict[StateColorType.Selecting]);    //選択カラーに戻す
                }
                else
                {
                    state.SetStateColor(bsManager.PlayerCountry.CountryColor);           //国家カラーに戻す
                }
            }

            bsManager.ChangeEditingState(EditState.None);    //編集モードオフ
        }
    }

    public void UpdateForceUI(CountryData country)
    {
        foreach (var obj in ForceUIList)
        {
            Destroy(obj.gameObject);
        }

        ForceUIList.Clear();

        InstanciateForceDataUI(country);
    }

    /// <summary>
    /// 全ての軍団の選択状態を解除
    /// </summary>
    public void AllForceUiSelectingDefuse()
    {
        foreach (var ui in ForceUIList)
        {
            ui.SelectingOff();
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="group"></param>
    public void GetDataFromWorlldUI(ForceGroup group)
    {
        FromWorldUiTrigger = true;

        FromWorldUiDataList.Clear();

        foreach (var ui in group.ThisPlaceForceList)
        {
            FromWorldUiDataList.Add(ui);
        }
    }

}
