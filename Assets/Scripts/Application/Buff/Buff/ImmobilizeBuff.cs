using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

/// <summary>
/// 定身Buff
/// </summary>
public class ImmobilizeBuff : Buff
{
    Monster monster;
    public float conversionRate;//转换率
    public ImmobilizeBuff(float id) : base(id)
    {
    }

    public override void OnAdd()
    {
        base.OnAdd();

        monster = target as Monster;
        monster.isImmobilize = true;
    }

    public override void OnRemove()
    {
        base.OnRemove();

        monster.ChangeHp(-(monster.hpLossStorage * conversionRate), false, false, false);
        monster.hpLossStorage = 0;
        monster.isImmobilize = false;
    }
}
