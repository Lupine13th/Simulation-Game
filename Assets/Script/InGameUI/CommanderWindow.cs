using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CommanderWindow : TacticalMenuBase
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
    [Header("追加募集ボタン内の資金イメージ")]
    [SerializeField] private Image m_RecruitButtonFundImage;

    private ForceDataUI m_CurrentSelectingForce;

    private int m_RecruitCost = 0;

    private bool m_ActiveFlame = false;

    public override void Init()
    {
        SetRecruitText();
    }

    private void Update()
    {
        if (m_ActiveFlame)
        {
            SetRecruitText();
            UpdateCommandesData();
        }

        m_ActiveFlame = !m_ActiveFlame;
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

    public void UpdateCommandesData()
    {
        CommanderData selectCom = null;

        if (BattleSystemManager.Instance.MenuDict[MenuType.Enlist_Hard] is EnlistMenu menu) //徴兵メニューから呼び出した場合
        {
            if (menu.gameObject.activeSelf)
            {
                selectCom = menu.SelectingCommander;

                foreach (var button in m_ComButtonList)
                {
                    button.SetButtonData(button.Data);
                    button.ChangeSelecting(selectCom);
                }

                return;
            }
        }

        if (BattleSystemManager.Instance.MenuDict[MenuType.Forces] is ForcesMenu fmenu)     //軍団メニューから呼び出している場合
        {
            selectCom = m_CurrentSelectingForce.ForceData.Commander;    //選択中の指揮官を選択した軍団UIの指揮官に 

            foreach (var button in m_ComButtonList)
            {
                button.SetButtonData(button.Data);
                button.ChangeSelecting(selectCom);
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

        if (player.Fund < m_RecruitCost)
        {
            return;
        }

        if (m_RecruitCost >= 1) //資金がかかるならば    
        {
            player.ChangeFund(-m_RecruitCost);      //1000円支払う
            player.InstantiateRandomCommander();     //指揮官生成
        }
        else
        {
            player.InstantiateRandomCommander();     //指揮官生成
        }

        SetCommandersData(player.CommanderList);
        SetRecruitText();
    }

    /// <summary>
    /// 残り何人指揮官を募集できるか
    /// </summary>
    public void SetRecruitText()
    {
        var player = BattleSystemManager.Instance.PlayerCountry;

        m_RecruitCost = -(player.ForceList.Count + 1 - player.CommanderList.Count) * 1000;

        if (player.CommanderList.Count >= player.ForceList.Count + 2)    //軍団数 + 2よりも指揮官数が多ければ
        {
            if (player.Fund >= m_RecruitCost)
            {
                m_RecruitButtonText.SetText((m_RecruitCost) + "で募集可能");    //(軍団の数 + 2 + 1 - 指揮官の数) * 1000
                m_RecruitButtonText.color = Color.green;
            }
            else
            {
                m_RecruitButtonText.SetText((m_RecruitCost) + "で募集可能");
                m_RecruitButtonText.color = Color.red;
            }

            m_RecruitButtonFundImage.gameObject.SetActive(true);
        }
        else
        {
            m_RecruitButtonText.SetText("残り" + (player.ForceList.Count + 2 - player.CommanderList.Count) + "回募集可能");
            m_RecruitButtonText.color = Color.green;

            m_RecruitButtonFundImage.gameObject.SetActive(false);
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
