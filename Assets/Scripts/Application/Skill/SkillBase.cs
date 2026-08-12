using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public abstract class SkillBase 
{
    public SkillInfo skillInfo;
    protected Character thisChar;

    public bool isSkillUpdateCool;//是否正在冷却

    public SkillBase(SkillInfo skillInfo)
    {
        this.skillInfo = skillInfo;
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
            float random = Random.Range((float)0, (float)1);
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






    public void SetThischar(Character thisChar)
    {
        this.thisChar =     thisChar;
    }
    public virtual void Refresh()
    {

    }
}
