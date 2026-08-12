using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 护盾额外伤害技能
/// </summary>
public class ShieldExtraDamageSkill : SkillBase
{
    public ShieldExtraDamageSkill(SkillInfo skillInfo) : base(skillInfo)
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

        thisChar.shieldExtraDamage = skillInfo.valueList[0];
    }
}
