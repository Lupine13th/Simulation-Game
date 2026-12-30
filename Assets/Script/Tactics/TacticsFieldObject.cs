using UnityEngine;

public enum TouchingType
{
    None,
    Break,
    Occupy
}

public enum ObjectType
{
    SupplyBase,
    Tower,
    Count
}

public class TacticsFieldObject : MonoBehaviour
{
    [Header("どちらの勢力用の物体か")]
    [SerializeField] protected TacticsState m_TacState = TacticsState.None;
    [Header("触れることでどうすることが出来るか")]
    [SerializeField] protected TouchingType m_TouchType = TouchingType.None;
    [Header("効果対象")]
    [SerializeField] protected EffectiveTarget m_EffectTarget = EffectiveTarget.None;
    [Header("この物体の耐久度")]
    [SerializeField] protected int m_SettingMaxHP = 0;
    [Header("占領して有効化した後の耐久度")]
    [SerializeField] protected int m_ActiveMaxHP = 0;
    [Header("ヒットボックス")]
    [SerializeField] protected EffectiveRect m_EffectiveRect;

    protected CapsuleCollider m_HitBox;

    protected float m_ActiveCount = 0f;

    protected const float kActiveCount = 0.5f;

    protected int m_MaxHP { get; private set; }
    protected int m_HP { get; private set; }

    public TacticsState TacState => m_TacState;
    public TouchingType TouchType => m_TouchType;
    public EffectiveTarget Target => m_EffectTarget;
    public int MaxHP => m_MaxHP;
    public int HP => m_HP;
    public EffectiveRect EffectiveRect => m_EffectiveRect;

    

    private void Start()
    {
        m_HitBox = GetComponent<CapsuleCollider>();

        m_MaxHP = m_SettingMaxHP;
        m_HP = m_SettingMaxHP;
    }

    public virtual void Effect()
    {

    }

    /// <summary>
    /// 占領完了
    /// </summary>
    public void Occupied(TacticsForce force)
    {
        m_TouchType = TouchingType.Break;   //破壊対象に変更
        m_TacState = force.TacState;        //占領した側に

        m_MaxHP = m_ActiveMaxHP;            //有効化した際のHPに
        m_HP = m_ActiveMaxHP;
    }

    /// <summary>
    /// 攻撃を受けた
    /// </summary>
    /// <param name="value"></param>
    public void Damaged(int value)
    {
        m_HP -= value;
        WorldUIManager.Instance.TacObjectUIDict[this].InstantiateDamageText(-value);
    }

    /// <summary>
    /// 構造物破壊
    /// </summary>
    public virtual void DestroyObject()
    {
        WorldUIManager.Instance.TacObjectUIDict.Remove(this);
        TacticsFieldManager.Instance.TacticsObjectList.Remove(this);
        Destroy(this.gameObject);
    }
}
