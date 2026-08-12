using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class SceneMgr : Single<SceneMgr>
{
    /// <summary>
    /// 同步加载场景
    /// </summary>
    /// <param name="name">场景名字</param>
    /// <param name="action">加载场景过后要执行的内容</param>
    public void LoadScene(string name,UnityAction action = null)
    {
        SceneManager.LoadScene(name);
        action?.Invoke();
    }
    /// <summary>
    /// 异步加载场景
    /// </summary>
    /// <param name="name">场景名字</param>
    /// <param name="amongAction">加载场景之间要执行的内容</param>
    /// <param name="afterAction">加载场景过后要执行的内容</param>
    public void LoadSceneAsync(string name, UnityAction amongAction, UnityAction afterAction = null)
    {
        MonoMgr.Instance().StartCoroutine(ILoadSceneAsync(name, amongAction, afterAction));
    }
    /// <summary>
    /// 异步加载场景的协程
    /// </summary>
    /// <param name="name">场景名字</param>
    /// <param name="action">加载场景过后要执行的内容</param>
    /// <returns></returns>
    IEnumerator ILoadSceneAsync(string name,UnityAction amongAction, UnityAction afterAction = null)
    {
        AsyncOperation ao = SceneManager.LoadSceneAsync(name);

        while (true)
        {
            //在加载场景时可以做内容
            amongAction?.Invoke();
            yield return ao;
            break;
        }
        afterAction?.Invoke();
    }

    public string GetActiveSceneName()
    {
        return SceneManager.GetActiveScene().name;
    }
    public Scene GetActiveScene()
    {
        return SceneManager.GetActiveScene();
    }
}
