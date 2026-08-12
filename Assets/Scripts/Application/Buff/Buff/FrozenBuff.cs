using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ∂≥Ω·Buff
/// </summary>
public class FrozenBuff : Buff
{
    public FrozenBuff(int id) : base(id)
    {
    }

    public override void OnAdd()
    {
        target.IsCanMove = false;
    }

    public override void OnUpdate()
    {

    }

    public override void OnRemove()
    {
        target.IsCanMove = true;
    }
}
