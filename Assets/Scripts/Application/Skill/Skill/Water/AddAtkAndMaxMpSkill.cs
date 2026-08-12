using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 添加攻击力和最大蓝量
/// </summary>
public class AddAtkAndMaxMpSkill : SkillBase
{
    float addAtk;
    int addMaxMp;
    public AddAtkAndMaxMpSkill(SkillInfo skillInfo,float addAtk, int addMaxMp) : base(skillInfo)
    {
        this.addAtk = addAtk;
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
        thisChar.ChangeAtk(addAtk,false,false);
        LevelMgr.Instance().ChangeMaxMp(addMaxMp);
    }
}
