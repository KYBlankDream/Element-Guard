using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PeashooterTwo : TimeAtkSpeedUpSkill
{
    public PeashooterTwo(SkillInfo skillInfo, float atkSpeedUpValue, bool isPercent, bool isMaxOrCurrent, float intervalTime, float buffDuration, bool isInfinity, int maxTier) : base(skillInfo, atkSpeedUpValue, isPercent, isMaxOrCurrent, intervalTime, buffDuration, isInfinity, maxTier)
    {
        timeAtkSpeedUpBuff = new TimeAtkSpeedUpBuff(skillInfo.buffIdList);
        timeAtkSpeedUpBuff.SetPercentAndValue(atkSpeedUpValue, isPercent, isMaxOrCurrent);
        timeAtkSpeedUpBuff.SetIntervalTime(intervalTime);
        timeAtkSpeedUpBuff.SetDuration(buffDuration);
        timeAtkSpeedUpBuff.buffInfo.maxTier = maxTier;
    }
}
