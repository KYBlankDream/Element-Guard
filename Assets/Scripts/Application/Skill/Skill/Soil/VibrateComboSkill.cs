using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Õðµ´Á¬»÷
/// </summary>
public class VibrateComboSkill : SkillBase
{
    public VibrateComboSkill(SkillInfo skillInfo) : base(skillInfo)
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

        //Ìí¼Ó¹¥»÷Ñ£ÔÎ¼¼ÄÜ
        SkillInfo skill = DataMgr.Instance().GetSkillInfo("Ñ£ÔÎ");
        skill.needElement = thisChar.Element.elementStatsList[0];
        StunSkill stunSkill = new StunSkill(skill, (int)skillInfo.valueList[0], () =>
        {
            //ÒÆ³ýÑ£ÔÎ¼¼ÄÜ
            thisChar.passivitySkillBaseElementDic.Remove((3, E_ElementStats.ÍÁ));
        },2);
        //thisChar.passivitySkillBaseElementDic.Add((3, stunSkill.skillInfo.needElement), stunSkill);
    }
}
