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

    /// <summary>
    /// 刷新当前等级的普通技能和元素技能配置。
    /// </summary>
    public void RefreshSkill(Character character, int level)
    {
        if (character == null || character.itemInfo == null)
            return;

        List<SkillBase> skills = character.GetSkill(level);
        List<LvSkillInfo> levelSkillInfos = new List<LvSkillInfo>();
        List<LvSkillInfo> activeSkillInfos =
            character.itemInfo.GetSkillInfo(level, true);
        List<LvSkillInfo> passiveSkillInfos =
            character.itemInfo.GetSkillInfo(level, false);

        if (activeSkillInfos != null)
            levelSkillInfos.AddRange(activeSkillInfos);
        if (passiveSkillInfos != null)
            levelSkillInfos.AddRange(passiveSkillInfos);

        if (character.Element != null &&
            character.Element.elementStatsList != null &&
            character.Element.elementStatsList.Count > 0)
        {
            E_ElementStats elementStats = character.Element.elementStatsList[0];
            List<LvSkillInfo> activeElementSkillInfos =
                character.itemInfo.GetElementSkillInfo(elementStats, level, true);
            List<LvSkillInfo> passiveElementSkillInfos =
                character.itemInfo.GetElementSkillInfo(elementStats, level, false);

            if (activeElementSkillInfos != null)
                levelSkillInfos.AddRange(activeElementSkillInfos);
            if (passiveElementSkillInfos != null)
                levelSkillInfos.AddRange(passiveElementSkillInfos);
        }

        foreach (SkillBase skill in skills)
        {
            if (skill == null || skill.skillInfo == null)
                continue;

            LvSkillInfo levelInfo = levelSkillInfos.Find(info =>
                info != null && info.skillInfo != null &&
                info.skillInfo.id == skill.skillInfo.id &&
                info.skillInfo.needElement == skill.skillInfo.needElement &&
                info.skillInfo.runtimeSkillClassNameList != null &&
                info.skillInfo.runtimeSkillClassNameList.Contains(skill.GetType().Name));

            if (levelInfo == null)
                continue;

            skill.SetLvSkillInfo(levelInfo);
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
