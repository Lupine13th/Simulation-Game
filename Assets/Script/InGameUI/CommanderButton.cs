
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CommanderButton : MonoBehaviour
{
    [Header("ポートレート")]
    [SerializeField] private Image m_Portrait;
    [Header("攻撃")]
    [SerializeField] private TextMeshProUGUI m_AttackText;
    [Header("防御")]
    [SerializeField] private TextMeshProUGUI m_DefenceText;
    [Header("策謀")]
    [SerializeField] private TextMeshProUGUI m_LogiticText;
    [Header("補給")]
    [SerializeField] private TextMeshProUGUI m_SupplyText;
    [Header("民族名")]
    [SerializeField] private TextMeshProUGUI m_CultureNameText;
    [Header("民族")]
    [SerializeField] private TextMeshProUGUI m_CultureText;
    [Header("特性名")]
    [SerializeField] private TextMeshProUGUI m_CharacteristicNameText;
    [Header("特性")]
    [SerializeField] private TextMeshProUGUI m_CharacteristicText;
    [Header("選択中テキスト")]
    [SerializeField] private TextMeshProUGUI m_SelectingText;
    [Header("背景イメージ")]
    [SerializeField] private Image m_BackGround;
    [Header("ボタン")]
    [SerializeField] private CustomButton m_Button;

    /// <summary>
    /// このデータが表している指揮官のデータ
    /// </summary>
    public CommanderData Data { get; private set; }

    public CustomButton Button => m_Button;

    public void SetButtonData(CommanderData data)
    {
        Data = data;

        m_Portrait.sprite = data.Portrait;                  //ポートレート設定
        m_AttackText.SetText(data.Attack.ToString());       //攻撃
        m_DefenceText.SetText(data.Defense.ToString());     //防御
        m_LogiticText.SetText(data.Logitics.ToString());    //策謀
        m_SupplyText.SetText(data.Supply.ToString());       //補給

        m_CultureNameText.SetText(data.OwnCulture.dispName);            //民族名
        m_CultureText.SetText(data.OwnCulture.comBuff.valueInfo);               //民族特性
        m_CharacteristicNameText.SetText(data.OwnCharacteristic.dispName); //特性名
        m_CharacteristicText.SetText(data.OwnCharacteristic.buff.valueInfo);    //特性
    }

    /// <summary>
    /// 選択中か否かの表示を変更
    /// </summary>
    /// <param name="on"></param>
    public void ChangeSelecting(CommanderData selectCom)
    {
        if (Data.BelongForce != null)
        {
            m_SelectingText.gameObject.SetActive(true);
            m_SelectingText.SetText(Data.BelongForce.ForcesName + "を指揮");
            m_BackGround.color = Color.yellow;
        }
        else
        {
            if (Data == selectCom)
            {
                m_SelectingText.gameObject.SetActive(true);
                m_SelectingText.SetText("選択済み");
                m_BackGround.color = Color.lightGreen;
            }
            else if (Data.IsInjuring)
            {
                m_SelectingText.gameObject.SetActive(true);
                m_SelectingText.SetText("負傷中");
                m_BackGround.color = Color.mediumVioletRed;
            }
            else
            {
                m_SelectingText.gameObject.SetActive(false);
                m_BackGround.color = Color.gray;
            }
        }
    }
}
