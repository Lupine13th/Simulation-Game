using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CommanderWindow : TacticalMenu
{
    /// <summary>
    /// 現在募集されている将官のボタンリスト
    /// </summary>
    [SerializeField] private List<CommanderButton> m_ComButtonList = new List<CommanderButton>();

    [Header("指揮官ボタンプレファブ")]
    [SerializeField] private CommanderButton m_ComButtonPrefab;
    [Header("指揮官ボタンの親")]
    [SerializeField] private Transform m_ComButtonParent;
    [Header("追加募集ボタン")]
    [SerializeField] private TextMeshProUGUI m_RecruitButtonText;

    private ForceDataUI m_CurrentSelectingForce;

    public override void Init()
    {
        SetRecruitText();
    }

    /// <summary>
    /// それぞれのボタンに反映
    /// </summary>
    public void SetCommandersData(List<CommanderData> list)
    {
        CommanderData selectCom = null;

        if (m_ComButtonList.Count != 0)
        {
            for (int i = 0; i < m_ComButtonList.Count; i++)
            {
                Destroy(m_ComButtonList[i].gameObject); //一旦全削除
            }
        }

        m_ComButtonList.Clear();    //リストもクリア

        if (BattleSystemManager.Instance.MenuDict[MenuType.Enlist_Hard] is EnlistMenu menu) //徴兵メニューから呼び出した場合
        {
            if (menu.gameObject.activeSelf)
            {
                selectCom = menu.SelectingCommander;

                for (int i = 0; i < list.Count; i++)
                {
                    var button = Instantiate(m_ComButtonPrefab, m_ComButtonParent);
                    button.SetButtonData(list[i]);                                                      //データ入力
                    button.Button.onClick.AddListener(() => menu.SetSelectingCommander(button.Data));   //ボタンに選択機能を持たせる
                    button.ChangeSelecting(selectCom);                                                  //色変更

                    m_ComButtonList.Add(button);
                }
                return;
            }
        }

        if (BattleSystemManager.Instance.MenuDict[MenuType.Forces] is ForcesMenu fmenu)     //軍団メニューから呼び出している場合
        {
            selectCom = m_CurrentSelectingForce.ForceData.Commander;    //選択中の指揮官を選択した軍団UIの指揮官に 

            for (int i = 0; i < list.Count; i++)
            {
                var button = Instantiate(m_ComButtonPrefab, m_ComButtonParent);
                button.SetButtonData(list[i]);                                                      //データ入力
                button.Button.onClick.AddListener(() => m_CurrentSelectingForce.ForceData.SetCommander(button.Data));   //ボタンに指揮官変更を持たせる
                button.Button.onClick.AddListener(() => BattleSystemManager.Instance.MenuDict[MenuType.Commander].gameObject.SetActive(false));   //指揮官メニューを閉じる機能も
                button.Button.onClick.AddListener(() => m_CurrentSelectingForce.UpdateUI());        //軍団UIを更新
                button.Button.onClick.AddListener(() => SetSelectingForce(null));                   //選択中の軍団をリセットする機能も
                button.ChangeSelecting(selectCom);                                                  //色変更

                m_ComButtonList.Add(button);
            }
            return;
        }
    }

    /// <summary>
    /// ----------ボタン用----------資金を使って指揮官を募集する
    /// </summary>
    public void RecruitCommander()
    {
        var player = BattleSystemManager.Instance.PlayerCountry;

        if (player.CommanderList.Count >= player.ForceList.Count + 2)
        {
            return;
        }

        /*if (player.ChangeFund(-1000))    //1000円支払う
        {
            player.InstantiateRandomCommander();     //指揮官生成
            SetCommandersData(player.CommanderList); //リスト更新
        }*/

        player.InstantiateRandomCommander();     //指揮官生成
        SetCommandersData(player.CommanderList); //リスト更新

        SetRecruitText();
    }

    /// <summary>
    /// 残り何人指揮官を募集できるか
    /// </summary>
    public void SetRecruitText()
    {
        var player = BattleSystemManager.Instance.PlayerCountry;

        if (player.CommanderList.Count >= player.ForceList.Count + 2)    //軍団数 + 2よりも指揮官数が多ければ
        {
            m_RecruitButtonText.SetText("募集不可");
            m_RecruitButtonText.color = Color.red;
        }
        else
        {
            m_RecruitButtonText.SetText("残り" + (player.ForceList.Count + 2 - player.CommanderList.Count) + "回募集可能");
            m_RecruitButtonText.color = Color.green;
        }
    }

    /// <summary>
    /// 現在変更を加えようとしている軍団をセット
    /// </summary>
    /// <param name="ui"></param>
    public void SetSelectingForce(ForceDataUI ui)
    {
        m_CurrentSelectingForce = ui;
    }
}
