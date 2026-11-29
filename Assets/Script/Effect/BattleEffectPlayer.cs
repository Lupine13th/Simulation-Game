using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class BattleEffectPlayer : MonoBehaviour
{
    [Header("エフェクト出現の間隔")]
    [SerializeField] private float m_Duration;
    [Header("エフェクト消滅までの間隔")]
    [SerializeField] private float m_Lifetime;
    [Header("エフェクト出現範囲")]
    [SerializeField] private Vector3 m_SquareSize;
    [Header("最大エフェクト出現個数")]
    [SerializeField] private int m_MaxEffectCount;
    [Header("エフェクトのプレファブ")]
    [SerializeField] private Effect m_EffectPrefab;
    [Header("エフェクトの親")]
    [SerializeField] private Transform m_EffectParent;

    private float m_CurrentCount;

    public List<Effect> EffectList { get; private set; } = new List<Effect>();

    private void Update()
    {
        m_CurrentCount += Time.deltaTime;
        if (m_Duration < m_CurrentCount)
        {
            m_CurrentCount = 0.0f;
            if (EffectList.Count <= m_MaxEffectCount) //時間がくればエフェクト生成
            {
                float posX = Random.Range(transform.position.x + m_SquareSize.x, transform.position.x + -m_SquareSize.x); //長方形型の範囲を取得
                float posZ = Random.Range(transform.position.z + m_SquareSize.z, transform.position.z + -m_SquareSize.z);
                Effect effect = Instantiate(m_EffectPrefab, new Vector3(posX, 0, posZ), Quaternion.identity, m_EffectParent);    //生成
                effect.ParticleSystem.Play();
                effect.SetParent(this, m_Lifetime);
                EffectList.Add(effect);
            }
        }
    }
}
