using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;

public enum EffectiveTarget
{
    None,
    Alies,
    Enemies
}

public class EffectiveRect : MonoBehaviour
{
    public TacticsFieldObject FieldObject {  get; private set; }

    public EffectiveTarget Target { get; private set; }

    /// <summary>
    /// ‰e‹¿”ÍˆÍ“à‚ÌŒR’c
    /// </summary>
    public List<TacticsForce> EffectingForceList {  get; private set; } = new List<TacticsForce>();

    private void Start()
    {
        FieldObject = GetComponentInParent<TacticsFieldObject>();
        Target = FieldObject.Target;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<TacticsForce>(out var tac))
        {
            switch (Target)
            {
                case EffectiveTarget.Alies:                     //‰e‹¿‚ğ—^‚¦‚é‚Ì‚ª–¡•û
                    if (tac.TacState == FieldObject.TacState)   //¨—Í‚ª“¯‚¶ = –¡•û
                    {
                        EffectingForceList.Add(tac);      //”ÍˆÍ“à‚ÌŒR’c‚ğƒŠƒXƒg‚É‰Á‚¦‚é
                    }
                    break;
                case EffectiveTarget.Enemies:                   //‰e‹¿‚ğ—^‚¦‚é‚Ì‚ª“G
                    if (tac.TacState != FieldObject.TacState)   //¨—Í‚ªˆá‚¤ = “G
                    {
                        EffectingForceList.Add(tac);      //”ÍˆÍ“à‚ÌŒR’c‚ğƒŠƒXƒg‚É‰Á‚¦‚é
                    }
                    break;
            }
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<TacticsForce>(out var tac))
        {
            if (EffectingForceList.Contains(tac))
            {
                EffectingForceList.Remove(tac);   //”ÍˆÍŠO‚ÌŒR’c‚ğƒŠƒXƒg‚©‚çŠO‚·
            }
        }
    }
}
