using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// ¸ß¶î´©¼×Öµ
/// </summary>
public class ReinforcePiercingDefSkill : SkillBase
{
    float piercingDefPenetration;
    public ReinforcePiercingDefSkill(SkillInfo skillInfo, float piercingDefPenetration) : base(skillInfo)
    {
        this.piercingDefPenetration = piercingDefPenetration;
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
        thisChar.defPenetration = this.piercingDefPenetration;
    }
}
