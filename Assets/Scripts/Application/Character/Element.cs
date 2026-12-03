using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Element : MonoBehaviour
{
    public List<E_ElementStats> elementStatsList = new List<E_ElementStats>();//元素列表

    public Dictionary<E_ElementStats, ElementInfo> elementInfoDic = new Dictionary<E_ElementStats, ElementInfo>();//元素对应数据信息


    #region 元素


    public bool IsHasElement()
    {
        if(elementStatsList.Count >0)
            return true;
        return false;
    }

    public bool IsHasElement(E_ElementStats elementStats)
    {
        if(elementStatsList.Contains(elementStats)) 
            return true;
        return false;
    }

    /// <summary>
    /// 添加元素
    /// </summary>
    /// <param name="elementStats"></param>
    public void AddElement(E_ElementStats elementStats)
    {
        if (!this.elementStatsList.Contains(elementStats))
            this.elementStatsList.Add(elementStats);
    }
    public void AddElement(E_ElementStats elementStats, ElementInfo elementInfo)
    {
        this.elementInfoDic[elementStats] = elementInfo;
    }

    public List<E_ElementStats> GetElement()
    {
        return elementStatsList;
    }

    /// <summary>
    /// 移除元素
    /// </summary>
    /// <param name="elementStats"></param>
    public void RemoveElement(E_ElementStats elementStats)
    {
        if (elementStatsList.Contains(elementStats))
            elementStatsList.Remove(elementStats);
        if (elementInfoDic.ContainsKey(elementStats))
            elementInfoDic.Remove(elementStats);
    }
    /// <summary>
    /// 清除元素
    /// </summary>
    public void ClearElement()
    {
        elementStatsList.Clear();
        elementInfoDic.Clear();
    }
    #endregion








}
