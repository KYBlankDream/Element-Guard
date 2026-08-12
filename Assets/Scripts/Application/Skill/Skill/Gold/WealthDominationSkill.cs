using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 财富支配,每偷到Num金币（比如100/200/400/800/1600）除了矿物和怪物掉落的基础金币，其余的都包括，它的全属性将会提升
/// </summary>
public class WealthDominationSkill : SkillBase
{
    public WealthDominationSkill(SkillInfo skillInfo) : base(skillInfo)
    {
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }

    protected override void SkillContent()
    {
        throw new System.NotImplementedException();
    }
}
