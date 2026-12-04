using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public interface IEventInfo
{

}

public class EventInfo<T> : IEventInfo
{
    public UnityAction<T> action;

    public EventInfo(UnityAction<T> action)
    {
        this.action += action;
    }
}
public class EventInfo : IEventInfo
{
    public UnityAction action;

    public EventInfo(UnityAction action)
    {
        this.action += action;
    }
}

public class EventEnterMgr : Single<EventEnterMgr>
{
    public Dictionary<string,IEventInfo> eventDic = new Dictionary<string,IEventInfo>();
    /// <summary>
    /// 添加事件监听
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <param name="action">对应的委托事件</param>
    public void AddListener(string eventName,UnityAction action)
    {
        if (eventDic.ContainsKey(eventName))
        {
            (eventDic[eventName] as EventInfo).action += action;
        }
        else
        {
            eventDic.Add(eventName, new EventInfo(action));
        }
    }

    public void AddListener<T>(string eventName, UnityAction<T> action)
    {
        if (eventDic.ContainsKey(eventName))
        {
            (eventDic[eventName] as EventInfo<T>).action += action;
        }
        else
        {
            eventDic.Add(eventName, new EventInfo<T>(action));
        }
    }

    /// <summary>
    /// 执行事件
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <param name="info">要传递的事件参数</param>
    public void EventTrigger(string eventName)
    {
        if (eventDic.ContainsKey(eventName))
        {
            (eventDic[eventName] as EventInfo).action?.Invoke();
        }
    }

    public void EventTrigger<T>(string eventName,T info)
    {
        if (eventDic.ContainsKey(eventName))
        {
            (eventDic[eventName] as EventInfo<T>).action?.Invoke(info);
        }
    }

    /// <summary>
    /// 移除对应委托事件监听
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <param name="action">对应的委托事件</param>
    public void RemoveListener(string eventName,UnityAction action)
    {
        if (eventDic.ContainsKey(eventName))
        {
            (eventDic[eventName] as EventInfo).action -= action;
        }
    }

    public void RemoveListener<T>(string eventName, UnityAction<T> action)
    {
        if (eventDic.ContainsKey(eventName))
        {
            (eventDic[eventName] as EventInfo<T>).action -= action;
        }
    }


    /// <summary>
    /// 清除所有事件
    /// </summary>
    public void RemoveAll()
    {
        eventDic.Clear();
    }

    /// <summary>
    /// 判断是否有这个名字的事件监听
    /// </summary>
    /// <param name="eventName"></param>
    /// <param name="action"></param>
    /// <returns></returns>
    public bool IsHasNameEvent(string eventName, UnityAction action)
    {
        if (action == null || !eventDic.ContainsKey(eventName))
            return false;

        EventInfo info = eventDic[eventName] as EventInfo;
        if (info == null || info.action == null)
            return false;

        Delegate[] list = info.action.GetInvocationList();
        for (int i = 0; i < list.Length; i++)
        {
            if (list[i].Target == action.Target && list[i].Method == action.Method)
                return true;
        }
        return false;
    }

    public bool IsHasNameEvent<T>(string eventName, UnityAction<T> action)
    {
        if (action == null || !eventDic.ContainsKey(eventName))
            return false;

        EventInfo<T> info = eventDic[eventName] as EventInfo<T>;
        if (info == null || info.action == null)
            return false;

        Delegate[] list = info.action.GetInvocationList();
        for (int i = 0; i < list.Length; i++)
        {
            if (list[i].Target == action.Target && list[i].Method == action.Method)
                return true;
        }
        return false;
    }
}
