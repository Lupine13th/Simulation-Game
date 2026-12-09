using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum LogType
{
    CommanderCulture_Good, 
    CommanderCulture_Bad, 
    CommanderCharacteristic_Good, 
    CommanderCharacteristic_Bad,
    SoldierCulture_Good, 
    SoldierCulture_Bad,
    PlayerCanon,
    EnemyCommanderCulture,
    EnemyCharacteristic,
    EnemySoldierCulture
}

public struct LogData
{
    public int priority;    //優先度
    public bool isGood;     //良い評価？
    public string text;     //テキストデータ
}

public class AnalysisLog : MonoBehaviour
{
    [Header("ログの種類のイメージ")]
    [SerializeField] private Image m_EvaluationImage;
    [Header("ログテキスト")]
    [SerializeField] private TextMeshProUGUI m_EvaluationText;

    public int m_Priority = 0;

    public void SetLog(LogData data)
    {
        m_Priority = data.priority;
        m_EvaluationImage.color = data.isGood ? Color.lightGreen : Color.paleVioletRed;
        m_EvaluationText.SetText(data.text);
    }
}
