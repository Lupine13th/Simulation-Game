using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TacticsBattleResult : MonoBehaviour
{
    [Header("プレイヤー側勝敗テキスト")]
    [SerializeField] private TextMeshProUGUI m_PlayerWinText;
    [Header("敵側勝敗テキスト")]
    [SerializeField] private TextMeshProUGUI m_EnemyWinText;
    [Header("プレイヤー側勝敗背景")]
    [SerializeField] private Image m_PlayerWinBG;
    [Header("敵側勝敗背景")]
    [SerializeField] private Image m_EnemyWinBG;
    [Header("勝者側画像")]
    [SerializeField] private Sprite m_WinnerBG;
    [Header("敗者側画像")]
    [SerializeField] private Sprite m_LoserBG;
    [Header("プレイヤー側国旗")]
    [SerializeField] private Image m_PlayerFlag;
    [Header("敵側国旗")]
    [SerializeField] private Image m_EnemyFlag;
    [Header("プレイヤー側軍団リストの親")]
    [SerializeField] private Transform m_PlayerForceListParent;
    [Header("敵側軍団リストの親")]
    [SerializeField] private Transform m_EnemyForceListParent;
    [Header("軍団UIのプレハブ")]
    [SerializeField] private ResultForceUI m_UIPrefab;

    /// <summary>
    /// リザルト画面にデータを入力
    /// </summary>
    public void SetResultData(TacticsState winner)
    {
        //----------プレイヤー側----------

        m_PlayerFlag.sprite = TacticsBattleManager.Instance.PlayerForceList[0].OwnerCountry.CountryFlag;

        foreach (var force in TacticsBattleManager.Instance.PlayerForceList)
        {
            var tacForce = TacticsBattleManager.Instance.GetTacForceDataFromForceData(force, TacticsState.Player);

            var ui = Instantiate(m_UIPrefab, m_PlayerForceListParent);
            ui.SetForcesData(force, tacForce);
        }


        //----------敵側----------

        m_EnemyFlag.sprite = TacticsBattleManager.Instance.EnemyForceList[0].OwnerCountry.CountryFlag;

        foreach (var force in TacticsBattleManager.Instance.EnemyForceList)
        {
            var tacForce = TacticsBattleManager.Instance.GetTacForceDataFromForceData(force, TacticsState.Enemy);

            var ui = Instantiate(m_UIPrefab, m_EnemyForceListParent);
            ui.SetForcesData(force, tacForce);
        }


        switch (winner)
        {
            case TacticsState.Player:
                m_PlayerWinText.SetText("勝利");
                m_EnemyWinText.SetText("敗北");
                m_PlayerWinBG.sprite = m_WinnerBG;
                m_EnemyWinBG.sprite = m_LoserBG;
                break;
            case TacticsState.Enemy:
                m_PlayerWinText.SetText("敗北");
                m_EnemyWinText.SetText("勝利");
                m_PlayerWinBG.sprite = m_LoserBG;
                m_EnemyWinBG.sprite = m_WinnerBG;
                break;
        }
    }
}
