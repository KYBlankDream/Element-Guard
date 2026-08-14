using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 穿岩怒袭
/// </summary>
public class PiercingTremorSkill : SkillBase
{
    int atkNumber;//攻击次数
    int needAtkNumber;//需要攻击次数
    Character thisChar;
    float blastRadius;
    float blastDamage;

    public PiercingTremorSkill(SkillInfo skillInfo,int needAtkNumber,float blastRadius, float blastDamage) : base(skillInfo)
    {
        this.needAtkNumber = needAtkNumber;
        this.blastRadius = blastRadius;
        this.blastDamage = blastDamage;
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        atkNumber++;
        if (atkNumber == needAtkNumber)
        {
            this.thisChar = createrList;
            this.thisChar.ChangeAtkType(E_AtkWallAttackType.Penetration);
            Debug.Log(thisChar.AtkType);

            SkillInfo skill = DataMgr.Instance().GetSkillInfo("添加爆炸标记");
            BlastMarkSkill blastMaskSkill = new BlastMarkSkill(skill, skillInfo.duration, blastRadius, blastDamage);
            //thisChar.passivitySkillBaseDic.Add(0, blastMaskSkill);

            MonoMgr.Instance().StartCoroutine(YieldTimeEnd());
        }
    }

    protected override void SkillContent()
    {
    }


    IEnumerator YieldTimeEnd()
    {
        yield return new WaitForSeconds(skillInfo.duration);

        atkNumber = 0;

        thisChar.ChangeAtkType(E_AtkWallAttackType.Penetration,false);
        thisChar.passivitySkillBaseDic.Remove(0);

        Debug.Log(thisChar.AtkType);
    }
}
