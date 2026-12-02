using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 命中敌人后按当前等级配置降低其护甲。
/// </summary>
public class BreakDefSkill : SkillBase
{
    private readonly float defaultBreakDef;

    public BreakDefSkill(SkillInfo skillInfo, float breakDef) : base(skillInfo)
    {
        defaultBreakDef = breakDef;
    }

    protected override void HitContent(Character creator, List<Monster> targetList)
    {
        int buffId = GetBuffId(0);
        if (buffId == 0 || targetList == null || targetList.Count == 0)
            return;

        HashSet<Monster> handledTargets = new HashSet<Monster>();
        foreach (Monster monster in targetList)
        {
            if (monster == null || monster.CurrentHp <= 0 || monster.buffHandler == null ||
                !handledTargets.Add(monster))
                continue;

            BreakDefBuff debuff = new BreakDefBuff(buffId);
            ApplyBuffConfig(debuff, buffId);

            float breakValue = GetSkillValue(0, defaultBreakDef);
            SkillBuffConfig config = GetBuffConfig(buffId);
            bool isPercent = true;
            bool isMaxOrCurrent = true;
            if (config != null && config.buffChangeDic != null &&
                config.buffChangeDic.TryGetValue("CurrentDef", out PercentAndValue setting) &&
                setting != null)
            {
                breakValue = setting.value;
                isPercent = setting.isPercent;
                isMaxOrCurrent = setting.isMaxOrCurrent;
            }

            debuff.SetPercentAndValue(breakValue, isPercent, isMaxOrCurrent);
            debuff.SetCreateTarget(creator, monster);
            monster.buffHandler.AddBuff(debuff);
        }
    }

    protected override void SkillContent()
    {
        // 护甲降低效果由命中触发。
    }
}