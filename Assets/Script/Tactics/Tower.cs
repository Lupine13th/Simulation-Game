using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Tower : TacticsFieldObject
{
    private void Update()
    {
        if (EffectiveRect.EffectingForceList.Count == 0) return;    //”ÍˆÍ“à‚ÉŒR’c‚ª‹‚È‚¯‚ê‚Î‚±‚±‚Å‹A‚·

        m_ActiveCount += Time.deltaTime;

        if (m_ActiveCount > kActiveCount)
        {
            m_ActiveCount = 0;

            foreach (var force in EffectiveRect.EffectingForceList)
            {
                AttackingTower(force);               //”ÍˆÍ“à‚ÌŒR’c‚ğ‰ñ•œ‚·‚é
            }
        }
    }

    /// <summary>
    /// ƒGƒŠƒA“à‚Ì“GŒR’c‚ğUŒ‚‚·‚é
    /// </summary>
    /// <param name="force"></param>
    public void AttackingTower(TacticsForce force)
    {
        if (m_TacState == TacticsState.None || force.TacState == m_TacState)    //“¯‚¶¨—ÍE‚±‚Ì‘_Œ‚˜E‚ª’†—§‚Ìê‡
        {
            return;
        }

        force.Damaged(force.Soldiers / 100);    //ŒR’c‚Ì•º”‚Ì100•ª‚Ì1‚ÌŒÅ’èƒ_ƒ[ƒW‚ğ—^‚¦‚é
    }
}
