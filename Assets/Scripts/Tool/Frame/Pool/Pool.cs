using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pool
{
    public Transform father;//父物体
    public List<GameObject> poolList = new List<GameObject>();//缓存池列表

    public Pool(Transform fatherfather,GameObject obj)
    {
        if(father == null)
        {
            GameObject go = new GameObject(obj.name);
            father = go.transform;
        }

        father.SetParent(fatherfather);

    }
    /// <summary>
    /// 激活对象（没有则创建对象）
    /// </summary>
    /// <returns></returns>
    public GameObject OnEnter()
    {
        //遍历缓存池中的对象
        foreach (GameObject objs in poolList)
        {
            //如果对象没有在激活中
            if (objs != null && !objs.activeSelf)
            {
                //激活，设置父物体为空，然后返回
                objs.SetActive(true);
                objs.transform.SetParent(null,false);
                poolList.Remove(objs);
                return objs;
            }
        }
        //如果缓存池中没有对象，就返回空
        return null;
        
    }
    /// <summary>
    /// 失活对象
    /// </summary>
    /// <param name="obj">失活的对象</param>
    public void OnDisable(GameObject obj)
    {
        //对象父物体重新设置回应该的父对象
        obj.transform.SetParent(father, false);
        //对象失活
        obj.SetActive(false);
        //重新添加到缓存池列表中
        poolList.Add(obj);
    }
    /// <summary>
    /// 全部失活
    /// </summary>
    public void DisableAll()
    {
        //遍历池子中的对象
        foreach (GameObject obj in poolList)
        {
            //如果在激活状态
            if (obj.activeSelf)
            {
                //就执行失活对象
                OnDisable(obj);
            }
        }
    }
}
