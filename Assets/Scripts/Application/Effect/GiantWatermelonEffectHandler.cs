using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GiantWatermelonEffectHandler : EffectHandler
{
    StunBuff stunBuff;

    private void Start()
    {
        isOverlap = true;
    }

    void NewStunBuff(Character create,Character monster)
    {
        stunBuff = new StunBuff(104);
        stunBuff.SetCreateTarget(create, monster);
        stunBuff.SetDuration(skillInfo.duration);
    }
    protected override void Effect()
    {
        monster.ChangeHp(-skillInfo.valueList[0], false, false, true);
        Debug.Log(monster.CurrentHp);

        BuffHandler buffHandler = monster.GetComponent<BuffHandler>();
        foreach (var item in buffHandler.buffList)
        {
            if(item is StunBuff)
            {
                buffHandler.AddBuff(item);
                return;
            }
        }
        NewStunBuff(null, monster);
        buffHandler.AddBuff(stunBuff);
    }
}
