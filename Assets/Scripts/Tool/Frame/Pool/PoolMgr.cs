using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 按资源名称缓存并复用实例化对象。
/// </summary>
public class PoolMgr : Single<PoolMgr>
{
    public Transform father;
    public Dictionary<string, Pool> poolDic = new Dictionary<string, Pool>();

    public PoolMgr()
    {
        if (father == null)
        {
            GameObject poolRoot = new GameObject("PoolMgr");
            father = poolRoot.transform;
        }
    }

    /// <summary>
    /// 从对象池取出对象；对象池没有可用对象时，异步加载并创建一个。
    /// </summary>
    /// <param name="resPath">Resources 文件夹内的资源路径，不包含扩展名。</param>
    /// <param name="callBack">对象创建或取出后的回调。</param>
    public void OnEnter(string resPath, UnityAction<GameObject> callBack)
    {
        if (string.IsNullOrWhiteSpace(resPath))
        {
            Debug.LogError("对象池加载失败：资源路径为空。");
            return;
        }

        if (callBack == null)
        {
            Debug.LogError($"对象池加载失败：资源“{resPath}”没有提供回调。");
            return;
        }

        string objectName = resPath.Substring(resPath.LastIndexOf('/') + 1);
        if (poolDic.TryGetValue(objectName, out Pool pool))
        {
            GameObject pooledObject = pool.OnEnter();
            if (pooledObject != null)
            {
                callBack.Invoke(pooledObject);
                return;
            }
        }

        ResMgr.Instance().LoadResAsync<GameObject>(resPath, loadedObject =>
        {
            if (loadedObject == null)
            {
                Debug.LogError($"对象池无法创建对象：Resources/{resPath}。请确认资源存在于 Assets/Resources 下，且路径和大小写正确。");
                return;
            }

            loadedObject.name = objectName;
            if (!poolDic.ContainsKey(objectName))
                poolDic.Add(objectName, new Pool(father, loadedObject));

            callBack.Invoke(loadedObject);
        });
    }

    /// <summary>
    /// 将对象放回对象池。
    /// </summary>
    public void OnDisable(GameObject obj)
    {
        if (obj == null || !obj.activeSelf)
            return;

        if (poolDic.TryGetValue(obj.name, out Pool pool))
            pool.OnDisable(obj);
    }

    /// <summary>
    /// 将所有池中对象设为不可见。
    /// </summary>
    public void DisableAll()
    {
        foreach (Pool pool in poolDic.Values)
            pool.DisableAll();
    }

    /// <summary>
    /// 清空对象池记录。
    /// </summary>
    public void ClearAll()
    {
        poolDic.Clear();
        father = null;
    }
}
