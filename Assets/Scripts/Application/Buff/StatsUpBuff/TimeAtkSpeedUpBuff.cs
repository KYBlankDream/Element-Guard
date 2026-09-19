using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeAtkSpeedUpBuff : Buff
{
    public int pier;//叠加了多少层
    public float addValue;//增加了多少数值
    public TimeAtkSpeedUpBuff(float id) : base(id)
    {
        percentAndValue = buffInfo.buffChangeDic["CurrentAtkSpeed"];
    }

    public void SetPercentAndValue(float value,bool isPercent,bool isMaxOrCurrent)
    {
        percentAndValue.value = value;
        Debug.Log("百分比值："+percentAndValue.value);
        percentAndValue.isPercent = isPercent;
        percentAndValue.isMaxOrCurrent = isMaxOrCurrent;
    }


    public override void OnUpdate()
    {
        Debug.Log("触发");
        //if (pier >= buffInfo.maxTier)
        //    return;
        //float value = create.ChangeAtkSpeed(percentAndValue.value, percentAndValue.isPercent, percentAndValue.isMaxOrCurrent);
        //Debug.Log("百分比增加的值:" + percentAndValue.value+"==="+ buffInfo.buffChangeDic["CurrentAtkSpeed"].value);
        //addValue += value;//增加的值
        //pier++;
    }

    public override void OnRemove()
    {
        create.ChangeAtkSpeed( -addValue,false,false);
        pier = 0;
        addValue = 0;
    }

    public void RefreshSkillLevel(float value,bool isPercent,bool isMaxOrCurrent,float intervalTime,int maxTier)
    {
        // 记录当前已经叠加的层数
        int currentTier = pier;

        // 先撤销旧等级已经产生的效果
        if (create != null && addValue != 0)
        {
            create.ChangeAtkSpeed(-addValue,false,false);
        }

        // 清除旧等级累计值
        addValue = 0;

        // 更新成新等级的数值
        percentAndValue.value = value;
        percentAndValue.isPercent = isPercent;
        percentAndValue.isMaxOrCurrent = isMaxOrCurrent;

        SetIntervalTime(intervalTime);

        // 保留原来的层数
        pier = currentTier;

        // 按照新等级重新计算已有层数
        for (int i = 0; i < pier; i++)
        {
            float add = create.ChangeAtkSpeed(
                percentAndValue.value,
                percentAndValue.isPercent,
                percentAndValue.isMaxOrCurrent
            );

            addValue += add;
        }
    }

}
