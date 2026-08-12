using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FetterData
{

    public List<FetterInfo> fetterInfoList = new List<FetterInfo>();


    public FetterInfo GetFetterInfo(string fetterName)
    {
        for (int i = 0; i < fetterInfoList.Count; i++)
        {
            if (fetterInfoList[i].fetterName == fetterName)
            {
                return fetterInfoList[i];
            }
        }
        return null;
    }

    public List<FetterInfo> GetAllFetterInfo()
    {
        return fetterInfoList;
    }

    public List<string> GetAllFetterName()
    {
        List<string> list = new List<string>();
        for (int i = 0; i < fetterInfoList.Count; i++)
        {
            list.Add(fetterInfoList[i].fetterName);
        }
        return list;
    }
}
