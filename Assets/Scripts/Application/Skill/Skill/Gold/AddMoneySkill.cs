using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// À´²Æ£¬À´
/// </summary>
public class AddMoneySkill : SkillBase
{
    public AddMoneySkill(SkillInfo skillInfo) : base(skillInfo)
    {
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }

    protected override void SkillContent()
    {
        LevelMgr.Instance().ChangeMoney(skillInfo.valueList[0]);
    }
}
