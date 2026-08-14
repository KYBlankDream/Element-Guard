using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
/// <summary>
/// ²øÈÆ
/// </summary>
public class EntangleSkill : SkillBase
{
    EntangleBuff entangleBuff;
    float addTime;

    bool isOne;
    public EntangleSkill(SkillInfo skillInfo,float probability, bool isOne = false) : base(skillInfo)
    {
        if (probability != 0)
        {
            skillInfo.isProbabilityTrigger = true;
            skillInfo.triggerProbability = probability;
        }

        this.isOne = isOne;
    }

    void NewEntangleBuff(Character creater, Monster target)
    {
        //entangleBuff = new EntangleBuff(skillInfo.buffIdList);
        entangleBuff.SetCreateTarget(creater, target);
        entangleBuff.SetDuration(skillInfo.duration + addTime);
    }

    public void SetIsOne(bool isOne)
    {
        this.isOne=isOne;
    }

    public void AddTime(float addTime)
    {
        this.addTime = addTime;
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        if (isOne)
            CreateEntangle(createrList, targetList[0]);
        else
        {
            foreach (Monster target in targetList)
            {
                CreateEntangle(createrList, target);
            }
        }
    }

    protected override void SkillContent()
    {
        throw new System.NotImplementedException();
    }

    void CreateEntangle(Character creater,Monster target)
    {
        BuffHandler buffHandler = target.GetComponent<BuffHandler>();

        foreach (Buff item in buffHandler.buffList)
        {
            if (item is EntangleBuff)
            {
                buffHandler.AddBuff(item);
                return;
            }
        }
        NewEntangleBuff(creater, target);

        if (buffHandler != null)
        {
            buffHandler.AddBuff(entangleBuff);
        }
    }
}
