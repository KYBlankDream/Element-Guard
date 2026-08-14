using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TimeAtkSpeedUpSkill : SkillBase
{
    public TimeAtkSpeedUpBuff timeAtkSpeedUpBuff;

    private float atkSpeedUpValue;
    private bool isPercent;
    private bool isMaxOrCurrent;
    private float intervalTime;
    private int maxTier;

    public TimeAtkSpeedUpSkill(SkillInfo skillInfo,float atkSpeedUpValue, bool isPercent, bool isMaxOrCurrent, float intervalTime,float buffDuration,bool isInfinity,int maxTier) : base(skillInfo)
    {
        //timeAtkSpeedUpBuff = new TimeAtkSpeedUpBuff(skillInfo.buffIdList);
        timeAtkSpeedUpBuff.SetPercentAndValue(atkSpeedUpValue, isPercent, isMaxOrCurrent);
        timeAtkSpeedUpBuff.SetIntervalTime(intervalTime);
        timeAtkSpeedUpBuff.SetDuration(buffDuration);
        timeAtkSpeedUpBuff.buffInfo.maxTier = maxTier;

        this.atkSpeedUpValue = atkSpeedUpValue;
        this.isPercent = isPercent;
        this.isMaxOrCurrent = isMaxOrCurrent;
        this.intervalTime = intervalTime;
        this.maxTier = maxTier;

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
