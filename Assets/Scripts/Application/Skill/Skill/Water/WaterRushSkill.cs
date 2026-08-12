using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Ë®Á÷³å»÷
/// </summary>
public class WaterRushSkill : SkillBase
{
    TimeSlowDownBuff timeSlowDownBuff;//¼õËÙBuff
    public WaterRushSkill(SkillInfo skillInfo) : base(skillInfo)
    {
    }

    void NewTimeSlowDownBuff(Character create,Character monster)
    {
        timeSlowDownBuff = new TimeSlowDownBuff(5);
        timeSlowDownBuff.SetCreateTarget(create, monster);
        timeSlowDownBuff.SetDuration(skillInfo.duration);
        timeSlowDownBuff.SetPercentAndValue(skillInfo.valueList[0], true, false);
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        foreach (var item in targetList)
        {
            BuffHandler buffHandler = item.GetComponent<BuffHandler>();

            foreach (var buff in buffHandler.buffList)
            {
                if(buff is TimeSlowDownBuff)
                {
                    buffHandler.AddBuff(buff);
                    return;
                }
            }

            NewTimeSlowDownBuff(createrList, item);
            buffHandler.AddBuff(timeSlowDownBuff);
        }
    }

    protected override void SkillContent()
    {
        throw new System.NotImplementedException();
    }
}
