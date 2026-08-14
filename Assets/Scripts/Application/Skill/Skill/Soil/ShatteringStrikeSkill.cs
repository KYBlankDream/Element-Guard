using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
/// <summary>
/// ±ÀÁÑÖØ»÷
/// </summary>
public class ShatteringStrikeSkill : SkillBase
{
    Character thisChar;
    public ShatteringStrikeSkill(SkillInfo skillInfo) : base(skillInfo)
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

    public override void Self(Character thisChar)
    {
        base.Self(thisChar);

        this.thisChar = thisChar;

        //Ìí¼Ó¹¥»÷Ñ£ÔÎ¼¼ÄÜ
        SkillInfo skillInfo = DataMgr.Instance().GetSkillInfo("Ñ£ÔÎ");
        skillInfo.needElement = thisChar.Element.elementStatsList[0];
        StunSkill stunSkill = new StunSkill(skillInfo, skillInfo.valueList[0]);
        //thisChar.passivitySkillBaseElementDic.Add((3, stunSkill.skillInfo.needElement), stunSkill);

        MonoMgr.Instance().StartCoroutine(YieldTimeEnd());
    }

    IEnumerator YieldTimeEnd()
    {
        yield return new WaitForSeconds(skillInfo.duration);

        //ÒÆ³ýÑ£ÔÎ¼¼ÄÜ
        thisChar.passivitySkillBaseElementDic.Remove((3, E_ElementStats.ÍÁ));
    }
}
