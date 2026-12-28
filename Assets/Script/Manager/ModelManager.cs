using System.Collections.Generic;
using UnityEngine;


public enum TacEffectType
{
    Bomb,
    Morotov
}

public struct FrontLine
{
    public ForceGroup Force0, Force1;
}

public class ModelManager : SingletonManager<ModelManager>
{
    [Header("戦闘エフェクトのプレファブ")]
    [SerializeField] private BattleEffectPlayer m_BattleEffectPlayer;
    [Header("戦闘エフェクトの親")]
    [SerializeField] private Transform m_BattleEffectParent;

    [Header("戦術バトルエフェクト-----爆発-----")]
    [SerializeField] private Effect m_TacticsEffect_Bomb;
    [Header("戦術バトル内のエフェクトの親")]
    [SerializeField] private Transform m_TacticsEffectParent;

    /// <summary>
    /// 戦闘エフェクトを管理する辞書型
    /// </summary>
    public Dictionary<FrontLine, BattleEffectPlayer> BattleEffectDict { get; private set; } = new Dictionary<FrontLine, BattleEffectPlayer>();

    /// <summary>
    /// 駐屯モデル変更
    /// </summary>
    /// <param name="on"></param>
    public void ChangeGuarrisonModel(bool on, State target, ForceGroup force)
    {
        switch (on)
        {
            case true:  //駐屯モデルオン
                if (target.GuarrisonModel == null) //ステート状のモデルがいない場合
                {
                    GameObject model = Instantiate(BattleSystemManager.Instance.SoldierPrefab, target.MidModelPos, Quaternion.identity, transform); //モデル生成

                    target.SetGuarrisonModel(model);    

                    Animator anim = target.GuarrisonModel.GetComponentInChildren<Animator>();       //Animator取得
                    anim.Play(AddressableManager.Instance.AnimationAddress[AnimationType.Idle]);    //アイドル状態              //TODO:Animatorはややこしいので一旦スルー

                    WorldUIManager.Instance.InstantiateForceUI(force, model);   //モデル追従用のUIを生成
                }
                break;
            case false:  //駐屯モデルオフ
                if (target.GuarrisonModel != null) //ステート状のモデルがいる場合
                {
                    WorldUIManager.Instance.RemoveForceUI(force);   //UI削除
                    Destroy(target.GuarrisonModel);                 //モデル削除
                }
                break;
        }
    }

    /// <summary>
    /// 戦闘モデル変更
    /// </summary>
    /// <param name="on"></param>
    /// <param name="target">侵攻先のステート</param>
    /// <param name="country">モデルを持っている勢力</param>
    public void ChangeBattleModel(bool on, State target, CountryData country, ForceGroup force)
    {
        switch (on)
        {
            case true:  //攻撃モデルオン
                if (!country.BattleModelDict.ContainsKey(target)) break;
                if (country.BattleModelDict[target] == null) //ステート状のモデルがいない場合
                {
                    var borderMidPos = Vector3.zero;

                    var targetPos = target.MidModelPos;

                    var direction = Vector3.zero;

                    foreach (var prov in country.RelateStateDict[target]) //指定したステートの国境のプロヴィンスを取得
                    {
                        borderMidPos += prov.province.transform.position;
                    }

                    borderMidPos = borderMidPos / country.RelateStateDict[target].Count;  //平均値を取って国境の中央座標を取得

                    direction = targetPos - borderMidPos;   //侵攻モデルの位置とステートの中心地の差分ベクトル

                    GameObject model = Instantiate(BattleSystemManager.Instance.SoldierPrefab, borderMidPos, Quaternion.LookRotation(direction), transform); //モデル生成

                    country.SetBattleModel(model, target);

                    Animator anim = country.BattleModelDict[target].GetComponentInChildren<Animator>();     //Animator取得
                    anim.Play(AddressableManager.Instance.AnimationAddress[AnimationType.Fire]);    //アイドル状態              //TODO:Animatorはややこしいので一旦スルー

                    

                    WorldUIManager.Instance.InstantiateForceUI(force, model);   //モデル追従用のUIを生成
                }
                break;
            case false:  //攻撃モデルオフ
                if (!country.BattleModelDict.ContainsKey(target)) break;
                if (country.BattleModelDict[target] != null) //ステート状のモデルがいる場合
                {
                    WorldUIManager.Instance.RemoveForceUI(force);   //UI削除
                    Destroy(country.BattleModelDict[target]);       //モデル削除
                }
                break;
        }
    }

    /// <summary>
    /// 戦闘エフェクトを生成(エフェクト自体はプレイヤー関係なく出すため、大軍団の区別は数字で行う)
    /// </summary>
    public void InstantiateBattleEffect(ForceGroup force0, ForceGroup force1)
    {
        var effectPos = Vector3.zero;   //エフェクトの中央点
        var borderMidPos0 = Vector3.zero;   //一つ目の国境中央点
        var borderMidPos1 = Vector3　.zero;   //二つ目の国境中央点

        foreach (var prov in force0.BelongCountry.RelateStateDict[force0.AttackingState]) //攻撃中のステートの関連プロヴィンスを取得して中央値を取得(一つ目)
        {
            borderMidPos0 += prov.province.transform.position;
        }
        borderMidPos0 /= force0.BelongCountry.RelateStateDict[force0.AttackingState].Count;

        foreach (var prov in force1.BelongCountry.RelateStateDict[force1.AttackingState]) //攻撃中のステートの関連プロヴィンスを取得して中央値を取得(二つ目)
        {
            borderMidPos1 += prov.province.transform.position;
        }
        borderMidPos1 /= force1.BelongCountry.RelateStateDict[force1.AttackingState].Count;

        effectPos = (borderMidPos0 + borderMidPos1) / 2;    //国境の中央地点を計算


        var dir = borderMidPos1 - borderMidPos0;    //差分ベクトル

        var perpRight = new Vector3(dir.z, 0f, -dir.x); //直角方向のベクトルを取得

        float angle = Mathf.Atan2(perpRight.x, perpRight.z) * Mathf.Rad2Deg;    //ベクトルを角度に変換(弧度法)


        BattleEffectPlayer player = Instantiate(m_BattleEffectPlayer, effectPos, Quaternion.Euler(0f, angle ,0f), m_BattleEffectParent);    //エフェクト生成

        BattleEffectDict[new FrontLine() { Force0 = force0, Force1 = force1 }] = player;    //辞書型に追加
    }

    /// <summary>
    /// 戦闘エフェクト削除
    /// </summary>
    /// <param name="force"></param>
    public void RemoveBattleEffect(ForceGroup force)
    {
        foreach (var effect in BattleEffectDict)
        {
            if (effect.Key.Force0 == force || effect.Key.Force1 == force)
            {
                Destroy(effect.Value.gameObject);
                BattleEffectDict.Remove(effect.Key);
                return;
            }
        }
    }

    /// <summary>
    /// 戦術バトル用エフェクトを生成
    /// </summary>
    /// <param name="type"></param>
    public void InstantiateTacticsEffect(TacEffectType type, Vector3 pos)
    {
        Effect effect;

        switch (type)
        {
            case TacEffectType.Bomb:
                effect = Instantiate(m_TacticsEffect_Bomb, pos, Quaternion.identity, m_TacticsEffectParent);
                effect.SetTimer(1.0f);
                break;
            case TacEffectType.Morotov:

                break;
        }
    }
}
