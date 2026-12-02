using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 豌豆射手等攻击命中后，为目标添加燃烧效果。
/// </summary>
public class BurnSkill : SkillBase
{
    private float addValue;
    private float addDuration;

    public BurnSkill(SkillInfo skillInfo) : base(skillInfo)
    {
    }

    /// <summary>供后续技能调整燃烧伤害。</summary>
    public void AddValueUp(float value)
    {
        addValue = value;
    }

    /// <summary>供后续技能调整燃烧持续时间。</summary>
    public void AddDuration(float duration)
    {
        addDuration = duration;
    }

    protected override void HitContent(Character creator, List<Monster> targetList)
    {
        if (targetList == null || targetList.Count == 0)
            return;

        int buffId = GetBuffId(0);
        if (buffId == 0)
        {
            Debug.LogWarning("燃烧技能尚未在编辑器中配置燃烧 Buff ID：" + skillInfo.skillName);
            return;
        }

        foreach (Monster monster in targetList)
        {
            if (monster == null || monster.buffHandler == null)
                continue;

            BurnBuff existingBuff = monster.buffHandler.FindBuff(buffId) as BurnBuff;
            if (existingBuff != null)
            {
                // 交由 BuffHandler 按该 Buff 的叠层规则刷新，不重复添加同一实例。
                monster.buffHandler.AddBuff(existingBuff);
                continue;
            }

            BurnBuff burnBuff = CreateBurnBuff(buffId);
            if (burnBuff == null)
                continue;

            burnBuff.SetCreateTarget(creator, monster);
            monster.buffHandler.AddBuff(burnBuff);
        }
    }

    private BurnBuff CreateBurnBuff(int buffId)
    {
        BurnBuff buff = new BurnBuff(buffId);
        ApplyBuffConfig(buff, buffId);

        // 编辑器的 Buff 配置优先；没有配置时才使用技能数据中的默认值。
        SkillBuffConfig config = GetBuffConfig(buffId);
        if (config == null)
        {
            if (skillInfo.valueList != null && skillInfo.valueList.Length > 0 && skillInfo.valueList[0] != 0)
                buff.SetHpValue(skillInfo.valueList[0], true, true);
            if (skillInfo.duration > 0)
                buff.SetDuration(skillInfo.duration);
        }

        if (buff.percentAndValue != null)
            buff.percentAndValue.value += addValue;
        buff.buffInfo.duration += addDuration;
        return buff;
    }

    protected override void SkillContent()
    {
        // 燃烧是命中触发的被动技能，不使用主动技能入口。
    }
}