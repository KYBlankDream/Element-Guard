using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LevelData
{
    public List<LevelInfo> levelList = new List<LevelInfo>();


    public LevelInfo GetLevelInfo(int id)
    {
        for (int i = 0; i < levelList.Count; i++)
        {
            if (levelList[i].id == id)
                return levelList[i];
        }
        return null;
    }
}
