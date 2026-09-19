using System.Collections.Generic;

[System.Serializable]
public class SkillBuffConfig
{
    /// <summary>
    /// 使用哪个Buff
    /// </summary>
    public int buffId;

    /// <summary>
    /// 当前等级这个Buff的最大层级
    /// </summary>
    public int maxTier;

    /// <summary>
    /// 当前等级这个 Buff 是否永久存在。
    /// </summary>
    public bool isPermanent;

    /// <summary>
    /// 当前等级这个 Buff 的持续时间。
    /// </summary>
    public float duration;

    /// <summary>
    /// 当前等级这个 Buff 的触发间隔。
    /// </summary>
    public float intervalTime;

    /// <summary>
    /// 这个技能对Buff具体提供的数值
    ///
    /// 例如：
    /// CurrentAtkSpeed -> 0.05
    /// CurrentAtk -> 10
    /// </summary>
    public Dictionary<string, PercentAndValue> buffChangeDic =new Dictionary<string, PercentAndValue>();

    public SkillBuffConfig()
    {
    }

    public SkillBuffConfig(int buffId)
    {
        this.buffId = buffId;
        buffChangeDic =
            new Dictionary<string, PercentAndValue>();
    }

    public SkillBuffConfig Clone()
    {
        SkillBuffConfig result = new SkillBuffConfig();

        result.buffId = buffId;
        result.maxTier = maxTier;
        result.isPermanent = isPermanent;
        result.duration = duration;
        result.intervalTime = intervalTime;

        result.buffChangeDic = new Dictionary<string, PercentAndValue>();

        foreach (var item in buffChangeDic)
        {
            if (item.Value == null)
            {
                result.buffChangeDic[item.Key] = null;
                continue;
            }

            result.buffChangeDic[item.Key] =
                new PercentAndValue(
                    item.Value.value,
                    item.Value.isPercent,
                    item.Value.isMaxOrCurrent
                );
        }

        return result;
    }
}