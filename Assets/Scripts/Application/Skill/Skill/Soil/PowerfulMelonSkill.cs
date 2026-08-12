using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Ç¿Á¦¹Ï
/// </summary>
public class PowerfulMelonSkill : SkillBase
{
    public PowerfulMelonSkill(SkillInfo skillInfo) : base(skillInfo)
    {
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

        (thisChar as WatermelonPitcher).isPowerfulMelon = true;
    }


}
