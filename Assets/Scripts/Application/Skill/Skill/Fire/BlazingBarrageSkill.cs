using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 烈焰连射,增加攻速和攻击力
/// </summary>
public class BlazingBarrageSkill : SkillBase
{
    TimeAtkSpeedUpBuff timeAtkSpeedUpBuff;
    TimeAtkUpBuff timeAtkUpBuff;

    public BlazingBarrageSkill(SkillInfo skillInfo) : base(skillInfo)
    {
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }

    protected override void SkillContent()
    {
        SkillRelease(Vector3.zero);
    }

    public override void Self(Character thisChar)
    {
        //timeAtkSpeedUpBuff = new TimeAtkSpeedUpBuff(skillInfo.buffIdList);
        timeAtkSpeedUpBuff.SetCreateTarget(thisChar, thisChar);
        timeAtkSpeedUpBuff.SetPercentAndValue(skillInfo.valueList[0], false, false);
        timeAtkSpeedUpBuff.SetDuration(skillInfo.duration);

        timeAtkUpBuff = new TimeAtkUpBuff(3);
        timeAtkUpBuff.SetCreateTarget(thisChar, thisChar);
        timeAtkUpBuff.SetPercentAndValue(skillInfo.valueList[1], false, false);
        timeAtkUpBuff.SetDuration(skillInfo.duration);

        BuffHandler buffHandler = thisChar.GetComponent<BuffHandler>();

        buffHandler.AddBuff(timeAtkSpeedUpBuff);
        buffHandler.AddBuff(timeAtkUpBuff);
    }
}
