using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class WatermelonMaskBuff : Buff
{
    public WatermelonMaskBuff(float id) : base(id)
    {
        percentAndValue = buffInfo.buffChangeDic["DamageBoostReduction"];
    }

    public void SetPercentOrValue(float value,bool isPercent,bool isMaxOrCurrent)
    {
        percentAndValue.value = value;
        percentAndValue.isPercent = isPercent;
        percentAndValue.isMaxOrCurrent = isMaxOrCurrent;
    }

    public override void OnAdd()
    {
        base.OnAdd();

        WatermelonMark watermelonMask = target.GetComponent<WatermelonMark>();
        if(watermelonMask == null) 
             target.AddComponent<WatermelonMark>();

        target.normalExtraDamage += percentAndValue.value;

    }

    
}
