using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MonoMgr : SingleMono<MonoMgr>
{
    public UnityAction action;

    private void Update()
    {
        if(action != null)
        {
            action.Invoke();
        }
    }


    public void AddListener(UnityAction action)
    {
        this.action += action;
    }

    public void RemoveListener(UnityAction action)
    {
        this.action -= action; 
    }

    public void DestroyObj(Object obj)
    {
       Destroy(obj);
    }
}
