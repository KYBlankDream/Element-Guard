using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 破甲
/// </summary>
public class BreakDefSkill : SkillBase
{
    BreakDefBuff breakDefBuff;//破甲Buff
    float breakDef;//破甲的百分比
    public BreakDefSkill(SkillInfo skillInfo, float breakDef) : base(skillInfo)
    {
        this.breakDef = breakDef;
    }
    void NewBreakDefBuff(Character create,Character monster)
    {
        breakDefBuff.SetCreateTarget(create, monster);
        breakDefBuff.SetPercentAndValue(breakDef, true, true);
        breakDefBuff.SetDuration(skillInfo.duration);
    }
    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        Monster monster = targetList[0];

        BuffHandler buffHandler = monster.GetComponent<BuffHandler>();
        foreach (var item in buffHandler.buffList)
        {
            if(item is BreakDefBuff)
            {
                buffHandler.AddBuff(item);
                return;
            }
        }
        NewBreakDefBuff(createrList, monster);
        buffHandler.AddBuff(breakDefBuff);

    }

    protected override void SkillContent()
    {
        throw new System.NotImplementedException();
    }
}
