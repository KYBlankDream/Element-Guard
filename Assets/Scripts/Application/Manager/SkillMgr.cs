using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillMgr : Single<SkillMgr>
{
    public List<SkillInfo> skillInfoList = new List<SkillInfo>();
    SkillInfo skill;

    public SkillMgr()
    {
        skillInfoList = DataMgr.Instance().GetAllSkillInfo();
    }

    public void CastSkill(string skillName, Vector3 position)
    {
        skill = DataMgr.Instance().GetSkillInfo(skillName);

        switch (skill.skillEffectType)
        {
            case E_SkillEffectType.Targeted:
                // 对目标施放（如火球术）
                Targeted();
                break;
            case E_SkillEffectType.Area:
                // 在指定区域施放（如箭雨）
                Area(position);
                break;
            case E_SkillEffectType.Self:
                // 对自己释放（如回血）
                Self();
                break;
            case E_SkillEffectType.Directional:
                // 在方向上释放（如激光）
                Directional();
                break;
        }
    }

    public void RefreshSkill(Character character, int level)
    {
        var skills = character.GetSkill(level);

        foreach (var skill in skills)
        {
            Debug.Log(
            "刷新对象:"
            + skill.GetHashCode()
            + " value:"
            + (skill as TimeAtkSpeedUpSkill)
            .timeAtkSpeedUpBuff.percentAndValue.value);

            skill.Refresh();
        }
    }





    void Targeted()
    {

    }

    void Area(Vector3 position)
    {
        
    }

    void Self()
    {

    }

    void Directional()
    {

    }



}
