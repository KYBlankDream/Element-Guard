using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StealMoneyUpSkill : SkillBase
{
    StealMoneySkill stealMoneySkill;
    float addMoney;
    public StealMoneyUpSkill(SkillInfo skillInfo, StealMoneySkill stealMoneySkill,float addMoney) : base(skillInfo)
    {
        this.stealMoneySkill = stealMoneySkill;
        this.addMoney = addMoney;
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }

    protected override void SkillContent()
    {
        stealMoneySkill.AddMoney(addMoney);
    }

}
