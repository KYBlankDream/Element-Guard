using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// ´©¼×
/// </summary>
public class PiercingDefSkill : SkillBase
{
    float piercingDefPenetration;//´©¼×°Ù·Ö±È
    public PiercingDefSkill(SkillInfo skillInfo,float probability, float piercingDefPenetration) : base(skillInfo)
    {
        if(probability != 0)
        {
            skillInfo.isProbabilityTrigger = true;
            skillInfo.triggerProbability = probability;
        }
        this.piercingDefPenetration = piercingDefPenetration;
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

        thisChar.defPenetration = this.piercingDefPenetration;
    }
}
