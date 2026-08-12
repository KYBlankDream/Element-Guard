using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ResMgr : Single<ResMgr>
{
    /// <summary>
    /// 同步加载资源
    /// </summary>
    /// <typeparam name="T">加载资源的类型</typeparam>
    /// <param name="path">资源路径</param>
    /// <returns></returns>
    public T LoadRes<T>(string path) where T :Object
    {
        T res = Resources.Load<T>(path);

        if(res is GameObject)
        {
            return GameObject.Instantiate(res);
        }
        return res;
    }
    /// <summary>
    /// 异步加载资源
    /// </summary>
    /// <typeparam name="T">加载资源的类型</typeparam>
    /// <param name="path">资源路径</param>
    /// <param name="callBack">协程返回资源</param>
    public void LoadResAsync<T>(string path,UnityAction<T> callBack) where T : Object
    {
        MonoMgr.Instance().StartCoroutine(ILoadResAsync<T>(path,callBack));
    }
    
    IEnumerator ILoadResAsync<T>(string path,UnityAction<T> callBack) where T : Object
    {
        ResourceRequest rr = Resources.LoadAsync<T>(path);
        yield return rr;

        object res = rr.asset;
        if (res is GameObject)
        {
            callBack.Invoke(GameObject.Instantiate(res as T));
        }
        else
        {
            callBack.Invoke(res as T);
        }
        
    }

    public T[] LoadAllRes<T>(string path) where T : Object
    {
        return Resources.LoadAll<T>(path);
    }
}
