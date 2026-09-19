// ============================================================
// [v3 修改说明] SkillRuntimeFactory：根据 SkillInfo.runtimeSkillClassName 创建具体 SkillBase，并把 LvSkillInfo 传入具体技能。
// 修改位置请搜索“[v3修改]”。
// ============================================================

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 根据技能编辑器绑定的技能脚本，创建真正运行时使用的 SkillBase。
/// </summary>
public static class SkillRuntimeFactory
{
    // [v3修改] 所有道具技能统一从这里创建具体 SkillBase。

    public static List<SkillBase> CreateAll(
        LvSkillInfo lvSkillInfo,
        List<SkillBase> createdSkills = null)
    {
        List<SkillBase> resultList = new List<SkillBase>();

        if (lvSkillInfo == null || lvSkillInfo.skillInfo == null)
            return resultList;

        SkillInfo skillInfo = lvSkillInfo.skillInfo;

        List<string> classNameList =
            skillInfo.runtimeSkillClassNameList != null
                ? new List<string>(skillInfo.runtimeSkillClassNameList)
                : new List<string>();

        if (classNameList.Count == 0)
        {
            Debug.LogWarning(
                "技能没有绑定运行脚本：" +
                skillInfo.skillName +
                " ID:" +
                skillInfo.id
            );
            return resultList;
        }

        for (int i = 0; i < classNameList.Count; i++)
        {
            string className = classNameList[i];

            if (string.IsNullOrEmpty(className))
                continue;

            SkillBase skill = CreateSingle(
                lvSkillInfo,
                className,
                createdSkills
            );

            if (skill == null)
                continue;

            resultList.Add(skill);

            if (createdSkills != null)
                createdSkills.Add(skill);
        }

        return resultList;
    }



    public static SkillBase CreateSingle(
        LvSkillInfo lvSkillInfo,
        string runtimeSkillClassName,
        List<SkillBase> createdSkills = null)
    {
        if (lvSkillInfo == null || lvSkillInfo.skillInfo == null)
            return null;

        SkillInfo skillInfo = lvSkillInfo.skillInfo;

        if (string.IsNullOrEmpty(runtimeSkillClassName))
            return null;

        SkillBase result = null;


        // [v3修改] 根据技能编辑器绑定的脚本名称选择具体技能类型。
        switch (runtimeSkillClassName)
        {
            case "BlastMarkSkill":
                result = new BlastMarkSkill(
                    skillInfo,
                    skillInfo.duration,
                    GetValue(skillInfo, 0),
                    GetValue(skillInfo, 1)
                );
                break;

            case "BlastSkill": result = new BlastSkill(skillInfo); break;
            case "BlazingBarrageSkill": result = new BlazingBarrageSkill(skillInfo); break;
            case "BurnSkill": result = new BurnSkill(skillInfo); break;
            case "CumulativeDamageSkill": result = new CumulativeDamageSkill(skillInfo); break;
            case "DestructionBlowSkill": result = new DestructionBlowSkill(skillInfo); break;
            case "FireAreaSkill": result = new FireAreaSkill(skillInfo); break;
            case "FireMarkSkill": result = new FireMarkSkill(skillInfo); break;
            case "FireMarkTimeUpSkill": result = new FireMarkTimeUpSkill(skillInfo); break;
            case "GiantWatermelonSkill": result = new GiantWatermelonSkill(skillInfo); break;
            case "IncinerationVortexSkill": result = new IncinerationVortexSkill(skillInfo); break;
            case "LavaEruptionSkill": result = new LavaEruptionSkill(skillInfo); break;
            case "PermanentAtkUpSkill": result = new PermanentAtkUpSkill(skillInfo); break;
            case "SnipeSkill": result = new SnipeSkill(skillInfo); break;
            case "AccumulatedBurstSkill": result = new AccumulatedBurstSkill(skillInfo); break;
            case "AddMoneySkill": result = new AddMoneySkill(skillInfo); break;
            case "WealthDominationSkill": result = new WealthDominationSkill(skillInfo); break;
            case "PermanentAtkSpeedUpSkill": result = new PermanentAtkSpeedUpSkill(skillInfo); break;
            case "PowerfulMelonSkill": result = new PowerfulMelonSkill(skillInfo); break;
            case "ShatteringStrikeSkill": result = new ShatteringStrikeSkill(skillInfo); break;
            case "ShieldExtraDamageSkill": result = new ShieldExtraDamageSkill(skillInfo); break;
            case "VibrateComboSkill": result = new VibrateComboSkill(skillInfo); break;
            case "AddMpSecondSkill": result = new AddMpSecondSkill(skillInfo); break;
            case "TorrentPurificationSkill": result = new TorrentPurificationSkill(skillInfo); break;
            case "VortexCageSkill": result = new VortexCageSkill(skillInfo); break;
            case "WaterRushSkill": result = new WaterRushSkill(skillInfo); break;
            case "WatermelonMaskSkill": result = new WatermelonMaskSkill(skillInfo); break;
            case "EntangleAreaSkill": result = new EntangleAreaSkill(skillInfo); break;
            case "BreatOfDecaySkill": result = new BreatOfDecaySkill(skillInfo); break;
            case "WrathOfNatureSkill": result = new WrathOfNatureSkill(skillInfo); break;

            case "LethalSanctionSkill":
                result = new LethalSanctionSkill(
                    skillInfo,
                    GetValue(skillInfo, 0)
                );
                break;

            case "MidasTouchSkill":
                result = new MidasTouchSkill(
                    skillInfo,
                    GetValue(skillInfo, 0)
                );
                break;

            case "StealMoneySkill":
                result = new StealMoneySkill(
                    skillInfo,
                    skillInfo.triggerProbability,
                    GetValue(skillInfo, 0)
                );
                break;

            case "StealMoneyUpSkill":
                result = new StealMoneyUpSkill(
                    skillInfo,
                    FindSkill<StealMoneySkill>(createdSkills),
                    GetValue(skillInfo, 0)
                );
                break;

            case "StealMoneyProbabilitySkill":
                result = new StealMoneyProbabilitySkill(
                    skillInfo,
                    FindSkill<StealMoneySkill>(createdSkills),
                    GetValue(skillInfo, 0)
                );
                break;

            case "MoveSpeedDownSkill":
                result = new MoveSpeedDownSkill(
                    skillInfo,
                    GetValue(skillInfo, 0),
                    GetFirstBuffPercent(lvSkillInfo),
                    GetFirstBuffMaxOrCurrent(lvSkillInfo)
                );
                break;

            case "TimeAtkSpeedUpSkill":
                result = new TimeAtkSpeedUpSkill(
                    lvSkillInfo.skillInfo,
                    GetValue(skillInfo, 0),
                    GetFirstBuffPercent(lvSkillInfo),
                    GetFirstBuffMaxOrCurrent(lvSkillInfo),
                    skillInfo.damageIntervalTime,
                    skillInfo.duration,
                    GetFirstBuffConfig(lvSkillInfo).maxTier
                    );
                break;

            case "BattleFervorSkill":
                result = new BattleFervorSkill(
                    skillInfo,
                    GetValue(skillInfo, 0)
                );
                break;

            case "BreakDefSkill":
                result = new BreakDefSkill(
                    skillInfo,
                    GetValue(skillInfo, 0)
                );
                break;

            case "PiercingDefSkill":
                result = new PiercingDefSkill(
                    skillInfo,
                    skillInfo.triggerProbability,
                    GetValue(skillInfo, 0)
                );
                break;

            case "PiercingTremorSkill":
                result = new PiercingTremorSkill(
                    skillInfo,
                    (int)GetValue(skillInfo, 0),
                    GetValue(skillInfo, 1),
                    GetValue(skillInfo, 2)
                );
                break;

            case "ReinforcePiercingDefSkill":
                result = new ReinforcePiercingDefSkill(
                    skillInfo,
                    GetValue(skillInfo, 0)
                );
                break;

            case "StunSkill":
                result = new StunSkill(
                    skillInfo,
                    skillInfo.duration
                );
                break;

            case "AddAtkAndMaxMpSkill":
                result = new AddAtkAndMaxMpSkill(
                    skillInfo,
                    GetValue(skillInfo, 0),
                    (int)GetValue(skillInfo, 1)
                );
                break;

            case "AddAtkRadiusAndMaxMpSkill":
                result = new AddAtkRadiusAndMaxMpSkill(
                    skillInfo,
                    GetValue(skillInfo, 0),
                    (int)GetValue(skillInfo, 1)
                );
                break;

            case "AddAtkSpeedAndMaxMpSkill":
                result = new AddAtkSpeedAndMaxMpSkill(
                    skillInfo,
                    GetValue(skillInfo, 0),
                    (int)GetValue(skillInfo, 1)
                );
                break;

            case "AddMpInitivateSkill":
                result = new AddMpInitivateSkill(skillInfo);
                break;

            case "AddMpPassivitySkill":
                result = new AddMpPassivitySkill(
                    skillInfo,
                    GetValue(skillInfo, 0)
                );
                break;

            case "TorrentPenetrationSkill":
                result = new TorrentPenetrationSkill(
                    skillInfo,
                    GetValue(skillInfo, 0),
                    skillInfo.duration
                );
                break;

            case "AddEntangleTimeSkill":
                result = new AddEntangleTimeSkill(
                    skillInfo,
                    FindSkill<EntangleSkill>(createdSkills),
                    GetValue(skillInfo, 0)
                );
                break;

            case "EntangleRadiusSkill":
                result = new EntangleRadiusSkill(
                    skillInfo,
                    FindSkill<EntangleSkill>(createdSkills)
                );
                break;

            case "EntangleSkill":
                result = new EntangleSkill(
                    skillInfo,
                    skillInfo.triggerProbability,
                    GetValue(skillInfo, 0) != 0
                );
                break;

            default:
                Debug.LogError(
                    "找不到技能运行脚本：" +
                    runtimeSkillClassName
                );
                break;
        }

        if (result != null)
            result.SetLvSkillInfo(lvSkillInfo);

        return result;
    }

    private static SkillBuffConfig GetFirstBuffConfig(
        LvSkillInfo lvSkillInfo)
    {
        if (lvSkillInfo == null ||
            lvSkillInfo.buffConfigList == null ||
            lvSkillInfo.buffConfigList.Count == 0)
            return null;

        return lvSkillInfo.buffConfigList[0];
    }

    private static bool GetFirstBuffPercent(LvSkillInfo lvSkillInfo)
    {
        SkillBuffConfig config = GetFirstBuffConfig(lvSkillInfo);

        if (config != null && config.buffChangeDic != null)
        {
            foreach (var item in config.buffChangeDic)
            {
                if (item.Value != null)
                    return item.Value.isPercent;
            }
        }

        return false;
    }

    private static bool GetFirstBuffMaxOrCurrent(LvSkillInfo lvSkillInfo)
    {
        SkillBuffConfig config = GetFirstBuffConfig(lvSkillInfo);

        if (config != null && config.buffChangeDic != null)
        {
            foreach (var item in config.buffChangeDic)
            {
                if (item.Value != null)
                    return item.Value.isMaxOrCurrent;
            }
        }

        return false;
    }

    private static float GetValue(SkillInfo skillInfo, int index)
    {
        if (skillInfo == null ||
            skillInfo.valueList == null ||
            index < 0 ||
            index >= skillInfo.valueList.Length)
            return 0;

        return skillInfo.valueList[index];
    }

    private static T FindSkill<T>(List<SkillBase> skills)
        where T : SkillBase
    {
        if (skills == null)
            return null;

        for (int i = 0; i < skills.Count; i++)
        {
            T result = skills[i] as T;
            if (result != null)
                return result;
        }

        return null;
    }
}
