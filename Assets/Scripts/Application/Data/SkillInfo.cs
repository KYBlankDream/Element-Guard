using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillInfo 
{
    [DisplayName("技能名字")]
    public string skillName = "默认";

    [DisplayName("技能ID")]
    public int id;

    [DisplayName("图片名字")]
    public string iconName;

    [DisplayName("是否是自动")]
    public bool isAuto;

    [DisplayName("冷却时间")]
    public float coolTime;

    [DisplayName("消耗的蓝量")]
    public float mp;

    [DisplayName("描述")]
    public string description;

    [DisplayName("技能类型")]
    public E_SkillType skillType;

    [DisplayName("技能触发类型")]
    public E_SkillTriggerType skillTriggerType;

    [HideInEditor]
    public int needLv;//需要的等级，不在外部配置
    [HideInEditor]
    public E_ElementStats needElement;//需要的元素，不在外部配置

    //-----------旧数据
    [DisplayName("要添加的buff的ID")]
    public List<int> buffIdList;//要添加的buff的ID列表
    //-----------
    //-----------新数据
    [DisplayName("要添加的buff的列表")]
    public List<SkillBuffConfig> buffConfigList = new List<SkillBuffConfig>(); //要添加的buff的列表
    //-----------

    [DisplayName("技能释放类型")]
    public E_SkillEffectType skillEffectType;

    [HideInEditor]
    public bool isOnlyRelease;//仅一次是否释放

    [DisplayName("技能显示特效名称")]
    public string effectName;

    [DisplayName("技能范围")]
    [ShowIfEnumValue("skillEffectType", E_SkillEffectType.Area & E_SkillEffectType.Directional)]
    public float radius;

    [DisplayName("技能伤害或是效果的影响值")]
    public float[] valueList = new float[1];

    [DisplayName("持续时间")]
    public float duration;

    [DisplayName("是否无限时间")]
    public bool isInfinityTime;

    [DisplayName("技能触发间隔时间")]
    public float damageIntervalTime;

    [DisplayName("是否概率触发")]
    public bool isProbabilityTrigger;

    [DisplayName("触发概率")]
    [Range(0,1)]
    public float triggerProbability;


}
