using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
/// <summary>
/// 点石成金
/// </summary>
public class MidasTouchSkill : SkillBase
{
    ImmobilizeBuff immobilizeBuff;
    float conversionRate;//转换率

    public MidasTouchSkill(SkillInfo skillInfo,float conversionRate) : base(skillInfo)
    {
        this.conversionRate = conversionRate;
    }

    void NewImmobilizeBuff(Character target)
    {
        //immobilizeBuff = new ImmobilizeBuff(skillInfo.buffIdList);
        immobilizeBuff.SetCreateTarget(null, target);
        immobilizeBuff.SetDuration(skillInfo.duration);
        immobilizeBuff.conversionRate = conversionRate;
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }

    protected override void SkillContent()
    {
        PoolMgr.Instance().OnEnter(Consts.Res_Skill + "瞄准目标", (o) =>
        {
            CollimationUIController cuc = o.GetComponent<CollimationUIController>();

            cuc.SetAction((target) =>
            {
                SkillRelease(Vector3.zero,new List<Character>() { target});
            });
        });
    }

    public override void Targeted(List<Character> targetList)
    {
        base.Targeted(targetList);

        foreach (Character target in targetList)
        {
            BuffHandler buffHandler = target.GetComponent<BuffHandler>();

            if (buffHandler != null)
            {
                foreach (var item in buffHandler.buffList)
                {
                    if(item is ImmobilizeBuff)
                    {
                        buffHandler.AddBuff(item);
                    }
                }
            }

            NewImmobilizeBuff(target);
            buffHandler.AddBuff(immobilizeBuff);
            
        }
    }
}
