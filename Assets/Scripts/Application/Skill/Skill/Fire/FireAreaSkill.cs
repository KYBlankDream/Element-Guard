using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 火焰区域技能
/// </summary>
public class FireAreaSkill : SkillBase
{

    public FireAreaSkill(SkillInfo skillInfo) : base(skillInfo)
    {
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        Vector3 pos = targetList[0].transform.position;

        //创建火焰区域
        PoolMgr.Instance().OnEnter(Consts.Res_Skill + "火焰区域", (o) =>
        {
            o.transform.position = pos + Vector3.up * 0.1f;

            SkillRangeAdvancedController srac = o.GetComponent<SkillRangeAdvancedController>();
            srac.radius = skillInfo.radius;

            FireArea fireArea = o.GetComponent<FireArea>();
            if(fireArea == null)
                fireArea = o.AddComponent<FireArea>();
            fireArea.InitInfo(skillInfo.radius, skillInfo.damageIntervalTime, skillInfo.duration, skillInfo.valueList[0]);
        });
    }

    protected override void SkillContent()
    {
        throw new System.NotImplementedException();
    }
}
