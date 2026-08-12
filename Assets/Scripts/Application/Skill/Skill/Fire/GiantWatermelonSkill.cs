using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GiantWatermelonSkill : SkillBase
{
    public GiantWatermelonSkill(SkillInfo skillInfo) : base(skillInfo)
    {

    }


    protected override void SkillContent()
    {
        PoolMgr.Instance().OnEnter(Consts.Res_Skill + "技能范围", (obj) =>
        {
            MouseFollowSkillRange skillRadius = obj.GetComponent<MouseFollowSkillRange>();
            skillRadius.SetSize(skillInfo.radius);

            skillRadius.SetSkill((isOn, mousePos) =>
            {
                if (isOn)
                {
                    //技能释放
                    SkillRelease(mousePos + Vector3.up * 6);
                }
            });
        });
    }
    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
    }

}
