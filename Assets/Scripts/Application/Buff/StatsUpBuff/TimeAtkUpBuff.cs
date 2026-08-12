using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeAtkUpBuff : Buff
{
    public TimeAtkUpBuff(float id) : base(id)
    {
        percentAndValue = buffInfo.buffChangeDic["CurrentAtk"];
    }

    public void SetPercentAndValue(float value,bool isPercent,bool isMaxOrCurrent)
    {
        percentAndValue.value = value;
        percentAndValue.isPercent = isPercent;
        percentAndValue.isMaxOrCurrent = isMaxOrCurrent;
    }

    public override void OnAdd()
    {
        base.OnAdd();

        create.ChangeAtk(percentAndValue.value, percentAndValue.isPercent, percentAndValue.isMaxOrCurrent);
    }

    public override void OnRemove()
    {
        base.OnRemove();
        create.ChangeAtk(-percentAndValue.value * currentTier, percentAndValue.isPercent, percentAndValue.isMaxOrCurrent);
    }
}
