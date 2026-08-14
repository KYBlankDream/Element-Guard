using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PermanentAtkUpSkill : SkillBase
{
    PermanentAtkUpBuff permanentAtkUpBuff;

    public PermanentAtkUpSkill(SkillInfo skillInfo) : base(skillInfo)
    {
        //permanentAtkUpBuff = new PermanentAtkUpBuff(skillInfo.buffIdList);
        permanentAtkUpBuff.SetAddAtkSpeedUpperLimit(skillInfo.valueList[0], false, false,2);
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

        permanentAtkUpBuff.SetCreateTarget(thisChar, thisChar);

        thisChar.buffHandler.AddBuff(permanentAtkUpBuff);
    }
}
