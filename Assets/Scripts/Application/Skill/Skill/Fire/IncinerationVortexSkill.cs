using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
/// <summary>
/// ·Ù»¯äöÎÐ
/// </summary>
public class IncinerationVortexSkill : SkillBase
{
    public IncinerationVortexSkill(SkillInfo skillInfo) : base(skillInfo)
    {
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }

    protected override void SkillContent()
    {
        PoolMgr.Instance().OnEnter(Consts.Res_Skill + "·Ù»¯äöÎÐ", (o) =>
        {
            MouseFollowSkillRange mfsr = o.transform.GetComponent<MouseFollowSkillRange>();
            if(mfsr == null)
                mfsr = o.transform.AddComponent<MouseFollowSkillRange>();

            mfsr.SetSize(skillInfo.radius);
            mfsr.isRemoveThis = false;
            mfsr.SetSkill((isOn,pos) =>
            {
                if(isOn)
                {
                    o.transform.position = pos;

                    MonoMgr.Instance().DestroyObj(mfsr);
                    IncinerationVortex iv = o.GetComponent<IncinerationVortex>();

                    if(iv == null)
                        iv = o.AddComponent<IncinerationVortex>();
                    iv.InitInfo(skillInfo.radius, skillInfo.damageIntervalTime,skillInfo.duration, skillInfo.valueList[0], skillInfo.valueList[1], skillInfo.valueList[2],5);
                }
            });
        });
    }
}
