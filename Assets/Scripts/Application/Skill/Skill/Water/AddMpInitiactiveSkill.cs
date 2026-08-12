using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddMpInitivateSkill : SkillBase
{
    public AddMpInitivateSkill(SkillInfo skillInfo) : base(skillInfo)
    {
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }

    protected override void SkillContent()
    {
        LevelMgr.Instance().ChangeMp(skillInfo.valueList[0]);
    }
}
