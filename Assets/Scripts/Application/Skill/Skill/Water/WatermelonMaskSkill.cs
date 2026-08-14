using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Î÷¹ÏÓ¡¼Ç
/// </summary>
public class WatermelonMaskSkill : SkillBase
{
    WatermelonMaskBuff watermelonMaskBuff;

    public WatermelonMaskSkill(SkillInfo skillInfo) : base(skillInfo)
    {
    }

    void NewWatermelonMaskBuff(Character create,Character target)
    {
        //watermelonMaskBuff = new WatermelonMaskBuff(skillInfo.buffIdList);
        watermelonMaskBuff.SetCreateTarget(create, target);
        watermelonMaskBuff.SetPercentOrValue(skillInfo.valueList[0], false, false);
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        foreach (var monster in targetList)
        {
            BuffHandler buffHandler = monster.GetComponent<BuffHandler>();

            foreach (var item in buffHandler.buffList)
            {
                if(item is WatermelonMaskBuff)
                {
                    buffHandler.AddBuff(item);
                    return;
                }
            }

            NewWatermelonMaskBuff(createrList, monster);
            buffHandler.AddBuff(watermelonMaskBuff);
        }
    }

    protected override void SkillContent()
    {
        throw new System.NotImplementedException();
    }
}
