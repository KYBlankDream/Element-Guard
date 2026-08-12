using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 毁灭打击
/// </summary>
public class DestructionBlowSkill : SkillBase
{
    int atkTotalValue;//攻击次数累计值

    float addValue;//增幅的值
    public DestructionBlowSkill(SkillInfo skillInfo) : base(skillInfo)
    {
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        
    }

    protected override void SkillContent()
    {
        SkillRelease(Vector3.zero);
    }

    public override void Self(Character thisChar)
    {
        base.Self(thisChar);

        if (atkTotalValue == 0 && addValue != 0)
        {
            Debug.Log("离开");
            //减去伤害增幅，恢复增幅前数值
            thisChar.ChangeAtk(-addValue, false, false);
            thisChar.lvInfo.radiusAtkDamageUp = 0f;
        }

        if (atkTotalValue > skillInfo.damageIntervalTime)
        {
            Debug.Log("进入");
            //下一次伤害增幅
            atkTotalValue = -1;

            addValue = thisChar.CurrentAtk * skillInfo.valueList[0];

            thisChar.ChangeAtk(skillInfo.valueList[0], true, false);
            thisChar.lvInfo.radiusAtkDamageUp = 0.5f;
        }

        atkTotalValue++;
    }
}
