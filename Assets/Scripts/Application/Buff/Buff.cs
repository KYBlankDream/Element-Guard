using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class Buff
{
    public BuffInfo buffInfo;

    public Character create;//buff的施加者

    public Character target;//buff施加的目标对象

    public int currentTier;//当前的层级

    public float currentTime;//当前的时间

    public float currentIntervalTime;//当前间隔时间


    protected GameObject effectObj;//粒子对象
    protected MainModule m;//粒子部分的

    public PercentAndValue percentAndValue;
    public Buff(float id)
    {
        BuffInfo info = BuffDataMgr.Instance().GetBuffInfo((int)id);
        buffInfo = new BuffInfo(info.buffId, info.buffName, info.type, info.effect, info.iconResPath, info.maxTier, info.priority, info.tagList, info.isPermanent, info.duration, info.intervalTime, info.buffAddUpdate, info.buffRemoveUpdate);
        buffInfo.SetBuffChangeDic(info.buffChangeDic);
    }

    public void SetCreateTarget(Character create, Character target)
    {
        this.create = create;
        this.target = target;
    }

    public void SetDuration(float addDuration)
    {
        this.buffInfo.duration = addDuration;
    }
    public void SetIntervalTime(float intervalTime)
    {
        this.buffInfo.intervalTime = intervalTime;
    }

    public virtual void OnAdd()
    {
        
    }

    public virtual void OnRemove()
    {
       
    }

    public virtual void OnUpdate()
    {

    }
}
