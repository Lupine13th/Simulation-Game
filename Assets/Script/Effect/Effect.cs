using UnityEngine;

public class Effect : MonoBehaviour
{
    [SerializeField] private ParticleSystem m_ParticleSystem;

    public ParticleSystem ParticleSystem => m_ParticleSystem;

    private BattleEffectPlayer m_BattleEffectPlayer;

    private float m_Time = 0.0f;

    private float m_MaxTime;

    private void Update()
    {
        m_Time += Time.deltaTime;
        if (m_MaxTime < m_Time)
        {
            Destroy(gameObject);

            if (m_BattleEffectPlayer == null) return;

            if (m_BattleEffectPlayer.EffectList.Contains(this))
            {
                m_BattleEffectPlayer.EffectList.Remove(this);
            }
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
        m_MaxTime = time;
    }

    public void SetTimer(float time)
    {
        m_MaxTime = time;
    }
}
