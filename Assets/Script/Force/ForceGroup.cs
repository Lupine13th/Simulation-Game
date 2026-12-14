using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;
using static UnityEngine.Rendering.DebugUI.Table;

public enum BattleResult
{
    None,
    Win,
    Lose,
    Draw
}

public class ForceGroup
{
    /// <summary>
    /// Š‘®¨—Í
    /// </summary>
    public CountryData BelongCountry { get; private set; }

    /// <summary>
    /// ‚±‚ÌƒXƒe[ƒg‹y‚Ñ‘‹«‚É‚¢‚éŒR’c
    /// </summary>
    public List<Force> ThisPlaceForceList { get; private set; } = new List<Force>();

    /// <summary>
    /// ‚±‚ÌƒXƒe[ƒg‹y‚Ñ‘‹«‚É‚¢‚éŒR’c
    /// </summary>
    public List<BattleResult> BattleResultList { get; private set; } = new List<BattleResult>();

    /// <summary>
    /// UŒ‚’†‚ÌƒXƒe[ƒg(UŒ‚‚µ‚Ä‚¢‚È‚¢‚Ínull)
    /// </summary>
    public State AttackingState { get; private set; }

    /// <summary>
    /// UŒ‚’†‚Ì‘åŒR’c‚ª‰½ˆ‚ÌƒXƒe[ƒg‚©‚çUŒ‚‚µ‚Ä‚«‚Ä‚¢‚é‚©‚ÌƒŠƒXƒg
    /// </summary>
    public List<State> CurrentForcesAttacingStateList { get; private set; } = new List<State>();

    /// <summary>
    /// ’““Ô’†‚ÌƒXƒe[ƒg(UŒ‚‚µ‚Ä‚¢‚é‚Ínull)
    /// </summary>
    public State GuardingState { get; private set; }

    /// <summary>
    /// ‚±‚ÌŒR’c‚Ì‘•º—Í
    /// </summary>
    public int AllSoldier { get; private set; }

    /// <summary>
    /// í“¬‚ğs‚Á‚Ä‚¢‚È‚¢ƒJƒEƒ“ƒg(1ŠÔ‚²‚Æ‚É1‘‰Á)
    /// </summary>
    public int NotBattleCount { get; private set; }

    /// <summary>
    /// ‚±‚ÌŠÔ‚Ô‚ñí“¬‚ª‹N‚«‚È‚¯‚ê‚Î‰ñ•œ‚ªn‚Ü‚é
    /// </summary>
    public const int MaxNotBattleCount = 3;

    public bool InBattle { get; private set; } = false;

    /// <summary>
    /// ’““Ô‘åŒR’c‚ğ¶¬‚ÉŒÄ‚Ô
    /// </summary>
    /// <param name="state"></param>
    /// <param name="firstForce"></param>
    /// <param name="country"></param>
    public void GuarrisonGroupInit(State state, Force firstForce, CountryData country)
    {
        SetGuarrisonState(state);               //’““ÔƒXƒe[ƒg‚ğ“o˜^
        ThisPlaceForceList.Add(firstForce);     //‚±‚ÌŒR’c‚ğ‘åŒR’c‚É‰Á‚¦‚é
        SetBelongCountry(country);              //Š—L¨—Í‚ğİ’è
        UpdateDatas();
    }

    /// <summary>
    /// NU‘åŒR’c‚ğ¶¬‚ÉŒÄ‚Ô
    /// </summary>
    /// <param name="state"></param>
    /// <param name="firstForce"></param>
    /// <param name="country"></param>
    public void BorderGroupInit(State state, Force firstForce, CountryData country)
    {
        SetAttackState(state);                  //’““ÔƒXƒe[ƒg‚ğ“o˜^
        ThisPlaceForceList.Add(firstForce);     //‚±‚ÌŒR’c‚ğ‘åŒR’c‚É‰Á‚¦‚é
        SetBelongCountry(country);              //Š—L¨—Í‚ğİ’è
        UpdateDatas();
    }

    public void UpdateDatas()
    {
        int allSoldier = 0;

        foreach (var force in ThisPlaceForceList)   //ŒR’c‚Ì‘•º—Í‚ğ‘«‚µZ
        {
            allSoldier += force.Soldiers;
        }

        AllSoldier = allSoldier;
    }

    /// <summary>
    /// UŒ‚‚·‚éƒXƒe[ƒg‚ğİ’è
    /// </summary>
    /// <param name="state"></param>
    public void SetAttackState(State state)
    {
        AttackingState = state;
    }

    /// <summary>
    /// ’““Ô‚·‚éƒXƒe[ƒg‚ğİ’è
    /// </summary>
    /// <param name="state"></param>
    public void SetGuarrisonState(State state)
    {
        GuardingState = state;
    }

    /// <summary>
    /// ‘SŒR’c‚ğ‰ñ•œ‚³‚¹‚é(m‹C‚à‰ñ•œ)
    /// </summary>
    public void HealAllForces()
    {
        foreach (var force in ThisPlaceForceList)
        {
            force.HealSoldier1Per();
            force.HealMorale(1);
        }
    }

    /// <summary>
    /// æ“ª‚ÌŒR’c
    /// </summary>
    public Force GetListHead()
    {
        if (ThisPlaceForceList.Count == 0)
        {
            return null;
        }

        AlignmentForces();

        return ThisPlaceForceList[0];
    }

    /// <summary>
    /// è—ÌŠ®—¹‚µ‚½ŒR’c‚ª‚±‚Ìƒƒ\ƒbƒh‚ğŒÄ‚ÑAƒ^[ƒQƒbƒg‚ÌƒXƒe[ƒg‚É‘SŒR’c‚ğ’““Ô‚³‚¹‚é
    /// </summary>
    /// <param name="target"></param>
    public void EndOccupy(State target)
    {
        for (int i = 0; i < ThisPlaceForceList.Count; i++)
        {
            FieldManager.Instance.SetForceOnState(target, ThisPlaceForceList[i]);   //ŒR’c‚ğ’€ŸˆÚ“®‚³‚¹‚é
        }
    }

    /// <summary>
    /// ‰ó–Å‚µ‚½ŒR’c‚ğíœ
    /// </summary>
    /// <param name="force"></param>
    public void RemoveForce(Force force)
    {
        ThisPlaceForceList.Remove(force);   //ŒR’c‚ğíœ

        RemoveForceGroup();
    }

    /// <summary>
    /// í“¬‚ğs‚Á‚½ƒtƒ‰ƒO‚ğ•ÏX
    /// </summary>
    public void SetInBattle(bool on)
    {
        InBattle = on;
    }

    /// <summary>
    /// Š‘®¨—Í‚ğİ’è
    /// </summary>
    /// <param name="country"></param>
    public void SetBelongCountry(CountryData country)
    {
        BelongCountry = country;
    }

    /// <summary>
    /// í“¬Œ‹‰Ê‚ğ’Ç‰Á
    /// </summary>
    /// <param name="result"></param>
    public void AddBattleResult(BattleResult result)
    {
        BattleResultList.Add(result);
    }

    /// <summary>
    /// í“¬Œ‹‰Ê‚ğƒNƒŠƒA
    /// </summary>
    /// <param name="result"></param>
    public void ResetBattleResult()
    {
        BattleResultList.Clear();
    }

    /// <summary>
    /// ‚»‚Ì“ú‚Ì‘‡í“¬Œ‹‰Ê‚ğo‚·
    /// </summary>
    public BattleResult CheckBattleResultOnDate()
    {
        var winCount = 0;
        var loseCount = 0;
        var drawCount = 0;
        var mostCountResult = BattleResult.None;
        var mostCount = 0;

        if (BattleResultList.Count <= 0)    //í“¬‚ğs‚Á‚Ä‚¢‚È‚¢‚È‚çNone‚ğ•Ô‚·
        {
            return BattleResult.None;
        }

        foreach (var result in BattleResultList)
        {
            switch (result)                     
            {
                case BattleResult.Win:
                    winCount++;
                    if (mostCount < winCount)
                    {
                        mostCountResult = result;
                        mostCount = winCount;
                    }
                    break;
                case BattleResult.Lose:
                    loseCount++;
                    if (mostCount < loseCount)
                    {
                        mostCountResult = result;
                        mostCount = loseCount;
                    }
                    break;
                case BattleResult.Draw:
                    drawCount++;
                    if (mostCount < drawCount)
                    {
                        mostCountResult = result;
                        mostCount = drawCount;
                    }
                    break;
            }

            
        }

        return mostCountResult;
    }

    /// <summary>
    /// ‚±‚Ì‘åŒR’c‚ğíœ
    /// </summary>
    public void RemoveForceGroup()
    {
        if (ThisPlaceForceList.Count == 0)  //‚à‚µŒR’c‚ª‚¢‚È‚­‚È‚ê‚Î
        {
            if (BelongCountry.AttackingForceGroupDict.ContainsValue(this))    //UŒ‚’†‚Ì‘åŒR’c‚¾‚Á‚½‚ç
            {
                foreach (var pair in BelongCountry.AttackingForceGroupDict)
                {
                    if (pair.Value.Equals(this))
                    {
                        ModelManager.Instance.ChangeBattleModel(false, AttackingState, BelongCountry, this);  //ƒ‚ƒfƒ‹íœ
                        WorldUIManager.Instance.RemoveForceUI(this);                //UIíœ
                        BelongCountry.AttackingForceGroupDict.Remove(pair.Key);     //‘åŒR’cíœ

                        WorldUIManager.Instance.RemoveBattleUI(this);

                        break;  //ŠY“–‚·‚é‚à‚Ì‚ª•¡”‚È‚¯‚ê‚Î‚±‚±‚ÅI—¹
                    }
                }
            }
            else if (BelongCountry.GuardingForceGroupDict.ContainsValue(this))//–h‰q’†‚Ì‘åŒR’c‚¾‚Á‚½‚ç
            {
                foreach (var pair in BelongCountry.GuardingForceGroupDict)
                {
                    if (pair.Value.Equals(this))
                    {
                        ModelManager.Instance.ChangeGuarrisonModel(false, GuardingState, this);  //ƒ‚ƒfƒ‹íœ
                        WorldUIManager.Instance.RemoveForceUI(this);                //UIíœ
                        BelongCountry.GuardingForceGroupDict.Remove(pair.Key);      //‘åŒR’cíœ
                        break;  //ŠY“–‚·‚é‚à‚Ì‚ª•¡”‚È‚¯‚ê‚Î‚±‚±‚ÅI—¹
                    }
                }
            }
        }
    }

    /// <summary>
    /// ‚±‚Ì‘åŒR’c‚É’u‚¯‚éx‰‡UŒ‚‚Ìƒ_ƒ[ƒW‚ğŒvZ
    /// </summary>
    /// <returns></returns>
    public float CalculateSupportDamage()
    {
        var lastdamage = 0.0f;

        for (int i = 0; i < ThisPlaceForceList.Count; i++)
        {
            if ((ThisPlaceForceList[i].ForceType == ForceType.Artillery || ThisPlaceForceList[i].ForceType == ForceType.Tank) && i != 0)    //–C•º‚©íÔ•º‚Å‚ ‚èAæ“ª‚ÌŒR’c‚¶‚á‚È‚¢
            {
                var damage = ThisPlaceForceList[i].AttackPower * (1.0f + ThisPlaceForceList[i].Commander.Attack * 0.2f);                    //ŒR’c‚ÌUŒ‚—Í‚ÆwŠöŠ¯‚ÌUŒ‚—Í‚ğŠî‚Éƒx[ƒX‚Ìƒ_ƒ[ƒW‚ğŒvZ
                damage *= (ThisPlaceForceList[i].Soldiers / 1000f);                                                                         //•º”‚Å•â³
                damage /= 10;

                lastdamage += damage;
            }
        }

        if (lastdamage < 0.5f)
        {
            lastdamage = 0.0f;
        }

        return lastdamage;
    }

    /// <summary>
    /// ‘O—ñ‚É‚¢‚é‚×‚«ƒLƒƒƒ‰‚ÆŒã—ñ‚É‚¢‚é‚×‚«ƒLƒƒƒ‰‚Ì‡‚É‚È‚é‚æ‚¤‚É•À‚Ñ‘Ö‚¦
    /// </summary>
    public void AlignmentForces()
    {
        var frontrowList = new List<Force>();   //•à•ºE–¯•ºE‹R•º‚È‚Ç‚Ì‘O—ñ
        var backrowList = new List<Force>();    //–C•ºEíÔ•º‚È‚Ç‚ÌŒã—ñ

        foreach (var force in ThisPlaceForceList)
        {
            switch (force.ForceType)
            {
                case ForceType.Infantry:
                case ForceType.Militia:
                case ForceType.Cavalry:
                    frontrowList.Add(force);
                    break;
                case ForceType.Artillery:
                case ForceType.Tank:
                    backrowList.Add(force);
                    break;
            }
        }

        ThisPlaceForceList.Clear();

        foreach (var force in frontrowList)
        {
            ThisPlaceForceList.Add(force);
        }
        foreach (var force in backrowList)
        {
            ThisPlaceForceList.Add(force);
        }
    }

    /// <summary>
    /// Œ»İNU‚ğs‚Á‚Ä‚¢‚é‹’“_(‰½ˆ‚©‚çNU‚µ‚Ä‚¢‚é‚©)‚ğƒZƒbƒg
    /// </summary>
    /// <param name="states"></param>
    public void SetCurrentForcesAttacingStateList(List<State> states)
    {
        CurrentForcesAttacingStateList = states;
    }

    /// <summary>
    /// UŒ‚‚ğs‚Á‚Ä‚¢‚½ƒXƒe[ƒg‚Ö‚Ì“P‘Ş
    /// </summary>
    public void Retreat()
    {
        foreach (var force in ThisPlaceForceList)
        {
            FieldManager.Instance.SetForceOnState(CurrentForcesAttacingStateList[0], force);
        }
    }
}
