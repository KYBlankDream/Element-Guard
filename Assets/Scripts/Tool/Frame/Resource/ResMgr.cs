using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 统一加载 Resources 目录下的资源。
/// </summary>
public class ResMgr : Single<ResMgr>
{
    /// <summary>
    /// 同步加载资源。加载到预制体时会返回其实例。
    /// </summary>
    /// <typeparam name="T">资源类型。</typeparam>
    /// <param name="path">Resources 文件夹内的路径，不包含扩展名。</param>
    public T LoadRes<T>(string path) where T : Object
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            Debug.LogError("同步加载资源失败：资源路径为空。");
            return null;
        }

        T resource = Resources.Load<T>(path);
        if (resource == null)
        {
            Debug.LogError($"同步加载资源失败：Resources/{path}。请检查资源是否存在、路径和大小写是否正确。");
            return null;
        }

        if (resource is GameObject)
            return GameObject.Instantiate(resource);

        return resource;
    }

    /// <summary>
    /// 异步加载资源。加载到预制体时会返回其实例。
    /// </summary>
    /// <typeparam name="T">资源类型。</typeparam>
    /// <param name="path">Resources 文件夹内的路径，不包含扩展名。</param>
    /// <param name="callBack">加载完成后的回调；失败时参数为 null。</param>
    public void LoadResAsync<T>(string path, UnityAction<T> callBack) where T : Object
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            Debug.LogError("异步加载资源失败：资源路径为空。");
            callBack?.Invoke(null);
            return;
        }

        MonoMgr.Instance().StartCoroutine(ILoadResAsync(path, callBack));
    }

    private IEnumerator ILoadResAsync<T>(string path, UnityAction<T> callBack) where T : Object
    {
        ResourceRequest request = Resources.LoadAsync<T>(path);
        yield return request;

        T resource = request.asset as T;
        if (resource == null)
        {
            Debug.LogError($"异步加载资源失败：Resources/{path}。请检查资源是否存在、路径和大小写是否正确。");
            callBack?.Invoke(null);
            yield break;
        }

        if (resource is GameObject)
            callBack?.Invoke(GameObject.Instantiate(resource));
        else
            callBack?.Invoke(resource);
    }

    /// <summary>
    /// 加载指定目录下的全部资源。
    /// </summary>
    public T[] LoadAllRes<T>(string path) where T : Object
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            Debug.LogError("批量加载资源失败：资源路径为空。");
            return new T[0];
        }

        return Resources.LoadAll<T>(path);
    }
}
