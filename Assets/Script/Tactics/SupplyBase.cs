using System.Collections.Generic;
using UnityEngine;

public class SupplyBase : TacticsFieldObject
{
    public override void Effect()
    {
        if (EffectiveRect.EffectingForceList.Count == 0) return;    //”ÍˆÍ“à‚ÉŒR’c‚ª‹‚È‚¯‚ê‚Î‚±‚±‚Å‹A‚·

        foreach (var force in EffectiveRect.EffectingForceList)
        {
            HealForce(force);               //”ÍˆÍ“à‚ÌŒR’c‚ğ‰ñ•œ‚·‚é
        }
    }

    /// <summary>
    /// ƒGƒŠƒA“à‚ÌŒR’c‚ğ‰ñ•œ‚·‚é
    /// </summary>
    /// <param name="force"></param>
    public void HealForce(TacticsForce force)
    {
        force.ChangeMorale(2.0f);

        if (m_HP > 1 && force.Soldiers < force.MaxSoldiers)
        {
            int healValue = force.MaxSoldiers / 50;

            if (force.Soldiers + healValue > force.MaxSoldiers) //Å‘å”‚ğ‰z‚¦‚éê‡
            {
                healValue = force.MaxSoldiers - force.Soldiers; //‚¿‚å‚¤‚ÇÅ‘å’l‚É‚È‚é‚æ‚¤‚É‚·‚é
            }

            if (m_HP - healValue <= 0)  //Œ»İ‚Ì‰ñ•œ—Ê‚Å0ˆÈ‰º‚É‚È‚éê‡
            {
                healValue = m_HP - 1;   //1‚¾‚¯c‚é‚æ‚¤‚É‚·‚é
            }

            force.HealSoldiers(healValue);
            Damaged(healValue);
        }
    }

    public override void DestroyObject()
    {
        TacticsBattleManager.Instance.AddBrokenBaseCount(TacState);
        base.DestroyObject();
    }
}
