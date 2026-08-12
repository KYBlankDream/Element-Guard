using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// —£‘ŒBuff
/// </summary>
public class StunBuff : Buff
{
    Monster monster;
    public StunBuff(float id) : base(id)
    {
    }

    public override void OnAdd()
    {
        base.OnAdd();

        if(target is Monster)
        {
            monster = (Monster)target;
        }
        monster.isStun = true;
    }

    public override void OnRemove()
    {
        base.OnRemove();

        monster.isStun = false;
    }
}
