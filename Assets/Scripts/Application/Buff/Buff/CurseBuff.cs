using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// ◊Á÷‰Buff
/// </summary>
public class CurseBuff : Buff
{
    public CurseBuff(int id) : base(id)
    {
        percentAndValue = buffInfo.buffChangeDic["DamageBoostReduction"];
    }

    public override void OnAdd()
    {
        
    }

    public override void OnUpdate()
    {

    }

    public override void OnRemove()
    {
        
    }
}
