using UnityEngine;

public enum CommanderCharacteristic
{
    None,
    InfantryPro,
    MilitiaPro,
    ArtilleryPro,
    CavalryPro,
    TankPro,
    Count
}

public struct CommanderCharacteristicData
{
    public CommanderCharacteristic type;
    public string dispName;
    public BuffData buff;
}

public class CommanderData
{
    public int Attack {  get; private set; }
    public int Defense {  get; private set; }
    public int Logitics {  get; private set; }
    public int Supply {  get; private set; }
    public CultureData OwnCulture { get; private set; }
    public CommanderCharacteristicData OwnCharacteristic { get; private set; }
    public Sprite Portrait { get; private set; }
    public Force BelongForce { get; private set; }

    public bool IsInjuring { get; private set; } = false;

    private int m_InjureDate = 0;

    private const int kRestPeriodDate = 30;

    public void Init()
    {
        Attack = Random.Range(0, 5);
        Defense = Random.Range(0, 5);
        Logitics = Random.Range(0, 5);
        Supply = Random.Range(0, 5);

        OwnCulture = BattleSystemManager.Instance.GetRandomCultureData();
        OwnCharacteristic = BattleSystemManager.Instance.GetRandomCommanderCharacteristicData();
    }

    /// <summary>
    /// 日ごとの指揮官情報更新
    /// </summary>
    public void UpdateCommanderDataOnDate()
    {
        if (IsInjuring)
        {
            m_InjureDate++;

            if (kRestPeriodDate <= m_InjureDate)
            {
                IsInjuring = false;
            }
        }
    }

    /// <summary>
    /// ポートレート設定
    /// </summary>
    /// <param name="sprite"></param>
    public void SetPortrait(Sprite sprite)
    {
        Portrait = sprite;
    }

    /// <summary>
    /// 指揮している軍団を設定
    /// </summary>
    /// <param name="force"></param>
    public void SetBelongForce(Force force)
    {
        BelongForce = force;
    }

    /// <summary>
    /// 指揮している軍団を無しに
    /// </summary>
    /// <param name="force"></param>
    public void RemoveBelongForce()
    {
        BelongForce = null;
    }

    public void Injure()
    {
        IsInjuring = true;
    }
}
