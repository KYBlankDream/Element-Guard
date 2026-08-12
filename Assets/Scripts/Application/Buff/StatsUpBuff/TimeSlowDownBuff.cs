using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 减速Buff
/// </summary>
public class TimeSlowDownBuff : Buff
{
    float speedValue;
    bool isAlreadySlowDown;//是否已经减速
    public TimeSlowDownBuff(int id) : base(id)
    {
        percentAndValue = buffInfo.buffChangeDic["CurrentMoveSpeed"];
    }

    public void SetPercentAndValue(float value,bool isPercent,bool isMaxOrCurrent)
    {
        percentAndValue.value = value;
        percentAndValue.isPercent = isPercent;
        percentAndValue.isMaxOrCurrent = isMaxOrCurrent;
    }

    public override void OnAdd()
    {
        if (isAlreadySlowDown)
            return;
        speedValue = target.CurrentMoveSpeed * percentAndValue.value;
        isAlreadySlowDown = true;
        target.ChangeMoveSpeed(percentAndValue.value,percentAndValue.isPercent,percentAndValue.isMaxOrCurrent);
    }

    public override void OnRemove()
    {
        target.ChangeMoveSpeed(speedValue, false, percentAndValue.isMaxOrCurrent);
        isAlreadySlowDown = false;
    }
}
