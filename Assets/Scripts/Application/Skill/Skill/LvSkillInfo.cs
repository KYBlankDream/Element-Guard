using System.Collections.Generic;

[System.Serializable]
public class LvSkillInfo
{
    /// <summary>
    /// 当前等级使用的技能定义。
    /// 这里保存的是独立副本，避免不同等级共享同一个 SkillInfo 引用。
    /// </summary>
    public SkillInfo skillInfo;

    /// <summary>
    /// 当前等级这个技能对应的 Buff 配置。
    /// 每一个 LvSkillInfo 都拥有自己独立的配置。
    /// </summary>
    public List<SkillBuffConfig> buffConfigList = new List<SkillBuffConfig>();

    public LvSkillInfo()
    {
        buffConfigList = new List<SkillBuffConfig>();
    }

    public LvSkillInfo(SkillInfo source)
    {
        buffConfigList = new List<SkillBuffConfig>();

        if (source == null)
            return;

        skillInfo = CloneSkillInfo(source);
        RebuildBuffConfigsFromSkill();
    }

    /// <summary>
    /// 根据当前 SkillInfo 的 Buff 列表初始化配置。
    /// 不复制 BuffInfo 里的具体数值，具体数值属于等级配置。
    /// </summary>
    public void RebuildBuffConfigsFromSkill()
    {
        if (buffConfigList == null)
            buffConfigList = new List<SkillBuffConfig>();

        if (skillInfo == null)
            return;

        buffConfigList.Clear();

        if (skillInfo.buffIdList == null)
            return;

        foreach (int buffId in skillInfo.buffIdList)
        {
            buffConfigList.Add(CreateBuffConfig(buffId));
        }
    }

    /// <summary>
    /// 让当前等级配置与技能定义中的 Buff 列表保持一致。
    /// 已存在的数值不会丢失。
    /// 新增 Buff 会创建新的等级配置。
    /// 已从技能定义移除的 Buff 会从当前等级配置移除。
    /// </summary>
    public void SyncBuffConfigsFromSkill()
    {
        if (buffConfigList == null)
            buffConfigList = new List<SkillBuffConfig>();

        if (skillInfo == null)
            return;

        List<SkillBuffConfig> oldConfigs =
            new List<SkillBuffConfig>(buffConfigList);

        List<SkillBuffConfig> newConfigs =
            new List<SkillBuffConfig>();

        if (skillInfo.buffIdList != null)
        {
            foreach (int buffId in skillInfo.buffIdList)
            {
                SkillBuffConfig existing = null;

                for (int i = 0; i < oldConfigs.Count; i++)
                {
                    if (oldConfigs[i] != null &&
                        oldConfigs[i].buffId == buffId)
                    {
                        existing = oldConfigs[i];
                        break;
                    }
                }

                if (existing == null)
                    existing = CreateBuffConfig(buffId);

                newConfigs.Add(existing);
            }
        }

        buffConfigList = newConfigs;
    }

    //第一次创建等级配置时，只从全局 Buff 读取默认值；之后修改不会回写全局 Buff。
    private SkillBuffConfig CreateBuffConfig(int buffId)
    {
        SkillBuffConfig config = new SkillBuffConfig();
        config.buffId = buffId;

        if (config.buffChangeDic == null)
            config.buffChangeDic =
                new Dictionary<string, PercentAndValue>();

        BuffInfo buffInfo =
            BuffDataMgr.Instance().GetBuffInfo(buffId);

        if (buffInfo != null)
        {
            config.isPermanent = buffInfo.isPermanent;
            config.duration = buffInfo.duration;
            config.intervalTime = buffInfo.intervalTime;
            config.maxTier = buffInfo.maxTier;
        }

        if (config.buffChangeDic == null)
            config.buffChangeDic =
                new Dictionary<string, PercentAndValue>();

        if (buffInfo != null &&
            buffInfo.buffChangeDic != null)
        {
            foreach (var item in buffInfo.buffChangeDic)
            {
                PercentAndValue template = item.Value;

                config.buffChangeDic[item.Key] =
                    template == null
                        ? new PercentAndValue()
                        : new PercentAndValue(
                            0,
                            template.isPercent,
                            template.isMaxOrCurrent
                        );
            }
        }

        return config;
    }

    public LvSkillInfo Clone()
    {
        LvSkillInfo result = new LvSkillInfo();

        result.skillInfo =
            CloneSkillInfo(skillInfo);

        result.buffConfigList =
            new List<SkillBuffConfig>();

        if (buffConfigList != null)
        {
            foreach (SkillBuffConfig config in buffConfigList)
            {
                result.buffConfigList.Add(
                    config == null ? null : config.Clone()
                );
            }
        }

        return result;
    }

    private SkillInfo CloneSkillInfo(SkillInfo source)
    {
        if (source == null)
            return null;

        SkillInfo result = new SkillInfo();

        result.skillName = source.skillName;
        result.runtimeSkillClassNameList = source.runtimeSkillClassNameList;
        result.id = source.id;
        result.iconName = source.iconName;
        result.isAuto = source.isAuto;
        result.coolTime = source.coolTime;
        result.mp = source.mp;
        result.description = source.description;
        result.skillType = source.skillType;
        result.skillTriggerType = source.skillTriggerType;
        result.needLv = source.needLv;
        result.needElement = source.needElement;

        result.buffIdList =
            source.buffIdList != null
                ? new List<int>(source.buffIdList)
                : new List<int>();

        result.skillEffectType = source.skillEffectType;
        result.isOnlyRelease = source.isOnlyRelease;
        result.effectName = source.effectName;
        result.radius = source.radius;

        result.valueList =
            source.valueList != null
                ? (float[])source.valueList.Clone()
                : new float[1];

        result.duration = source.duration;
        result.isInfinityTime = source.isInfinityTime;
        result.damageIntervalTime = source.damageIntervalTime;
        result.isProbabilityTrigger = source.isProbabilityTrigger;
        result.triggerProbability = source.triggerProbability;

        return result;
    }
}
