using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;

public static class Expand
{

    private static GameObject canvas;

    /// <summary>
    /// 根据值得到键
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="dic"></param>
    /// <param name="value">值</param>
    /// <returns></returns>
    public static TKey GetKeyByValue<TKey, TValue>(this Dictionary<TKey, TValue> dic, TValue value)
    {
        //遍历所有的值，如果值与传入的值相等，则返回对应的键，否则返回默认
        foreach (TKey keys in dic.Keys)
        {
            if (dic[keys].Equals(value))
            {
                return keys;
            }
        }
        return default(TKey);
    }

    public static TKey[] GetKeys<TKey, TValue>(this Dictionary<TKey,TValue> dic)
    {
        int index = 0;
        TKey[] keys = new TKey[dic.Keys.Count];

        foreach (var item in dic.Keys)
        {
            keys[index] = item;
            index++;
        }

        return keys;
    }

    #region 得到鼠标当前位置的UI

    /// <summary>
    /// 得到当前鼠标位置所有的UI
    /// </summary>
    /// <returns></returns>
    public static List<GameObject> GetMouseNowAllUi()
    {
        List<RaycastResult> results = GetMouseUi();

        if (results.Count > 0)
        {
            List<GameObject> uiList = new List<GameObject>();
            for (int i = 0; i < results.Count; i++)
            {
                uiList.Add(results[i].gameObject);
            }
            return uiList;
        }
        return null;
    }
    /// <summary>
    /// 得到当前鼠标UI的个数
    /// </summary>
    /// <returns></returns>
    public static int GetMouseNowAllUiCount()
    {
        return GetMouseNowAllUi().Count;
    }
    /// <summary>
    /// 得到当前鼠标UI中的第几个UI
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public static GameObject GetMouseNowIndexUi(int index)
    {
        List<GameObject> objs = GetMouseNowAllUi();
        if (index >= objs.Count)
            return null;

        return objs[index];
    }
    /// <summary>
    /// 得到当前鼠标最顶上层的UI
    /// </summary>
    /// <param name="canvas"></param>
    /// <returns></returns>
    public static GameObject GetMouseNowTopUi()
    {
        return GetMouseNowIndexUi(0);
    }

    private static List<RaycastResult> GetMouseUi()
    {
        if(canvas == null)
            canvas = GameObject.Find("Canvas");//查找canvas物体

        PointerEventData pointerEvent = new PointerEventData(EventSystem.current);
        pointerEvent.position = Input.mousePosition;

        GraphicRaycaster gr = canvas.GetComponent<GraphicRaycaster>();

        List<RaycastResult> results = new List<RaycastResult>();

        gr.Raycast(pointerEvent, results);
        return results;
    }
    #endregion



    /// <summary>
    /// 寻找物体下的儿子物体
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="sonName"></param>
    /// <returns></returns>
    public static Transform FindSon(this Transform transform,string sonName)
    {

        for (int i = 0; i < transform.childCount; i++)
        {
            Transform tran = transform.GetChild(i).transform;
            if (tran.name == sonName)
            {
                return tran;
            }
            else
            {
                Transform t = tran.FindSon(sonName);
                if(t != null)
                    return t;
                continue;
            }
        }
        return null;
    }


    public static void SetLayer(this GameObject obj, string layerName)
    {
        // 获取指定层的索引
        int layer = LayerMask.NameToLayer(layerName);

        // 如果层不存在，输出错误并返回
        if (layer == -1)
        {
            Debug.LogError($" '{layerName}'层级 不存在!");
            return;
        }

        // 设置当前物体的层
        obj.layer = layer;

        // 遍历物体的所有子物体并设置层
        foreach (Transform child in obj.transform)
        {
            SetLayer(child.gameObject, layerName);
        }
    }


    public static List<Transform> GetAllChild(this Transform tran)
    {
        List<Transform> tranList = new List<Transform>();

        // 递归方法，获取所有子物体
        void GetChildren(Transform parent)
        {
            for (int i = 0; i < parent.childCount; i++)
            {
                Transform child = parent.GetChild(i);
                tranList.Add(child); // 添加子物体
                GetChildren(child); // 递归获取子物体的子物体
            }
        }

        GetChildren(tran);

        return tranList;
    }


    public static string[] Remove(this string[] stringArray,string name)
    {
        string[] newArray = new string[stringArray.Length - 1];
        int count = 0;

        for (int i = 0; i < stringArray.Length; i++)
        {
            if (stringArray[i] != name)
            {
                newArray[count] = stringArray[i];
                count++;
            }    
        }
        //如果是这个，就说明没有这个名字的，就没有删除
        if (count == stringArray.Length)
            return stringArray;
        else
            return newArray;
    }






    public static void SetupMaterialWithBlendMode(this Material material, BlendMode blendMode)
    {
        switch (blendMode)
        {
            case BlendMode.Opaque:
                material.SetOverrideTag("RenderType", "");
                material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
                material.SetInt("_ZWrite", 1);
                material.DisableKeyword("_ALPHATEST_ON");
                material.DisableKeyword("_ALPHABLEND_ON");
                material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                material.renderQueue = -1;
                material.SetFloat("_Mode", 0);
                break;
            case BlendMode.Cutout:
                material.SetOverrideTag("RenderType", "TransparentCutout");
                material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
                material.SetInt("_ZWrite", 1);
                material.EnableKeyword("_ALPHATEST_ON");
                material.DisableKeyword("_ALPHABLEND_ON");
                material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
                material.SetFloat("_Mode", 1);
                break;
            case BlendMode.Fade:
                material.SetOverrideTag("RenderType", "Transparent");
                material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                material.SetInt("_ZWrite", 0);
                material.DisableKeyword("_ALPHATEST_ON");
                material.EnableKeyword("_ALPHABLEND_ON");
                material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
                material.SetFloat("_Mode", 2);
                break;
            case BlendMode.Transparent:
                material.SetOverrideTag("RenderType", "Transparent");
                material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                material.SetInt("_ZWrite", 0);
                material.DisableKeyword("_ALPHATEST_ON");
                material.DisableKeyword("_ALPHABLEND_ON");
                material.EnableKeyword("_ALPHAPREMULTIPLY_ON");
                material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
                material.SetFloat("_Mode", 3);
                break;
        }
    }
}
