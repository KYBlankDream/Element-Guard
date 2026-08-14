using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PermanentAtkSpeedUpSkill : SkillBase
{
    PermanentAtkSpeedUpBuff permanentAtkSpeedUpBuff;

    public PermanentAtkSpeedUpSkill(SkillInfo skillInfo) : base(skillInfo)
    {
        //permanentAtkSpeedUpBuff = new PermanentAtkSpeedUpBuff(skillInfo.buffIdList);
        permanentAtkSpeedUpBuff.SetAddAtkSpeedUpperLimit(skillInfo.valueList[0],false,false,2);
    }


    protected override void SkillContent()
    {
        SkillRelease(Vector3.zero);
    }

    public override void Self(Character thisChar)
    {
        base.Self(thisChar);

        permanentAtkSpeedUpBuff.SetCreateTarget(thisChar, thisChar);

        thisChar.buffHandler.AddBuff(permanentAtkSpeedUpBuff);
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }
}
