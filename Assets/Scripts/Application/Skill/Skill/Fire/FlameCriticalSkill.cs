using System.Collections.Generic;

/// <summary>
/// 火焰暴击的攻击倍率配置，由豌豆射手在生成子弹时应用。
/// </summary>
public class FlameCriticalSkill : SkillBase
{
    public FlameCriticalSkill(SkillInfo skillInfo) : base(skillInfo)
    {
    }

    public float DamageMultiplier
    {
        get { return GetSkillValue(0, 3f); }
    }

    protected override void HitContent(Character creator, List<Monster> targetList)
    {
        // 伤害倍率在子弹造成基础伤害前应用，避免重复计算护甲。
    }

    protected override void SkillContent()
    {
        // 暴击效果通过 DamageMultiplier 应用到每次攻击。
    }
}