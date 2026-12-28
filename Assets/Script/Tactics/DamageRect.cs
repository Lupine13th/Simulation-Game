using System.Collections.Generic;
using UnityEngine;

public class DamageRect : MonoBehaviour
{
    [Header("軍団レイヤー")]
    [SerializeField] private LayerMask m_TacticForceLayor;
    [Header("テクスチャ")]
    [SerializeField] private SpriteRenderer m_Texture;

    private TacticsState m_TacState = TacticsState.None;

    private float m_DamageValue;

    private float m_LaunchCount;

    private float m_Count;

    private const float kRadius = 2.56f;

    private void Update()
    {
        if (!TacticsFieldManager.Instance.NowPlaying) return;

        m_Count += Time.deltaTime;

        if (m_LaunchCount < m_Count)
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, kRadius, m_TacticForceLayor);

            ModelManager.Instance.InstantiateTacticsEffect(TacEffectType.Bomb, transform.position);     //爆発エフェクト生成

            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<TacticsForce>(out var force))   //範囲内の軍団に攻撃
                {
                    if (m_TacState != force.TacState)       //撃った側の勢力じゃない場合
                    {
                        force.Damaged((int)m_DamageValue);  //ダメージを与える
                    }
                    else
                    {
                        continue;
                    }
                }
                else
                {
                    continue;
                }
            }

            Destroy(gameObject);
            Destroy(this);
        }
    }

    /// <summary>
    /// 生成時にこのダメージ範囲の設定を行う
    /// </summary>
    /// <param name="shooter"></param>
    /// <param name="scale"></param>
    /// <param name="damage"></param>
    /// <param name="count"></param>
    public void SetDamageRect(TacticsForce shooter, float scale, float count)
    {
        switch (shooter.TacState)
        {
            case TacticsState.Player:
                m_Texture.color = Color.blue;    //プレイヤーにダメージを与える範囲の場合、赤色に
                break;
            case TacticsState.Enemy:
                m_Texture.color = Color.red;   //敵にダメージを与える範囲の場合、青色に
                break;
        }

        m_TacState = shooter.TacState;
        transform.localScale = new Vector3(scale, scale, scale);
        m_DamageValue = shooter.DefaultAttack / 4;
        m_LaunchCount = count;
    }
}
