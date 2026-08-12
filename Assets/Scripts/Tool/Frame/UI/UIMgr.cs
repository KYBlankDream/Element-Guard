using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public enum E_CanvasLayer
{
    top,
    mid,
    bot,
    other
}

public class UIMgr : Single<UIMgr>
{
    public Dictionary<string,UIBasePanel> dicPanel = new Dictionary<string,UIBasePanel>();

    public RectTransform canvas;
    public EventSystem eventSystem;

    public Transform top;
    public Transform mid;
    public Transform bot;
    public Transform other;
    public UIMgr()
    {
        canvas = ResMgr.Instance().LoadRes<GameObject>("UI/Canvas/Canvas").transform as RectTransform;
        eventSystem = canvas.transform.Find("EventSystem").GetComponent<EventSystem>();
        canvas.name = "Canvas";
        GameObject.DontDestroyOnLoad(canvas);

        top = canvas.Find("Top");
        mid = canvas.Find("Mid");
        bot = canvas.Find("Bot");
        other = canvas.Find("Other");

    }

    public Transform FindLayerFather(E_CanvasLayer layer)
    {
        switch (layer)
        {
            case E_CanvasLayer.top:
                return top;

            case E_CanvasLayer.mid:
                return mid;

            case E_CanvasLayer.bot:
                return bot;

            case E_CanvasLayer.other:
                return other;
        }
        return null;
    }

    public void ShowPanel(string panelName, E_CanvasLayer layer = E_CanvasLayer.bot, UnityAction<UIBasePanel> callBack = null)
    {
        if (dicPanel.ContainsKey(panelName))
        {
            if (callBack != null)
            {
                callBack(dicPanel[panelName]);
            }
            return;
        }

        ResMgr.Instance().LoadResAsync<GameObject>("UI/Panel/" + panelName, (obj) =>
        {
            //判断应该是哪个层
            Transform father = bot;
            switch (layer)
            {
                case E_CanvasLayer.top:
                    father = top;
                    break;
                case E_CanvasLayer.mid:
                    father = mid;
                    break;
                case E_CanvasLayer.other:
                    father = other;
                    break;
            }
            //设置父物体和名字
            obj.transform.SetParent(father, false);
            obj.name = panelName;
            //获得脚本
            UIBasePanel comp = obj.GetComponent<UIBasePanel>();

            if (callBack != null)
                callBack(comp);

            comp.Show();

            dicPanel.Add(panelName, comp);
        });
    }
    public void ShowPanel<T>(string panelName, E_CanvasLayer layer = E_CanvasLayer.bot, UnityAction<T> callBack = null) where T : UIBasePanel
    {
        if (dicPanel.ContainsKey(panelName))
        {
            if(callBack != null)
            {
                callBack(dicPanel[panelName] as T);
            }
            return;
        }

        ResMgr.Instance().LoadResAsync<GameObject>("UI/Panel/" + panelName, (obj) =>
        {
            //判断应该是哪个层
            Transform father = bot;
            switch (layer)
            {
                case E_CanvasLayer.top:
                    father = top;
                    break;
                case E_CanvasLayer.mid:
                    father = mid;
                    break;
                case E_CanvasLayer.other:
                    father = other;
                    break;
            }
            //设置父物体和名字
            obj.transform.SetParent(father,false);
            obj.name = panelName;
            //获得脚本
            T comp = obj.GetComponent<T>();

            comp.Show();

            if (callBack != null)
                callBack(comp);

            dicPanel.Add(panelName, comp);
        });
    }

    public void HidePanel(string panelName)
    {
        if (dicPanel.ContainsKey(panelName))
        {
            dicPanel[panelName].Hide();
            GameObject.Destroy(dicPanel[panelName].gameObject);
            dicPanel.Remove(panelName);
        }
    }

    public UIBasePanel GetPanel(string panelName)
    {
        if (dicPanel.ContainsKey(panelName))
        {
            return dicPanel[panelName];
        }
        return null;
    }

    public T GetPanel<T>(string panelName) where T : UIBasePanel
    {
        if (dicPanel.ContainsKey(panelName))
        {
            return dicPanel[panelName] as T;
        }
        return null;
    }



    /// <summary>
    /// 添加自定义事件
    /// </summary>
    /// <param name="compPanel">面板组件</param>
    /// <param name="type">自定义事件类型</param>
    /// <param name="callBack">要执行的内容</param>
    public void AddCustomEvent(UIBasePanel compPanel,EventTriggerType type,UnityAction<BaseEventData> callBack)
    {
        EventTrigger trigger = compPanel.GetComponent<EventTrigger>();
        if(trigger == null)
            trigger = compPanel.gameObject.AddComponent<EventTrigger>();

        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = type;
        entry.callback.AddListener(callBack);

        trigger.triggers.Add(entry);
    }
    /// <summary>
    /// 添加自定义事件
    /// </summary>
    /// <param name="comp">面板组件</param>
    /// <param name="type">自定义事件类型</param>
    /// <param name="callBack">要执行的内容</param>
    public void AddCustomEvent(RectTransform comp, EventTriggerType type, UnityAction<BaseEventData> callBack)
    {
        EventTrigger trigger = comp.GetComponent<EventTrigger>();
        if (trigger == null)
            trigger = comp.gameObject.AddComponent<EventTrigger>();

        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = type;
        entry.callback.AddListener(callBack);

        trigger.triggers.Add(entry);
    }
}
