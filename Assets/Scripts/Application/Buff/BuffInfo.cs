using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffInfo
{
    //基础属性
    public int buffId;//buffID

    public string buffName;//buff名字

    public E_BuffType type;//Buff类型

    public string effect;//有什么效果

    public string iconResPath;//图标路径

    public int maxTier;//最大层级

    public int priority;//优先级

    public int tagList;//标签属性，例如火，水

    //时间
    public bool isPermanent;//是否是永久的

    public float duration;//持续时间

    public float intervalTime;//间隔时间，每多少秒进行一次

    //更新方式
    public E_BuffAddUpdate buffAddUpdate;//添加buff的更新方式

    public E_BuffRemoveUpdate buffRemoveUpdate;//移除buff的更新方式



    public Dictionary<string, PercentAndValue> buffChangeDic = new Dictionary<string, PercentAndValue>();


    public BuffInfo()
    {

    }

    public BuffInfo(int buffId,string buffName, E_BuffType type, string effect, string iconResPath, int maxTier,int priority,int tagList,bool isPermanent,float duration,float intervalTime,E_BuffAddUpdate buffAddUpdate,E_BuffRemoveUpdate buffRemoveUpdate)
    {
        ChangeBuffInfo(buffId, buffName,type, effect, iconResPath, maxTier, priority, tagList, isPermanent, duration, intervalTime, buffAddUpdate, buffRemoveUpdate);
    }

    public void ChangeBuffInfo(int buffId, string buffName, E_BuffType type, string effect, string iconResPath, int maxTier, int priority, int tagList, bool isPermanent, float duration, float intervalTime, E_BuffAddUpdate buffAddUpdate, E_BuffRemoveUpdate buffRemoveUpdate)
    {
        this.buffId = buffId;
        this.buffName = buffName;
        this.type = type;
        this.effect = effect;
        this.iconResPath = iconResPath;
        this.maxTier = maxTier;
        this.priority = priority;
        this.tagList = tagList;
        this.isPermanent = isPermanent;
        this.duration = duration;
        this.intervalTime = intervalTime;
        this.buffAddUpdate = buffAddUpdate;
        this.buffRemoveUpdate = buffRemoveUpdate;
    }

    public void SetBuffChangeDic(Dictionary<string, PercentAndValue> dic)
    {
        buffChangeDic = new Dictionary<string, PercentAndValue>();

        foreach (var item in dic)
        {
            buffChangeDic[item.Key] = new PercentAndValue(
                item.Value.value,
                item.Value.isPercent,
                item.Value.isMaxOrCurrent
            );
        }

    }

    /// <summary>
    /// 深复制一个Buff
    /// </summary>
    public BuffInfo Clone()
    {
        BuffInfo result = new BuffInfo();

        result.buffId = buffId;
        result.buffName = buffName;
        result.type = type;
        result.effect = effect;
        result.iconResPath = iconResPath;

        result.maxTier = maxTier;
        result.priority = priority;
        result.tagList = tagList;

        result.isPermanent = isPermanent;
        result.duration = duration;
        result.intervalTime = intervalTime;

        result.buffAddUpdate = buffAddUpdate;
        result.buffRemoveUpdate = buffRemoveUpdate;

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

public class PercentAndValue
{
    public float value;//数值
    public bool isPercent;//是否是百分比
    public bool isMaxOrCurrent;//是使用最大还是当前来计算百分比
    
    public PercentAndValue()
    {

    }

    public PercentAndValue(float value, bool isPercent)
    {
        this.value = value;
        this.isPercent = isPercent;
    }

    public PercentAndValue(float value, bool isPercent,bool isMaxOrCurrent) : this(value,isPercent)
    {
        this.isMaxOrCurrent = isMaxOrCurrent;
    }
}
