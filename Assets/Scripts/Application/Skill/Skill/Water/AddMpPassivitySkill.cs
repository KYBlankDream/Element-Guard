using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddMpPassivitySkill : SkillBase
{
    public AddMpPassivitySkill(SkillInfo skillInfo,float mp) : base(skillInfo)
    {
        skillInfo.valueList[0] = mp;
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
