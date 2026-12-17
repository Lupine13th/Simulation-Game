using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public enum ForceType
{
    Infantry = 0,
    Militia = 1,
    Artillery = 2,
    Cavalry = 3,
    Tank = 4,
    None,
}

public enum BattleType
{
    None,
    Offensive,  //攻略戦
    Encounter   //遭遇戦
}

public enum BuffType
{
    None,
    Attack,
    Defense,
    Occupy,
    Speed,
    Cost,
    AttackDice,
    DefenseDice,
    Terrain,
}

public class ForceData
{
    public string ForcesName;
    public int Morale;
    public int MaxMorale;
    public int Soldiers;
    public int MaxSoldiers;
    public int Attack;
    public float AttackBuff;
    public int Defense;
    public float DefenseBuff;
    public int Occupy;
    public int FundCost;
    public float FundBuffPercent;
    public int ResourceCost;
    public float ResourceBuffPercent;
    public ForceType ForceType;
    public CountryData OwnerCountry;
    public CultureData Culture;
    public CommanderData Commander;
    public float MoveSpeed;
    public string ForceInfo;

    public void ResetBuff()
    {
        AttackBuff = 0;
        DefenseBuff = 0;
        FundBuffPercent = 0;
        ResourceBuffPercent = 0;
    }

    public int GetFinalFundCost()
    {
        if (FundBuffPercent != 0)
        {
            return (int)(FundCost * (1.0f + FundBuffPercent));
        }

        return FundCost;
    }

    public int GetFinalResourceCost()
    {
        if (ResourceBuffPercent != 0)
        {
            return (int)(ResourceCost * (1.0f + ResourceBuffPercent));
        }

        return ResourceCost;
    }
}

public struct BuffData
{
    /// <summary>
    /// 効果内容
    /// </summary>
    public string valueInfo;
    /// <summary>
    /// 効果対象兵科
    /// </summary>
    public ForceType buffTarget;
    /// <summary>
    /// 効果内容
    /// </summary>
    public BuffType type;
    /// <summary>
    /// 実数値
    /// </summary>
    public int value;
    /// <summary>
    /// 率
    /// </summary>
    public float percent;
}

public struct BattleLog
{
    public Dictionary<TimeType, int> time;
    public int takenDamage;
    public int damage;
    public (int, int) dice01;
    public (int, int) dice02;
    public CommanderData commander;
}

public enum ForceAction
{
    Idle,
    Move,
    Attack,
    Defend,
}

public class Force
{
    public string ForcesName { get; private set; }
    public int Morale { get; private set; }
    public int MaxMorale { get; private set; }
    public int Soldiers { get; private set; }
    public int MaxSoldiers { get; private set; }
    public int AttackPower { get; private set; }
    public int DefensePower { get; private set; }
    public int OccupingPower { get; private set; }
    public int FundCost { get; private set; }
    public int ResourceCost { get; private set; }
    public ForceType ForceType { get; private set; }
    public CountryData OwnerCountry { get; private set; }
    public float MoveSpeed { get; private set; } = 1;
    public ForceDataUI LinkedUI { get; private set; } = null;
    public CommanderData Commander { get; private set; } = null;
    public CultureData SoldiersCulture { get; private set; }

    /// <summary>
    /// 所属している軍団
    /// </summary>
    public ForceGroup BelongGroup { get; private set; }

    /// <summary>
    /// 現在攻撃を行っているステートのID
    /// </summary>
    public State CurrentTargetState { get; private set; }

    /// <summary>
    /// 現在駐屯を行っているステートのID
    /// </summary>
    public State CurrentGuarrisonState { get; private set; }

    /// <summary>
    /// 戦闘ログ(48時間分)
    /// </summary>
    public List<BattleLog> BattleLogList { get; private set; } = new List<BattleLog>();

    public void SetForceData(ForceData data)
    {
        ForcesName = data.ForcesName;
        Morale = data.Morale;
        MaxMorale = data.MaxMorale;
        Soldiers = data.Soldiers;
        MaxSoldiers = data.MaxSoldiers;
        AttackPower = data.Attack;
        DefensePower = data.Defense;
        OccupingPower = data.Occupy;
        FundCost = data.FundCost;
        ResourceCost = data.ResourceCost;
        ForceType = data.ForceType;
        OwnerCountry = data.OwnerCountry;
        MoveSpeed = data.MoveSpeed;
        SoldiersCulture = data.Culture;
    }

    public void ChangeForceName(string name)
    {
        ForcesName = name;
    }

    public void SetTargetState(State state)
    {
        CurrentTargetState = state;
    }

    public void SetGuarrisonState(State state)
    {
        CurrentGuarrisonState = state;
    }

    public void SetLinkedUI(ForceDataUI ui)
    {
        LinkedUI = ui;
    }

    /// <summary>
    /// 所属している大軍団をセット
    /// </summary>
    /// <param name="force"></param>
    public void SetBelongGroup(ForceGroup force)
    {
        BelongGroup = force;
    }

    /// <summary>
    /// 侵攻を行う際に呼ばれるメソッド
    /// </summary>
    public void Conquest()
    {
        var targetCountry = CurrentTargetState.OwnedCountry;

        DamagedMorale(1);

        if (targetCountry != null)    //ターゲットのステートがどこかの勢力に所有されていれば
        {
            var frontEnemy = IsEnemyAttackingThisForcePlace(targetCountry);     //目の前にいる敵

            if (frontEnemy != null)                                             //目の前に敵がいる(この軍団がいるステートを敵が攻撃中)
            {
                CalculateBattle(BattleType.Encounter, frontEnemy);              //遭遇戦によるダメージ処理
                return;
            }

            if (CurrentTargetState == null)                                     //なぜかこのタイミングでCurrentTargetStateがnullになることがあるため一旦nullチェック
            {
                return;
            }
        }

        //==========ここ以下の処理は敵と戦争が起こらずに、占領だけが行われているときに通る=========

        if (CurrentTargetState.OccupiedCountry == OwnerCountry)         //自勢力によって占領が行われている
        {
            CurrentTargetState.Occupied(AttackPower, OwnerCountry, BelongGroup);     //ターゲットのステートで侵略されているメソッドを呼ぶ
        }
        else if (CurrentTargetState.OccupiedCountry == null)            //ステートが何処の占領も受けていない
        {
            CurrentTargetState.Occupied(AttackPower, OwnerCountry, BelongGroup);     //ターゲットのステートで侵略されているメソッドを呼ぶ
        }
        else    //どこか別の勢力によってターゲットのステートが狙われている場合
        {
            BelongGroup.Retreat();  //撤退を行う
        }
    }

    /// <summary>
    /// この軍団が攻撃中のステートにいる敵軍団がこの軍団のいるステートに向かって攻撃してきているか、いるならば軍団を返す
    /// </summary>
    /// <returns></returns>
    public Force IsEnemyAttackingThisForcePlace(CountryData enemyCountry)
    {
        var thisForcePlaceStateList = OwnerCountry.GetForceGroupAttackingBase(CurrentTargetState);  //この軍団がいるステート(跨いでいる場合は複数)

        if (thisForcePlaceStateList == null)
        {
            return null;
        }

        var enemyAttackingStateList = enemyCountry.AttackingForceGroupDict;                    //敵勢力が攻撃中のステート

        if (enemyCountry == OwnerCountry)                                   //もし、味方のステートを攻撃してしまって居たら
        {
            FieldManager.Instance.SetForceOnState(CurrentTargetState, this);//そのステートに駐屯させる
            return null;
        }

        foreach (var enemyAttackingState in enemyAttackingStateList.ToArray())
        {
            if (thisForcePlaceStateList.Contains(enemyAttackingState.Key))
            {
                return enemyAttackingState.Value.GetListHead();    //もし、敵が攻撃中のステートにこの軍団がいるステートが含まれていればその大軍団の先頭を返す
            }
        }

        return null;            //敵は攻撃をしていないorこの軍団がいるステートに対して攻撃をしていない
    }

    /// <summary>
    /// ダメージ計算(戦闘の種類によってダメージ計算方法を変更)
    /// </summary>
    /// <param name="type"></param>
    public void CalculateBattle(BattleType type, Force enemyForce)
    {
        int attackerAttackDiceBuff = GetDiceBuff(this, BuffType.AttackDice);            //攻撃側攻撃ダイスへのバフ量
        int attackerDefenseDiceBuff = GetDiceBuff(this, BuffType.DefenseDice);           //攻撃側防御ダイスへのバフ量
        int difenderAttackDiceBuff = GetDiceBuff(enemyForce, BuffType.AttackDice);     //防御側攻撃ダイスへのバフ量
        int difenderDefenseDiceBuff = GetDiceBuff(enemyForce, BuffType.DefenseDice);    //防御側防御ダイスへのバフ量

        int thisForceDice = Random.Range(Commander.Attack + attackerAttackDiceBuff, 10 + Commander.Attack + attackerAttackDiceBuff);    //こちらの部隊用の乱数
        int thisForceDefenceDice = Random.Range(Commander.Defense + attackerDefenseDiceBuff, 10 + Commander.Defense + attackerDefenseDiceBuff);   //敵部隊用の乱数
        int enemyForceDice = Random.Range(enemyForce.Commander.Attack + difenderAttackDiceBuff, 10 + enemyForce.Commander.Attack + difenderAttackDiceBuff);   //敵部隊用の乱数
        int enemyForceDefenceDice = Random.Range(enemyForce.Commander.Defense + difenderDefenseDiceBuff, 10 + enemyForce.Commander.Defense + difenderDefenseDiceBuff);   //敵部隊用の乱数
        float ownDamage = 0;
        float enemyDamage = 0;

        float ownSupportDamage = enemyForce.BelongGroup.CalculateSupportDamage();              //支援攻撃のダメージ量
        float enemySupportDamage = BelongGroup.CalculateSupportDamage(); //支援攻撃のダメージ量

        float thisSoldiersCorrection = 1.0f + BelongGroup.AllSoldier / 10000f;
        float enemySoldiersCorrection = 1.0f + enemyForce.BelongGroup.AllSoldier / 10000f;

        //この組み合わせの戦闘UIが作られて居なかったら
        if (!WorldUIManager.Instance.BattleUIDict.ContainsKey(new BattlePair() { PlayerForce = BelongGroup, EnemyForce = enemyForce.BelongGroup }) && OwnerCountry == BattleSystemManager.Instance.PlayerCountry) 
        {
            WorldUIManager.Instance.InstantiateBattleUI(BelongGroup, enemyForce.BelongGroup);   //生成する
        }
        else if (WorldUIManager.Instance.BattleUIDict.ContainsKey(new BattlePair() { PlayerForce = BelongGroup, EnemyForce = enemyForce.BelongGroup }))
        {
            if (enemySupportDamage != 0)
            {
                WorldUIManager.Instance.BattleUIDict[new BattlePair() { PlayerForce = BelongGroup, EnemyForce = enemyForce.BelongGroup }].SetActivePlayerSupportMark(true);
            }
            else
            {
                WorldUIManager.Instance.BattleUIDict[new BattlePair() { PlayerForce = BelongGroup, EnemyForce = enemyForce.BelongGroup }].SetActivePlayerSupportMark(false);
            }

            if (ownSupportDamage != 0)
            {
                WorldUIManager.Instance.BattleUIDict[new BattlePair() { PlayerForce = BelongGroup, EnemyForce = enemyForce.BelongGroup }].SetActiveEnemySupportMark(true);
            }
            else
            {
                WorldUIManager.Instance.BattleUIDict[new BattlePair() { PlayerForce = BelongGroup, EnemyForce = enemyForce.BelongGroup }].SetActiveEnemySupportMark(false);
            }
        }

        switch (type)
        {
            case BattleType.Encounter:  //遭遇戦(お互い攻撃中)

                ownDamage += enemyForce.AttackPower * enemyForceDice - DefensePower * thisForceDefenceDice;         //この軍団がくらうダメージ  攻撃側攻撃力×攻撃側ダイス - 防御側防御力×防御側ダイス
                enemyDamage += AttackPower * thisForceDice - enemyForce.DefensePower * enemyForceDefenceDice;       //敵軍団がくらうダメージ

                ownDamage *= enemySoldiersCorrection;   //軍量による補正値
                enemyDamage *= thisSoldiersCorrection;  //軍量による補正値

                ownDamage /= 5;
                enemyDamage /= 5;

                if (ownDamage < 0)
                {
                    ownDamage = 0;
                }

                if (enemyDamage < 0)
                {
                    enemyDamage = 0;
                }

                break;
            case BattleType.Offensive:  //攻略戦(この軍団が駐屯中の部隊に攻撃中)

                ownDamage += enemyForce.AttackPower * enemyForceDice - DefensePower * thisForceDefenceDice;         //この軍団がくらうダメージ
                enemyDamage += AttackPower * thisForceDice - enemyForce.DefensePower * enemyForceDefenceDice;       //敵軍団がくらうダメージ
                                                                                                                    
                ownDamage *= enemySoldiersCorrection;   //軍量による補正値
                enemyDamage *= thisSoldiersCorrection;  //軍量による補正値

                ownDamage /= 5;
                enemyDamage /= 5;

                if (ownDamage < 0)
                {
                    ownDamage = 0;
                }

                if (enemyDamage < 0)
                {
                    enemyDamage = 0;
                }

                break;
        }

        Damaged((int)ownDamage + (int)ownSupportDamage);
        enemyForce.Damaged((int)enemyDamage + (int)enemySupportDamage);

        AddBattleLog((int)ownDamage, (int)enemyDamage, (thisForceDice, thisForceDefenceDice), (enemyForceDice, enemyForceDefenceDice), Commander);
        enemyForce.AddBattleLog((int)enemyDamage, (int)ownDamage, (enemyForceDice, enemyForceDefenceDice), (thisForceDice, thisForceDefenceDice), enemyForce.Commander);


        //Debug.Log(ForcesName + "へ" + ownDamage +"ダメージ　　　　　" + enemyForce.ForcesName + "へ" + enemyDamage + "ダメージ");

        if (thisForceDice > enemyForceDice)
        {
            BelongGroup.AddBattleResult(BattleResult.Win);              //この部隊は勝利
            enemyForce.BelongGroup.AddBattleResult(BattleResult.Lose);  //相手部隊は敗北
        }
        else if (thisForceDice < enemyForceDice)
        {
            BelongGroup.AddBattleResult(BattleResult.Lose);             //この部隊は敗北
            enemyForce.BelongGroup.AddBattleResult(BattleResult.Win);   //相手部隊は勝利
        }
        else
        {
            BelongGroup.AddBattleResult(BattleResult.Draw);             //この部隊は引き分け
            enemyForce.BelongGroup.AddBattleResult(BattleResult.Draw);  //相手部隊は引き分け
        }

        BelongGroup.SetInBattle(true);
        enemyForce.BelongGroup.SetInBattle(true);
    }

    /// <summary>
    /// 軍団にダメージ(指定した値)
    /// </summary>
    /// <param name="damage"></param>
    public void Damaged(int damage)
    {
        Soldiers -= damage;

        if (Soldiers <= 0)
        {
            Debug.Log(OwnerCountry.CountryName + "の軍団が壊滅しました");

            BelongGroup.UpdateDatas();  //大軍団の情報更新

            BelongGroup.RemoveForce(this);

            if (Commander != null)
            {
                if (GameManager.Instance.BattleSystemMode == SystemMode.HardCore)
                {
                    Commander.Injure();
                    Commander.RemoveBelongForce();
                }
                else
                {
                    Commander.RemoveBelongForce();
                    OwnerCountry.CommanderList.Remove(Commander);
                }
            }
                
            OwnerCountry.ForceList.Remove(this);            //勢力のリストからも削除

            if (BattleSystemManager.Instance.MenuDict[MenuType.Forces] is ForcesMenu menu)
            {
                foreach (var list in menu.ForceUIList)
                {
                    if (list.ForceData == this) //もし軍団メニュー内にこの軍団を示すものがあれば
                    {
                        list.DeleteLink();
                    }
                }
            }
        }

        OwnerCountry.AddDeathCount(damage);
    }

    /// <summary>
    /// 軍団にダメージ(10パーセント)
    /// </summary>
    /// <param name="damage"></param>
    public void Damaged10Per()
    {
        var ui = WorldUIManager.Instance.GetWorldBattleUI(BelongGroup);

        if (ui != null)
        {
            if (ui.PlayerForceGroup == BelongGroup)
            {
                ui.AddPlayerDeathCount((int)((float)MaxSoldiers / (float)10));   //プレイヤーの死者数を追加
            }
            else if (ui.EnemyForceGroup == BelongGroup)
            {
                ui.AddEnemyDeathCount((int)((float)MaxSoldiers / (float)10));    //敵の死者数を追加
            }
        }

        Damaged((int)((float)MaxSoldiers / (float)10));

        if (Soldiers <= 0)
        {
            Debug.Log(OwnerCountry.CountryName + "の軍団が壊滅しました");

            BelongGroup.UpdateDatas();  //大軍団の情報更新

            BelongGroup.RemoveForce(this);
                
            OwnerCountry.ForceList.Remove(this);            //勢力のリストからも削除
        }
    }

    /// <summary>
    /// 軍団を回復(1/100)
    /// </summary>
    public void HealSoldier1Per()
    {
        var soldier1Percent = (int)((float)MaxSoldiers / 100.0f);

        if (Soldiers + soldier1Percent <= MaxSoldiers)
        {
            Soldiers += soldier1Percent;
            if (GameManager.Instance.BattleSystemMode == SystemMode.HardCore)
            {
                OwnerCountry.ChangeCulturePopulationValue(-soldier1Percent, SoldiersCulture.type);
            }
            
        }
        else
        {
            Soldiers = MaxSoldiers;
        }
    }

    /// <summary>
    /// 軍団の士気を消耗(値)
    /// </summary>
    public void DamagedMorale(int value)
    {
        Morale -= value;

        if (Morale < 0)
        {
            Morale = 0;
        }
    }

    /// <summary>
    /// 軍団の士気を回復(値)
    /// </summary>
    public void HealMorale(int value)
    {
        Morale += value;

        if (Morale > MaxMorale)
        {
            Morale = MaxMorale;
        }
    }

    /// <summary>
    /// ランダムな指揮官をセット
    /// </summary>
    public void SetCommander(CommanderData data)
    {
        var lateCom = Commander;    //前任の指揮官

        if (Commander != null)  //ヌルチェック
        {
            Commander.RemoveBelongForce();
        }

        if (data.BelongForce != null)   //選択した指揮官がどこかに所属していれば
        {
            var belongForce = data.BelongForce;

            belongForce.FireCommander();           //選択した指揮官をクビに
            belongForce.SetCommander(Commander);   //もともとこの軍団にいた指揮官を持ってきた軍団に任命
        }

        Commander = data;
        data.SetBelongForce(this);
    }

    /// <summary>
    /// 指揮官をクビにする
    /// </summary>
    public void FireCommander()
    {
        Commander.RemoveBelongForce();
        Commander = null;
    }

    /// <summary>
    /// 戦闘ログを作る
    /// </summary>
    public void AddBattleLog(int takenDamage, int damage, (int, int) dice01, (int, int) dice02, CommanderData commander)
    {
        var log = new BattleLog();

        log.time = FieldManager.Instance.FieldTime;
        log.takenDamage = takenDamage;
        log.damage = damage;
        log.dice01 = dice01;
        log.dice02 = dice02;
        log.commander = commander;

        Debug.Log("被ダメージ" + log.takenDamage + "与ダメ―ジ" + log.damage + "のログを作成");

        if (BattleLogList.Count >= 48)  //48時間分のリストがいっぱいだったら
        {
            BattleLogList.Remove(BattleLogList[0]);    //古いものから消す
        }

        BattleLogList.Add(log);
    }

    /// <summary>
    /// 攻撃側ダイスor防御側ダイスの合計バフ量を取得
    /// </summary>
    /// <param name="force"></param>
    /// <param name="type"></param>
    /// <returns></returns>
    public int GetDiceBuff(Force force, BuffType type)
    {
        int value = 0;

        if (force.Commander.OwnCharacteristic.buff.type == type)    //攻撃側指揮官の特性が攻撃ダイスバフなら
        {
            value += force.Commander.OwnCharacteristic.buff.value;  //ダイスの増減量を取得
        }

        if (force.Commander.OwnCulture.comBuff.type == type)        //攻撃側指揮官の民族特性が攻撃ダイスバフなら
        {
            value += force.Commander.OwnCulture.comBuff.value;      //ダイスの増減量を取得
        }

        if (force.SoldiersCulture.solBuff.type == type)    //攻撃側軍団の民族特性が攻撃ダイスバフなら
        {
            value += force.Commander.OwnCulture.solBuff.value;      //ダイスの増減量を取得
        }
        
        return value;
    }
}
