using UnityEngine;

public class Effect : MonoBehaviour
{
    [SerializeField] private ParticleSystem m_ParticleSystem;

    public ParticleSystem ParticleSystem => m_ParticleSystem;

    private BattleEffectPlayer m_BattleEffectPlayer;

    private float m_Time = 0.0f;

    public float MaxTime;

    private void Update()
    {
        m_Time += Time.deltaTime;
        if (MaxTime < m_Time)
        {
            Destroy(gameObject);
            m_BattleEffectPlayer.EffectList.Remove(this);
        }
    }

    /// <summary>
    /// 親を取得し、自動削除される時間もセット
    /// </summary>
    /// <param name="player"></param>
    /// <param name="time"></param>
    public void SetParent(BattleEffectPlayer player, float time)
    {
        m_BattleEffectPlayer = player;
        MaxTime = time;
    }
}
