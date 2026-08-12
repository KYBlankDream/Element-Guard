using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 添加攻击范围和最大蓝量
/// </summary>
public class AddAtkRadiusAndMaxMpSkill : SkillBase
{
    float addAtkRadius;
    int addMaxMp;
    public AddAtkRadiusAndMaxMpSkill(SkillInfo skillInfo, float addAtkRadius, int addMaxMp) : base(skillInfo)
    {
        this.addAtkRadius = addAtkRadius;
        this.addMaxMp = addMaxMp;
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }

    protected override void SkillContent()
    {
        SkillRelease(Vector3.zero);
    }

    public override void Self(Character thisChar)
    {
        base.Self(thisChar);
        thisChar.ChangeAtkRadius(addAtkRadius);
        LevelMgr.Instance().ChangeMaxMp(addMaxMp);
    }
}
