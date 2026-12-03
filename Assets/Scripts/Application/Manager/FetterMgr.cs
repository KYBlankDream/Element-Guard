using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FetterMgr : Single<FetterMgr>
{
    public List<FetterInfo> fetterListDic = new List<FetterInfo>();

    /// <summary>
    /// 判断羁绊数量是否满足
    /// </summary>
    public void IsFetterNumSatisfy(E_ElementStats element)
    {
        if(fetterListDic.Count <= 0)
            fetterListDic = DataMgr.Instance().GetAllFetterInfo();

        string elementString = element.ToString();
        for (int i = 0; i < fetterListDic.Count; i++)
        {
            //判断列表中这个索引的字典是否包含这个元素
            if (fetterListDic[i].fetterDic.ContainsKey(elementString))
            {
                if (fetterListDic[i].isActivate)
                    continue;

                string[] keys = fetterListDic[i].fetterDic.GetKeys();
                bool isSatisfy = true;

                for (int j = 0; j < keys.Length; j++)
                {
                    E_ElementStats stats = Enum.Parse<E_ElementStats>(keys[j]);
                    int num = ElementMgr.Instance().GetElementNum(stats);

                    //包含并且它的数量是足够的
                    if (num < fetterListDic[i].fetterDic[keys[j]])
                    {
                        Debug.Log("元素不足，羁绊未达成");
                        isSatisfy = false;
                        break;
                    }
                }

                if (!isSatisfy)
                    continue;

                Debug.Log("元素足够,羁绊达成");
                EventEnterMgr.Instance().EventTrigger(fetterListDic[i].fetterName + "羁绊");
                fetterListDic[i].isActivate = true;//激活
            }
        }
    }

    public void ResetAllFetters()
    {
        for (int i = 0; i < fetterListDic.Count; i++)
        {
            fetterListDic[i].isActivate = false;
        }
    }
}
