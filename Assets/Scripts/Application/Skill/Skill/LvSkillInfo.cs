using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LvSkillInfo 
{
    /// <summary>
    /// 使用哪个技能
    /// </summary>
    public SkillInfo skillInfo;

    /// <summary>
    /// 当前等级这个技能对应的Buff配置
    /// </summary>
    public List<SkillBuffConfig> buffConfigList = new List<SkillBuffConfig>();


    public LvSkillInfo()
    {

    }

    public LvSkillInfo(SkillInfo skillInfo)
    {
        this.skillInfo = skillInfo;
    }
}
