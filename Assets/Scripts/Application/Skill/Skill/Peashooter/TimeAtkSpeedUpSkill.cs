using System.Collections.Generic;
using UnityEngine;

public class TimeAtkSpeedUpSkill : SkillBase
{
    public TimeAtkSpeedUpBuff timeAtkSpeedUpBuff;

    public TimeAtkSpeedUpSkill(SkillInfo skillInfo) : base(skillInfo)
    {
        timeAtkSpeedUpBuff = new TimeAtkSpeedUpBuff(skillInfo.buffIdList[0]);
    }

    protected override void SkillContent()
    {
        SkillRelease(Vector3.zero);
    }

    public override void Self(Character thisChar)
    {
        base.Self(thisChar);

        timeAtkSpeedUpBuff.SetCreateTarget(thisChar, thisChar);

        thisChar.buffHandler.AddBuff(timeAtkSpeedUpBuff);
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }


    /// <summary>
    /// 应用升级后的配置，并按新最大层数恢复攻速增益。
    /// </summary>
    public override void RestoreRuntimeState(Character character, int currentTier, int buffId)
    {
        if (character == null || character.buffHandler == null ||
            timeAtkSpeedUpBuff == null || GetBuffId(0) != buffId)
            return;

        TimeAtkSpeedUpBuff activeBuff =
            character.buffHandler.FindBuff(buffId) as TimeAtkSpeedUpBuff;

        if (activeBuff == null)
            return;

        thisChar = character;
        timeAtkSpeedUpBuff = activeBuff;
        timeAtkSpeedUpBuff.SetCreateTarget(character, character);

        ApplyCurrentLevelConfig();
        timeAtkSpeedUpBuff.RestoreTier(currentTier);
    }

    public override bool TryCaptureRuntimeState(out int currentTier, out int buffId)
    {
        currentTier = 0;
        buffId = GetBuffId(0);

        if (thisChar == null || thisChar.buffHandler == null || buffId == 0)
            return false;

        TimeAtkSpeedUpBuff activeBuff =
            thisChar.buffHandler.FindBuff(buffId) as TimeAtkSpeedUpBuff;

        if (activeBuff == null || activeBuff.pier <= 0)
            return false;

        currentTier = activeBuff.pier;
        return true;
    }

    public override int GetRuntimeStateBuffId()
    {
        return GetBuffId(0);
    }

    /// <summary>
    /// 将当前等级的 Buff 数值同步到运行中的增益对象。
    /// </summary>
    private void ApplyCurrentLevelConfig()
    {
        if (timeAtkSpeedUpBuff == null)
            return;

        int buffId = GetBuffId(0);

        SkillBuffConfig config = GetBuffConfig(buffId);

        if (config == null)
            return;

        if (config.buffChangeDic != null &&
            config.buffChangeDic.ContainsKey("CurrentAtkSpeed"))
        {
            PercentAndValue value =
                config.buffChangeDic["CurrentAtkSpeed"];

            if (value != null)
            {
                timeAtkSpeedUpBuff.SetPercentAndValue(
                    value.value,
                    value.isPercent,
                    value.isMaxOrCurrent
                );
            }
        }

        timeAtkSpeedUpBuff.SetIntervalTime(
            config.intervalTime
        );

        timeAtkSpeedUpBuff.SetDuration(
            config.duration
        );

        timeAtkSpeedUpBuff.buffInfo.maxTier =
            config.maxTier;

        timeAtkSpeedUpBuff.buffInfo.isPermanent =
            config.isPermanent;
    }


    /// <summary>
    /// 技能升级时刷新当前等级配置。
    /// </summary>
    public override void Refresh()
    {
        ApplyCurrentLevelConfig();
    }

}
