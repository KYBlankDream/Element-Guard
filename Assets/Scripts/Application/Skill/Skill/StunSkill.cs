using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
/// <summary>
/// 眩晕
/// </summary>
public class StunSkill : SkillBase
{
    StunBuff stunBuff;
    float duration;//持续时间
    int num;//次数
    int count;//总次数

    UnityAction action;
    public StunSkill(SkillInfo skillInfo, float buffDuration) : base(skillInfo)
    {
        this.duration = buffDuration;
    }
    public StunSkill(SkillInfo skillInfo, int count,UnityAction action,float buffDuration) : this(skillInfo,buffDuration)
    {
        this.count = count;
        this.action = action;
    }

    void NewStunBuff(Character createrList, Character monster)
    {
        //stunBuff = new StunBuff(skillInfo.buffIdList);
        stunBuff.SetCreateTarget(createrList, monster);
        stunBuff.SetDuration(duration);
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        num++;
        if (num > count)
        {
            action.Invoke();
        }

        foreach (Monster m in targetList)
        {
            BuffHandler buffHandler = m.GetComponent<BuffHandler>();

            foreach (var item in buffHandler.buffList)
            {
                if(item is StunBuff)
                {
                    buffHandler.AddBuff(item);
                    return;
                }
            }
            NewStunBuff(createrList,m);
            buffHandler.AddBuff(stunBuff);

        }

    }

    protected override void SkillContent()
    {
        throw new System.NotImplementedException();
    }
}
