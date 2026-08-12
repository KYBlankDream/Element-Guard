using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 添加攻速和最大蓝量
/// </summary>
public class AddAtkSpeedAndMaxMpSkill : SkillBase
{
    float addAtkSpeed;
    int addMaxMp;
    public AddAtkSpeedAndMaxMpSkill(SkillInfo skillInfo, float addAtkSpeed, int addMaxMp) : base(skillInfo)
    {
        this.addAtkSpeed = addAtkSpeed;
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
        thisChar.ChangeAtkSpeed(addAtkSpeed, false, false);
        LevelMgr.Instance().ChangeMaxMp(addMaxMp);
    }
}
