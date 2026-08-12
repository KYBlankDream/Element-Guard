using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterMgr : Single<MonsterMgr>
{
    public List<Monster> monsterList = new List<Monster>();

    public void AddMonster(Monster monster)
    {
        if (!monsterList.Contains(monster))
        {
            monsterList.Add(monster);
        }
    }

    public void RemoveMonster(Monster monster)
    {
        if (monsterList.Contains(monster))
        {
            monsterList.Remove(monster);
        }
    }

    public List<Monster> GetMonsterList()
    {
        return monsterList;
    }
}
