using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 熔岩喷发
/// </summary>
public class LavaEruptionSkill : SkillBase
{
    List<Monster> monsterList = new List<Monster>();
    public LavaEruptionSkill(SkillInfo skillInfo) : base(skillInfo)
    {
       
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }

    protected override void SkillContent()
    {
        SkillRelease(Vector3.zero);
    }

    public override void Area(Vector3 position)
    {
        monsterList = MonsterMgr.Instance().GetMonsterList();

        foreach (Monster monster in monsterList)
        {
            BuffHandler buffHandler = monster.GetComponent<BuffHandler>();
            if(buffHandler == null)
            {
                Debug.LogError("没有buffHandler");
                continue;
            }
            //如果有燃烧buff
            if (buffHandler.IsHasSomeBuff(101))
            {
                BurnBuff buff = buffHandler.FindBuff(101) as BurnBuff;
                int frequency = buffHandler.GetBuffResidueExecuteFrequency(buff);

                float residueDamage = frequency * buff.targetDamage;
                float finalDamage = residueDamage * skillInfo.valueList[0];

                monster.ChangeHp(-finalDamage, false, false, false);
                buffHandler.ResetCurrentTime(buff);
            }
        }
    }
}
