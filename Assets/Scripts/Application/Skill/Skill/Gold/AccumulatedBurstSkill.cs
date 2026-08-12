using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 累计爆发,每累积掉落Num金币，下一次西瓜范围扩大50%，并额外掉落Num金币。
/// </summary>
public class AccumulatedBurstSkill : SkillBase
{
    public AccumulatedBurstSkill(SkillInfo skillInfo) : base(skillInfo)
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
