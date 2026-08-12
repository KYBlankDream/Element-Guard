using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class WallData
{
    public List<WallInfo> wallInfoList = new List<WallInfo>();

    public WallInfo GetWallInfo(CellVector pos)
    {
        for (int i = 0; i < wallInfoList.Count; i++)
        {
            if( wallInfoList[i].pos.x == pos.x && wallInfoList[i].pos.y == pos.y && wallInfoList[i].pos.z == pos.z)
                return wallInfoList[i];
        }
        return null;
    }
}
