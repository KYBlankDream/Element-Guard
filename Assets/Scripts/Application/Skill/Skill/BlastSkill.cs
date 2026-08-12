using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// ±¬Õ¨
/// </summary>
public class BlastSkill : SkillBase
{
    public BlastSkill(SkillInfo skillInfo) : base(skillInfo)
    {
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        foreach (var item in targetList)
        {
            FireMark fm = item.GetComponent<FireMark>();
            if (fm != null)
            {
                Debug.Log("»ðÑæ±ê¼Ç±¬Õ¨");
                fm.Blast();
            }

            BlastMark bm = item.GetComponent<BlastMark>();
            if (bm != null)
            {
                Debug.Log("±¬Õ¨±ê¼Ç±¬Õ¨");
                bm.Blast();
            }
        }
    }

    protected override void SkillContent()
    {
        throw new System.NotImplementedException();
    }
}
