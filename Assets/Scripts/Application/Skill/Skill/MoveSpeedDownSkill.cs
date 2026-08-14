using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveSpeedDownSkill : SkillBase
{
    TimeSlowDownBuff timeSlowDownBuff;

    public MoveSpeedDownSkill(SkillInfo skillInfo, float slowDownPenetration, bool isPercent, bool isMaxOrCurrent) : base(skillInfo)
    {
        //timeSlowDownBuff = new TimeSlowDownBuff(skillInfo.buffIdList);
        timeSlowDownBuff.SetPercentAndValue(slowDownPenetration,isPercent,isMaxOrCurrent);
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        
        foreach (var item in targetList)
        {
            timeSlowDownBuff.SetCreateTarget(createrList, item);
            item.buffHandler.AddBuff(timeSlowDownBuff);
        }
    }

    protected override void SkillContent()
    {
        throw new System.NotImplementedException();
    }

}
