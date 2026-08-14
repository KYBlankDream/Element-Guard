using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class BurnSkill : SkillBase
{
    BurnBuff burnBuff;

    float addValue;
    float addDuration;

    public BurnSkill(SkillInfo skillInfo) : base(skillInfo)
    {
    }

    void NewBurnBuff()
    {
        //burnBuff = new BurnBuff(skillInfo.buffIdList);

        burnBuff.SetHpValue(skillInfo.valueList[0] + addValue, true, true);
        burnBuff.SetDuration(skillInfo.duration + addDuration);
    }

    /// <summary>
    /// 数值提升
    /// </summary>
    public void AddValueUp(float addValue)
    {
        this.addValue = addValue;
    }
    /// <summary>
    /// 持续时间提升
    /// </summary>
    /// <param name="addDuration"></param>
    public void AddDuration(float addDuration)
    {
        this.addDuration = addDuration;
    }

    protected override void HitContent(Character creater, List<Monster> targetList)
    {
        foreach (Character target in targetList)
        {
            BuffHandler buffHandler = target.buffHandler;

            foreach (Buff item in buffHandler.buffList)
            {
                if (item is BurnBuff)
                {
                    buffHandler.AddBuff(item);
                    return;
                }
            }

            NewBurnBuff();
            burnBuff.SetCreateTarget(creater, target);
            buffHandler.AddBuff(burnBuff);
        }
    }

    protected override void SkillContent()
    {
        throw new System.NotImplementedException();
    }
}
