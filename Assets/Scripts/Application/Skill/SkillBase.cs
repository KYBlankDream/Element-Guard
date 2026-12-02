// ============================================================
// [v3 修改说明] SkillBase：保存当前 LvSkillInfo，并提供读取/应用等级 Buff 配置的公共基础逻辑。
// 修改位置请搜索“[v3修改]”。
// ============================================================

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;


public abstract class SkillBase 
{
    public SkillInfo skillInfo;
    protected LvSkillInfo lvSkillInfo;
    protected Character thisChar;

    public bool isSkillUpdateCool;//是否正在冷却

    public SkillBase(SkillInfo skillInfo)
    {
        this.skillInfo = skillInfo;
    }

    // [v3修改] 具体技能创建完成后，把“当前等级数据”传进来。
    public void SetLvSkillInfo(LvSkillInfo lvSkillInfo)
    {
        this.lvSkillInfo = lvSkillInfo;

        if (lvSkillInfo != null && lvSkillInfo.skillInfo != null)
            skillInfo = lvSkillInfo.skillInfo;

        InitLevelBuffs();
    }

    protected SkillBuffConfig GetBuffConfig(int buffId)
    {
        if (lvSkillInfo == null ||
            lvSkillInfo.buffConfigList == null)
            return null;

        for (int i = 0; i < lvSkillInfo.buffConfigList.Count; i++)
        {
            SkillBuffConfig config = lvSkillInfo.buffConfigList[i];

            if (config != null && config.buffId == buffId)
                return config;
        }

        return null;
    }

    protected int GetBuffId(int index, int defaultId = 0)
    {
        if (skillInfo != null &&
            skillInfo.buffIdList != null &&
            index >= 0 &&
            index < skillInfo.buffIdList.Count)
        {
            return skillInfo.buffIdList[index];
        }

        return defaultId;
    }

    protected float GetBuffDuration(int buffId, float defaultValue = 0)
    {
        SkillBuffConfig config = GetBuffConfig(buffId);
        if (config != null)
            return config.duration;

        return defaultValue;
    }

    protected float GetBuffInterval(int buffId, float defaultValue = 0)
    {
        SkillBuffConfig config = GetBuffConfig(buffId);
        if (config != null)
            return config.intervalTime;

        return defaultValue;
    }

    protected bool GetBuffPermanent(int buffId, bool defaultValue = false)
    {
        SkillBuffConfig config = GetBuffConfig(buffId);
        if (config != null)
            return config.isPermanent;

        return defaultValue;
    }

    protected float GetSkillValue(int index, float defaultValue = 0)
    {
        if (skillInfo != null &&
            skillInfo.valueList != null &&
            index >= 0 &&
            index < skillInfo.valueList.Length)
        {
            return skillInfo.valueList[index];
        }

        return defaultValue;
    }

    // [v3修改] 将当前等级的永久/持续/间隔/属性数值应用到真正运行的 Buff。
    protected void ApplyBuffConfig(Buff buff, int buffId)
    {
        if (buff == null)
            return;

        SkillBuffConfig config = GetBuffConfig(buffId);
        if (config == null || buff.buffInfo == null)
            return;

        buff.buffInfo.isPermanent = config.isPermanent;
        buff.buffInfo.duration = config.duration;
        buff.buffInfo.intervalTime = config.intervalTime;
        buff.buffInfo.maxTier = config.maxTier;

        if (buff.buffInfo.buffChangeDic == null)
            buff.buffInfo.buffChangeDic =
                new Dictionary<string, PercentAndValue>();

        if (config.buffChangeDic == null)
            return;

        foreach (var item in config.buffChangeDic)
        {
            if (item.Value == null)
                continue;

            if (buff.buffInfo.buffChangeDic.ContainsKey(item.Key))
            {
                PercentAndValue target =
                    buff.buffInfo.buffChangeDic[item.Key];

                if (target == null)
                {
                    target = new PercentAndValue();
                    buff.buffInfo.buffChangeDic[item.Key] = target;
                }

                target.value = item.Value.value;
                target.isPercent = item.Value.isPercent;
                target.isMaxOrCurrent = item.Value.isMaxOrCurrent;
            }
            else
            {
                buff.buffInfo.buffChangeDic[item.Key] =
                    new PercentAndValue(
                        item.Value.value,
                        item.Value.isPercent,
                        item.Value.isMaxOrCurrent
                    );
            }
        }
    }

    // [v3修改] 初始化具体技能内部的 Buff，并套用当前 LvSkillInfo 的配置。
    private void InitLevelBuffs()
    {
        if (skillInfo == null ||
            skillInfo.buffIdList == null ||
            skillInfo.buffIdList.Count == 0)
            return;

        int buffIndex = 0;

        FieldInfo[] fields =
            GetType().GetFields(
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic
            );

        for (int i = 0; i < fields.Length; i++)
        {
            if (!typeof(Buff).IsAssignableFrom(fields[i].FieldType))
                continue;

            int buffId = GetBuffId(buffIndex);
            if (buffId == 0)
                continue;

            Buff buff = fields[i].GetValue(this) as Buff;

            if (buff == null)
            {
                try
                {
                    buff = Activator.CreateInstance(
                        fields[i].FieldType,
                        (float)buffId
                    ) as Buff;

                    fields[i].SetValue(this, buff);
                }
                catch
                {
                    try
                    {
                        buff = Activator.CreateInstance(
                            fields[i].FieldType,
                            buffId
                        ) as Buff;

                        fields[i].SetValue(this, buff);
                    }
                    catch
                    {
                        continue;
                    }
                }
            }

            ApplyBuffConfig(buff, buffId);
            buffIndex++;
        }
    }
    /// <summary>
/// 设置是否是概率触发
/// </summary>
/// <param name="isOn"></param>
    public void SetIsProbabilityTrigger(bool isOn)
    {
        skillInfo.isProbabilityTrigger = isOn;
    }
    /// <summary>
    /// 设置触发概率
    /// </summary>
    /// <param name="value"></param>
    public void SetTriggerProbability(float value)
    {
        skillInfo.triggerProbability = value;
    }

    public bool UseSkill(Character thisChar, List<Monster> targetList = null)
    {
        if(!skillInfo.isInfinityTime)
        {
            if (isSkillUpdateCool)
                return false;

            if (LevelMgr.Instance().Mp < skillInfo.mp)
                return false;
        }

        this.thisChar = thisChar;

        if (skillInfo.isProbabilityTrigger)
        {
            float random = UnityEngine.Random.Range((float)0, (float)1);
            if (random > skillInfo.triggerProbability)
                return false;
        }
        switch (skillInfo.skillTriggerType)
        {
            case E_SkillTriggerType.OnAfterHit:
            case E_SkillTriggerType.OnAtk:
                if (targetList == null)
                {
                    Debug.LogError("没有敌人列表");
                    return false;
                }
                else
                    HitContent(thisChar, targetList);
                break;
            case E_SkillTriggerType.OnBeforeHit:
                HitContent(thisChar, targetList);
                break;
            case E_SkillTriggerType.OnEnterAtkRange:
                if (Physics.OverlapSphere(thisChar.transform.position, thisChar.AtkRadius, 1 << LayerMask.NameToLayer("Monster")).Length > 0)
                    SkillContent();
                break;
            case E_SkillTriggerType.Normal:
            case E_SkillTriggerType.Only:
            case E_SkillTriggerType.Conditions:
                SkillContent();
                break;
        }

        //开始冷却计时
        if (skillInfo.coolTime != 0)
            SkillCoolMgr.Instance().StartCool(this, skillInfo.coolTime);
        //蓝量消耗
        if(skillInfo.mp != 0)
            LevelMgr.Instance().ChangeMp(-skillInfo.mp);
        return true;
    }

    protected abstract void SkillContent();

    public void SkillRelease(Vector3 spawnPosition, List<Character> targetList = null)
    {
        switch (skillInfo.skillEffectType)
        {
            case E_SkillEffectType.Targeted:
                // 对目标施放（如火球术）
                Targeted(targetList);
                break;
            case E_SkillEffectType.Area:
                // 在指定区域施放（如箭雨）
                Area(spawnPosition);
                break;
            case E_SkillEffectType.Self:
                // 对自己释放（如回血）
                Self(thisChar);
                break;
            case E_SkillEffectType.Directional:
                // 在方向上释放（如激光）
                Directional();
                break;
        }
    }
    protected abstract void HitContent(Character createrList, List<Monster> targetList);


    public virtual void Targeted(List<Character> targetList)
    {

    }

    public virtual void Area(Vector3 position)
    {
        PoolMgr.Instance().OnEnter(Consts.Res_Effect_SkillEffect + skillInfo.effectName, (obj) =>
        {
            obj.transform.position = position;
            ParticleSystem ps = obj.GetComponent<ParticleSystem>();

            EffectHandler handler = obj.GetComponent<EffectHandler>();
            if (handler == null)
            {
                Debug.LogError("没有EffectHandler");
                return;
            }
            handler.InitInfo(skillInfo);
            EventEnterMgr.Instance().EventTrigger<ParticleSystem>("粒子效果生成", ps);
        });
    }

    public virtual void Self(Character thisChar)
    {

    }

    public virtual void Directional()
    {

    }





    public virtual void Refresh()
    {

    }

    /// <summary>
    /// 尝试保存技能可跨等级保留的运行层数。
    /// 无需保存运行状态的技能保留默认实现即可。
    /// </summary>
    public virtual bool TryCaptureRuntimeState(out int currentTier, out int buffId)
    {
        currentTier = 0;
        buffId = 0;
        return false;
    }

    /// <summary>
    /// 返回该技能运行状态关联的 Buff ID。
    /// </summary>
    public virtual int GetRuntimeStateBuffId()
    {
        return 0;
    }

    /// <summary>
    /// 使用升级后的技能配置恢复运行层数。
    /// </summary>
    public virtual void RestoreRuntimeState(Character character, int currentTier, int buffId)
    {
    }
}
