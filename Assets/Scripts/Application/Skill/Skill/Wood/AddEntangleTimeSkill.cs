using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddEntangleTimeSkill : SkillBase
{
    EntangleSkill entangleSkill;
    float addTime;
    public AddEntangleTimeSkill(SkillInfo skillInfo,EntangleSkill entangleSkill, float addTime) : base(skillInfo)
    {
        this.addTime = addTime;
        this.entangleSkill = entangleSkill;
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }

    protected override void SkillContent()
    {
        entangleSkill.AddTime(addTime);
    }
}
