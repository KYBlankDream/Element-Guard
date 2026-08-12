using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// ÆÆ¼×Buff
/// </summary>
public class BreakDefBuff : Buff
{
    float breakDefValue;
    public BreakDefBuff(float id) : base(id)
    {
        percentAndValue = buffInfo.buffChangeDic["CurrentDef"];
    }

    public void SetPercentAndValue(float value,bool isPercenet,bool isMaxOrCurrent)
    {
        percentAndValue.value = value;
        percentAndValue.isPercent = isPercenet;
        percentAndValue.isMaxOrCurrent = isMaxOrCurrent;
    }

    public override void OnAdd()
    {
        base.OnAdd();
        breakDefValue = target.CurrentDef * percentAndValue.value;
        target.ChangeDef(percentAndValue.value, percentAndValue.isPercent, percentAndValue.isMaxOrCurrent);
    }

    public override void OnRemove()
    {
        base.OnRemove();
        target.ChangeDef(breakDefValue, false, percentAndValue.isMaxOrCurrent);
    }
}
