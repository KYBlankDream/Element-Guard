using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 火焰印记持续时间增加
/// </summary>
public class FireMarkTimeUpSkill : SkillBase
{
    FireMarkSkill fireMarkSkill;
    public FireMarkTimeUpSkill(SkillInfo skillInfo) : base(skillInfo)
    {
        
    }

    public void SetFireMarkSkill(FireMarkSkill fireMarkSkill)
    {
        this.fireMarkSkill = fireMarkSkill;
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }

    protected override void SkillContent()
    {
        List<Monster> monsterList = MonsterMgr.Instance().GetMonsterList();

        foreach (var item in monsterList)
        {

            if (fireMarkSkill != null)
            {
                fireMarkSkill.AddMarkTime(skillInfo.valueList[0]);
            }
        }
    }
}
