using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootObjData
{
    public List<ShootObjInfo> shootObjInfoList = new List<ShootObjInfo>();


    public void Sort()
    {
        shootObjInfoList.Sort((a, b) =>
        {
            if (a.id < b.id)
                return -1;
            else
                return 1;
        });
    }



    public ShootObjInfo GetShootObjInfo(string name)
    {
        for (int i = 0; i < shootObjInfoList.Count; i++)
        {
            if (shootObjInfoList[i].resName == name)
                return shootObjInfoList[i];
        }

        return null;
    }

    public string[] GetAllShootObjName()
    {
        string[] names = new string[shootObjInfoList.Count];
        for (int i = 0; i < names.Length; i++)
        {
            names[i] = shootObjInfoList[i].resName;
        }

        return names;
    }

    public int GetIndexByName(string name)
    {
        for (int i = 0; i < shootObjInfoList.Count; i++)
        {
            if (shootObjInfoList[i].resName == name)
                return i;
        }
        return -1;
    }
}
