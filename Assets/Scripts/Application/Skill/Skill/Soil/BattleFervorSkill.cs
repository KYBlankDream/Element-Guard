using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 战意激昂
/// </summary>
public class BattleFervorSkill : SkillBase
{
    float totalAddAtk;//总体增加攻击力
    float oneMonsterAddAtk;//一个怪物增加的攻击力

    int monsterCount;
    int newMonsterCount;
    public BattleFervorSkill(SkillInfo skillInfo, float oneMonsterAddAtkValue) : base(skillInfo)
    {
        this.oneMonsterAddAtk = oneMonsterAddAtkValue;
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }

    protected override void SkillContent()
    {
        SkillRelease(Vector3.zero);
    }

    public override void Self(Character thisChar)
    {
        base.Self(thisChar);
        AtkWall atkWall = (thisChar as AtkWall);

        newMonsterCount = atkWall.monsterList.Count;
        if(monsterCount != newMonsterCount)
        {
            //加入了怪物
            if(newMonsterCount > monsterCount)
            {
                totalAddAtk = oneMonsterAddAtk * (newMonsterCount - monsterCount);
                atkWall.ChangeAtk(totalAddAtk, false, false);
            }
            else
            {
                totalAddAtk = oneMonsterAddAtk * (newMonsterCount - monsterCount);
                atkWall.ChangeAtk(totalAddAtk, false, false);
            }

            monsterCount = newMonsterCount;
        }


    }
}
