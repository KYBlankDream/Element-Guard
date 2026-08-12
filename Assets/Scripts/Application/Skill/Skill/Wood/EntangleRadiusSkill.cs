using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// ²øÈÆ£¨·¶Î§£©
/// </summary>
public class EntangleRadiusSkill : SkillBase
{
    EntangleSkill entangleSkill;
    public EntangleRadiusSkill(SkillInfo skillInfo, EntangleSkill entangleSkill) : base(skillInfo)
    {
        this.entangleSkill = entangleSkill;
    }

    public void SetEntangleSkill(EntangleSkill entangleSkill)
    {
        this.entangleSkill = entangleSkill;
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }

    protected override void SkillContent()
    {
        if (entangleSkill != null)
        {
            entangleSkill.SetIsOne(false);
        }
        else
            Debug.LogError("²øÈÆ¼¼ÄÜÊÇ¿ÕµÄ");
    }
}
