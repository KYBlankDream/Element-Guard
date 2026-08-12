using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddMpSecondSkill : SkillBase
{
    float timer;

    public AddMpSecondSkill(SkillInfo skillInfo) : base(skillInfo)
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

        timer += Time.deltaTime;

        if(timer >= skillInfo.damageIntervalTime)
        {
            LevelMgr.Instance().ChangeMp(skillInfo.valueList[0]);
            timer = 0;
        }
    }
}
