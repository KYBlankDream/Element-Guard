using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PermanentAtkUpBuff : Buff
{
    float addAtkUpperLimit;//增加的攻击力上限
    float addAtkLowerUpperLimitTotalValue;//累计值
    public PermanentAtkUpBuff(float id) : base(id)
    {
        percentAndValue = buffInfo.buffChangeDic["CurrentAtk"];
    }

    /// <summary>
    /// 设置 提升值 和 增加的攻击力上限
    /// </summary>
    public void SetAddAtkSpeedUpperLimit(float value, bool isPercent, bool isMaxOrCurrent, float upperLimit)
    {
        percentAndValue.value = value;
        percentAndValue.isPercent = isPercent;
        percentAndValue.isMaxOrCurrent = isMaxOrCurrent;

        addAtkUpperLimit = upperLimit;
    }

    public override void OnAdd()
    {
        base.OnAdd();
        if (addAtkLowerUpperLimitTotalValue >= addAtkUpperLimit)
            return;

        addAtkLowerUpperLimitTotalValue += percentAndValue.value;
        create.ChangeAtk(percentAndValue.value, percentAndValue.isPercent, percentAndValue.isMaxOrCurrent);
    }
}
