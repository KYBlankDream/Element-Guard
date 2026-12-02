using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 命中目标后施加可按当前等级独立配置的减速效果。
/// </summary>
public class MoveSpeedDownSkill : SkillBase
{
    private readonly float defaultSlowDown;
    private readonly bool defaultIsPercent;
    private readonly bool defaultIsMaxOrCurrent;

    public MoveSpeedDownSkill(
        SkillInfo skillInfo,
        float slowDown,
        bool isPercent,
        bool isMaxOrCurrent) : base(skillInfo)
    {
        // Buff 在 SetLvSkillInfo 中按当前等级的 Buff ID 创建，不能在构造函数提前访问。
        defaultSlowDown = slowDown;
        defaultIsPercent = isPercent;
        defaultIsMaxOrCurrent = isMaxOrCurrent;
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

            TimeSlowDownBuff slowBuff = new TimeSlowDownBuff(buffId);
            ApplyBuffConfig(slowBuff, buffId);

            float slowValue = GetSkillValue(0, defaultSlowDown);
            bool isPercent = defaultIsPercent;
            bool isMaxOrCurrent = defaultIsMaxOrCurrent;
            SkillBuffConfig config = GetBuffConfig(buffId);
            if (config != null && config.buffChangeDic != null &&
                config.buffChangeDic.TryGetValue("CurrentMoveSpeed", out PercentAndValue setting) &&
                setting != null)
            {
                slowValue = setting.value;
                isPercent = setting.isPercent;
                isMaxOrCurrent = setting.isMaxOrCurrent;
            }

            slowBuff.SetPercentAndValue(slowValue, isPercent, isMaxOrCurrent);
            slowBuff.SetCreateTarget(creator, monster);
            monster.buffHandler.AddBuff(slowBuff);
        }
    }

    protected override void SkillContent()
    {
        // 减速效果由命中触发。
    }
}