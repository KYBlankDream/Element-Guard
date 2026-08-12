using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffData
{
    public List<BuffInfo> buffInfoList = new List<BuffInfo>();

    public void SetBuffChangeDic(int buffId, Dictionary<string, PercentAndValue> dic)
    {
        for (int i = 0; i < buffInfoList.Count; i++)
        {
            if (buffId == buffInfoList[i].buffId)
                buffInfoList[i].SetBuffChangeDic(dic);
        }
    }

    public void Sort()
    {
        buffInfoList.Sort((a,b) =>
        {
            if(a.buffId < b.buffId)
                return -1;
            else
                return 1;
        });
    }
}
