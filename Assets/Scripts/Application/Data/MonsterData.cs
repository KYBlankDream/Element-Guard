using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterData 
{
    public List<MonsterInfo> monsterInfoList = new List<MonsterInfo>();



    public bool IsHasThisId(int id)
    {
        for (int i = 0; i < monsterInfoList.Count; i++)
        {
            if (monsterInfoList[i].id == id)
                return true;
        }
        return false;
    }
    public bool IsHasThisName(string name)
    {
        for (int i = 0; i < monsterInfoList.Count; i++)
        {
            if (monsterInfoList[i].characterName == name)
                return true;
        }
        return false;
    }

    public MonsterInfo GetMonsterInfoById(int id)
    {
        for (int i = 0; i < monsterInfoList.Count; i++)
        {
            if (monsterInfoList[i].id == id)
                return monsterInfoList[i];
        }
        return null;
    }
    /// <summary>
    /// 得到该名字的怪物数据
    /// </summary>
    /// <param name="monsterName"></param>
    /// <returns></returns>
    public MonsterInfo GetMonsterInfoByName(string monsterName)
    {
        for (int i = 0; i < monsterInfoList.Count; i++)
        {
            if (monsterInfoList[i].characterName == monsterName)
                return monsterInfoList[i];
        }
        return null;
    }


    /// <summary>
    /// 移除某个名字的数据
    /// </summary>
    /// <param name="monsterName"></param>
    public void RemoveMonsterInfoByName(string monsterName)
    {
        monsterInfoList.Remove(GetMonsterInfoByName(monsterName));
    }
}
