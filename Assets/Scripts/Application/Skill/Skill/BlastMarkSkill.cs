using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
/// <summary>
/// 爆炸标记技能
/// </summary>
public class BlastMarkSkill : SkillBase
{
    float blastDuration;
    float blastRadius;
    float blastDamage;
    public BlastMarkSkill(SkillInfo skillInfo, float blastDuration,float blastRadius, float blastDamage) : base(skillInfo)
    {
        this.blastDuration = blastDuration;
        this.blastRadius = blastRadius;
        this.blastDamage = blastDamage;
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        foreach (Monster item in targetList)
        {
            BlastMark bm = item.GetComponent<BlastMark>();
            if (bm == null)
                bm = item.AddComponent<BlastMark>();

            bm.InitInfo(blastDuration, blastRadius, blastDamage);
        }
    }

    protected override void SkillContent()
    {
        throw new System.NotImplementedException();
    }
}
