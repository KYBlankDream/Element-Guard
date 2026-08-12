using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// ÖÂÃüÖÆ²Ã
/// </summary>
public class LethalSanctionSkill : SkillBase
{
    public float overHpValue;
    public LethalSanctionSkill(SkillInfo skillInfo,float overHpValue) : base(skillInfo)
    {
        this.overHpValue = overHpValue;
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        foreach (Monster monster in targetList)
        {
            if (monster.CurrentHp >= monster.MaxHp * overHpValue)
                monster.ChangeHp(-(createrList.CurrentAtk * skillInfo.valueList[0]), false, false, false);
        }
    }

    protected override void SkillContent()
    {
        throw new System.NotImplementedException();
    }
}
