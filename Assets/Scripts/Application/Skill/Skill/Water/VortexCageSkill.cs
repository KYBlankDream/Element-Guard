using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
/// <summary>
/// äöÎÐÀÎÁý
/// </summary>
public class VortexCageSkill : SkillBase
{
    public VortexCageSkill(SkillInfo skillInfo) : base(skillInfo)
    {
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }

    protected override void SkillContent()
    {
        PoolMgr.Instance().OnEnter(Consts.Res_Skill + "¾ÞÐÍäöÎÐ", (o) =>
        {
            MouseFollowSkillRange mfsr = o.GetComponent<MouseFollowSkillRange>();
            if (mfsr == null)
                mfsr = o.transform.AddComponent<MouseFollowSkillRange>();

            mfsr.SetSize(skillInfo.radius);
            mfsr.isRemoveThis = false;
            mfsr.SetSkill((isOn, pos) =>
            {
                if(isOn)
                {
                    o.transform.position = pos;

                    MonoMgr.Instance().DestroyObj(mfsr);
                    VortexCage vc = o.GetComponent<VortexCage>();

                    if (vc == null)
                        vc = o.AddComponent<VortexCage>();
                    vc.InitInfo(skillInfo.radius, skillInfo.damageIntervalTime, skillInfo.duration, skillInfo.valueList[0], skillInfo.valueList[1]);
                }
            });
        });
    }
}
