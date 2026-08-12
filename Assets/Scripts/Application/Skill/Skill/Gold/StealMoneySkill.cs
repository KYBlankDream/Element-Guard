using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StealMoneySkill : SkillBase
{
    float money;
    
    public StealMoneySkill(SkillInfo skillInfo,float probability,float money) : base(skillInfo)
    {
        if (probability != 0)
            skillInfo.isProbabilityTrigger = true;
        skillInfo.triggerProbability = probability;
        this.money = money;
    }

    public void AddProbability(float probability)
    {
        skillInfo.triggerProbability += probability;
    }
    public void AddMoney(float money)
    {
        this.money += money;
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        //偷钱
        LevelMgr.Instance().ChangeMoney(money);
    }

    protected override void SkillContent()
    {
        throw new System.NotImplementedException();
    }
}
