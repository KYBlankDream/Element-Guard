using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StealMoneyProbabilitySkill : SkillBase
{
    StealMoneySkill stealMoneySkill;
    float addProbability;//Ìí¼ÓµÄ¸ÅÂÊ
    public StealMoneyProbabilitySkill(SkillInfo skillInfo, StealMoneySkill stealMoneySkill,float addProbability) : base(skillInfo)
    {
        this.stealMoneySkill = stealMoneySkill;
        this.addProbability = addProbability;
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }

    protected override void SkillContent()
    {
        stealMoneySkill.AddProbability(addProbability);
    }

}
