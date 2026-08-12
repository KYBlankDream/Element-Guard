using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 累加伤害技能
/// </summary>
public class CumulativeDamageSkill : SkillBase
{
    int tier;//当前层数
    int maxTier = 5;//最大层数
    float intervalTimer;//间隔时间计时器

    public CumulativeDamageSkill(SkillInfo skillInfo) : base(skillInfo)
    {
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }

    protected override void SkillContent()
    {
        SkillRelease(Vector3.zero);
    }

    public override void Self(Character thisChar)
    {
        base.Self(thisChar);

        if(thisChar is AtkWall)
        {
            if ((thisChar as AtkWall).atkTarget == null && tier > 0)
            {
                intervalTimer = 0;
                thisChar.ChangeAtk(-skillInfo.valueList[0] * tier, false, false);
                tier = 0;
                return;
            }

        }

        intervalTimer += Time.deltaTime;
        if (intervalTimer <= skillInfo.damageIntervalTime || tier >= maxTier)
            return;

        tier++;
        intervalTimer = 0;

        thisChar.ChangeAtk(skillInfo.valueList[0], false, false);
    }


}
