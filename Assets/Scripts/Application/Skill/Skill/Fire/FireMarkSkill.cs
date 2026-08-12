using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
/// <summary>
/// 火焰印记
/// </summary>
public class FireMarkSkill : SkillBase
{
    float duration;
    public FireMarkSkill(SkillInfo skillInfo) : base(skillInfo)
    {
        duration = skillInfo.duration;
    }

    public void AddMarkTime(float addDuration)
    {
        this.duration += addDuration;
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        
    }


    protected override void SkillContent()
    {
        PoolMgr.Instance().OnEnter(Consts.Res_Skill + "瞄准目标", (o) =>
        {
            CollimationUIController mfsr = o.GetComponent<CollimationUIController>();
            mfsr.SetAction((monster) =>
            {
                SkillRelease(Vector3.zero, new List<Character>() { monster });
            });
        });
    }

    public override void Targeted(List<Character> targetList)
    {
        base.Targeted(targetList);

        foreach (var item in targetList)
        {
            FireMark fm = item.GetComponent<FireMark>();
            if(fm == null)
                fm = item.AddComponent<FireMark>();

            fm.InitInfo(duration, skillInfo.radius, skillInfo.valueList[0]);
        }
    }
}
