using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BurnValueUpSkill : SkillBase
{
    BurnSkill burnSkill;
    float probability;
    public BurnValueUpSkill(SkillInfo skillInfo,BurnSkill burnSkill) : base(skillInfo)
    {
        if(burnSkill != null)
            this.burnSkill = burnSkill;
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        
    }

    protected override void SkillContent()
    {
        burnSkill.AddValueUp(skillInfo.valueList[0]);
        burnSkill.AddDuration(skillInfo.valueList[1]);

        if(burnSkill.skillInfo.isProbabilityTrigger)
            burnSkill.SetTriggerProbability(probability);
    }

    public void SetProbabilityUp(float probability)
    {
        this.probability = probability;
    }
}
