using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TimeAtkSpeedUpSkill : SkillBase
{
    public TimeAtkSpeedUpBuff timeAtkSpeedUpBuff;

    public TimeAtkSpeedUpSkill(SkillInfo skillInfo,float atkSpeedUpValue,bool isPercent,bool isMaxOrCurrent,float intervalTime,float buffDuration,int maxTier) : base(skillInfo)
    {
        timeAtkSpeedUpBuff = new TimeAtkSpeedUpBuff(skillInfo.buffIdList[0]);
        timeAtkSpeedUpBuff.SetPercentAndValue(atkSpeedUpValue, isPercent, isMaxOrCurrent);
        timeAtkSpeedUpBuff.SetIntervalTime(intervalTime);
        timeAtkSpeedUpBuff.SetDuration(buffDuration);
        timeAtkSpeedUpBuff.buffInfo.maxTier = maxTier;

    }

    protected override void SkillContent()
    {
        SkillRelease(Vector3.zero);
    }

    public override void Self(Character thisChar)
    {
        base.Self(thisChar);

        timeAtkSpeedUpBuff.SetCreateTarget(thisChar, thisChar);

        thisChar.buffHandler.AddBuff(timeAtkSpeedUpBuff);
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }



    public override void Refresh()
    {
        //TimeAtkSpeedUpBuff buff = thisChar.buffHandler.FindBuff(skillInfo.buffIdList) as TimeAtkSpeedUpBuff;


        //if (buff != null)
        //{
        //    buff.RefreshSkillLevel(
        //        atkSpeedUpValue,
        //        isPercent,
        //        isMaxOrCurrent,
        //        intervalTime,
        //        maxTier
        //    );
        //}
    }

}
