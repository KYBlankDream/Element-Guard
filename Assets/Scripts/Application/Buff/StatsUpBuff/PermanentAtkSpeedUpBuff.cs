using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PermanentAtkSpeedUpBuff : Buff
{
    

    float addAtkSpeedUpperLimit;//增加的攻击速度上限
    float addAtkSpeedLowerUpperLimitTotalValue;//累计值
    public PermanentAtkSpeedUpBuff(float id) : base(id)
    {
        percentAndValue = buffInfo.buffChangeDic["CurrentAtkSpeed"];
    }

    /// <summary>
    /// 设置 提升值 和 增加的攻击速度上限
    /// </summary>
    public void SetAddAtkSpeedUpperLimit( float value,bool isPercent,bool isMaxOrCurrent ,float upperLimit)
    {
        percentAndValue.value = value;
        percentAndValue.isPercent = isPercent;
        percentAndValue.isMaxOrCurrent = isMaxOrCurrent;

        addAtkSpeedUpperLimit = upperLimit;
    }

    public override void OnAdd()
    {
        base.OnAdd();
        if(addAtkSpeedLowerUpperLimitTotalValue >= addAtkSpeedUpperLimit)
            return;

        addAtkSpeedLowerUpperLimitTotalValue += percentAndValue.value;
        create.ChangeAtkSpeed(percentAndValue.value, percentAndValue.isPercent, percentAndValue.isMaxOrCurrent);
    }

    
}
