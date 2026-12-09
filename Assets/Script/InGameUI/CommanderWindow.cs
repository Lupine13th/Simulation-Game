using System.Collections.Generic;
using UnityEngine;

public class CommanderWindow : TacticalMenu
{
    /// <summary>
    /// 現在募集されている将官のボタンリスト
    /// </summary>
    [SerializeField] private List<CommanderButton> m_ComButtonList = new List<CommanderButton>();

    /// <summary>
    /// それぞれのボタンに反映
    /// </summary>
    public void SetCommandersData(List<CommanderData> list)
    {
        int selectNum = 0;

        if (BattleSystemManager.Instance.MenuDict[MenuType.Enlist_Hard] is EnlistMenu menu)
        {
            selectNum = menu.SelectingCommanderIndex;
        }

        for (int i = 0; i < list.Count; i++)
        {
            m_ComButtonList[i].SetButtonData(list[i]);  //データ入力

            if (i == selectNum)                             //選択中のナンバーのボタン
            {
                m_ComButtonList[i].ChangeSelecting(true);   //色変更
            }
            else
            {
                m_ComButtonList[i].ChangeSelecting(false);  //色そのまま
            }
        }
    }
}
