using UnityEngine;

public class TipsMenu : MonoBehaviour
{
    [Header("UI全体")]
    [SerializeField] private GameObject m_TipsMenuObject;

    private bool IsOpened = false;

    private const float kOpenedHeight = 165f;
    private const float kClosedHeight = -845f;

    /// <summary>
    /// ----------ボタン用----------ヒントメニュー開閉
    /// </summary>
    public void ChangeTipsMenu()
    {
        IsOpened = !IsOpened;   //逆の状態に

        Vector3 newpos = Vector3.zero;

        if (IsOpened)
        {
            newpos = new Vector3(0, kOpenedHeight, 0);
        }
        else
        {
            newpos = new Vector3(0, kClosedHeight, 0);
        }

        m_TipsMenuObject.transform.localPosition = newpos;
    }
}
