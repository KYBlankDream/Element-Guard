using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ¾Ñ»÷
/// </summary>
public class SnipeSkill : SkillBase
{
    public SnipeSkill(SkillInfo skillInfo) : base(skillInfo)
    {
    }



    protected override void SkillContent()
    {
        PoolMgr.Instance().OnEnter(Consts.Res_Skill + "Ãé×¼Ä¿±ê", (obj) =>
        {
            CollimationUIController cuc = obj.GetComponent<CollimationUIController>();

            cuc.SetAction((monster) =>
            {
                SkillRelease(Vector3.zero,new List<Character>() { monster});
            });
        });
    }

    public override void Targeted(List<Character> targetList)
    {
        base.Targeted(targetList);

        foreach (var target in targetList)
        {
            target.ChangeHp(-skillInfo.valueList[0], true,true,true);
        }
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }
}
