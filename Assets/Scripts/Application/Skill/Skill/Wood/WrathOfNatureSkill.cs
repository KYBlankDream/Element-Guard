using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// ×ÔÈ»Ö®Å­
/// </summary>
public class WrathOfNatureSkill : SkillBase
{
    
    public WrathOfNatureSkill(SkillInfo skillInfo) : base(skillInfo)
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
        WatermelonPitcher wp = (thisChar as WatermelonPitcher);
        wp.isLignification = true;
        wp.lignificationCount = skillInfo.valueList[0];
        wp.lignificationValue = skillInfo.valueList[1];
    }
}
