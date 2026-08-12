using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PoolMgr : Single<PoolMgr>
{
    public Transform father;//缓存池对象父物体
    public Dictionary<string, Pool> poolDic = new Dictionary<string, Pool>();

    string name;//对象名字

    public PoolMgr()
    {
        if(father == null)
        {
            GameObject obj = new GameObject("PoolMgr");

            father = obj.transform;
        }
    }
    /// <summary>
    /// 激活对象（没有则创建对象）
    /// </summary>
    /// <param name="resPath">资源路径</param>
    /// <param name="callBack">回调</param>
    public void OnEnter(string resPath,UnityAction<GameObject> callBack)
    {
        GameObject obj = null;

        name = resPath.Substring(resPath.LastIndexOf("/") + 1);//对象名字 = 路径下的最后一个/之后的名字

        //如果缓存池中有这个名字
        if (poolDic.ContainsKey(name))
        {
            //对象 = 从这个名字的池子中取
            obj = poolDic[name].OnEnter();
            //如果池子中有未被使用的对象
            if(obj != null)
            {
                //就直接返回对象使用
                callBack(obj);
                return;
            }
        }
        //如果缓存池中没有这个名字，就到这里创建一个对象
        ResMgr.Instance().LoadResAsync<GameObject>(resPath, (o) =>
        {
            name = resPath.Substring(resPath.LastIndexOf("/") + 1);//对象名字 = 路径下的最后一个/之后的名字
            obj = o;//对象 = 新创建出来的对象
            obj.name = name;//对象名字 = 名字

            //如果缓存池中没有这个名字的池子
            //那么就在缓存池中新建一个该名字的池子，把这个对象放入
            if (!poolDic.ContainsKey(name))
                poolDic.Add(name, new Pool(father, obj));

            callBack(obj);//返回对象使用

        });

    }
    /// <summary>
    /// 失活对象
    /// </summary>
    /// <param name="obj">失活的对象</param>
    public void OnDisable(GameObject obj)
    {
        if (!obj.activeSelf)
            return;

        //如果缓存池中有这个名字的池子
        if(poolDic.ContainsKey(obj.name))
        {
            //在池子里把这个名字的对象失活
            poolDic[obj.name].OnDisable(obj);
        }
    }
    /// <summary>
    /// 全部失活
    /// </summary>
    public void DisableAll()
    {
        //遍历池子，执行池子里的全部失活
        foreach (var item in poolDic.Values)
        {
            item.DisableAll();
        }
    }
    /// <summary>
    /// 全部清除
    /// </summary>
    public void ClearAll()
    {
        poolDic.Clear();
        father = null;
    }

}
