using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterGeneratorData 
{
    public List<MonsterGeneratorInfo> monsterGeneratorInfoList = new List<MonsterGeneratorInfo>();

    /// <summary>
    /// 添加怪物生成数据
    /// </summary>
    /// <param name="levelIndex"></param>
    /// <param name="monsterGeneratorInfo"></param>
    public void AddMonsterGeneratorInfo(int levelIndex, MonsterGeneratorInfo monsterGeneratorInfo)
    {
        for (int i = 0; i < monsterGeneratorInfoList.Count; i++)
        {
            if (monsterGeneratorInfoList[i].levelId == levelIndex)
                return;
        }
        monsterGeneratorInfoList.Add(monsterGeneratorInfo);
    }
    /// <summary>
    /// 添加怪物生成数据
    /// </summary>
    /// <param name="levelIndex"></param>
    /// <param name="currentWave"></param>
    /// <param name="monsterGeneratorInfo"></param>
    /// <param name="monsterInfo"></param>
    public void AddMonsterGeneratorInfo(int levelIndex,int currentEntrance,int currentWave,MonsterGeneratorInfo monsterGeneratorInfo, MonsterInfo monsterInfo)
    {
        monsterGeneratorInfo.AddWaveMonster(currentEntrance,currentWave, monsterInfo);
        AddMonsterGeneratorInfo(levelIndex, monsterGeneratorInfo);
    }

    /// <summary>
    /// 更改指定关卡怪物生成数据
    /// </summary>
    /// <param name="levelID"></param>
    /// <param name="alllWave"></param>
    /// <param name="firstWaveTime"></param>
    /// <param name="waveTime"></param>
    /// <param name="waveOneTime"></param>
    public void ChangeMonsterGeneratorInfo(int levelID, Dictionary<string, int> alllWaveDic, int firstWaveTime, int waveTime, int waveOneTime)
    {
        if (monsterGeneratorInfoList.Count <= 0)
            return;

        GetMonsterGeneratorInfo(levelID).ChangeGeneratorInfo(alllWaveDic, firstWaveTime, waveTime, waveOneTime);
    }
    /// <summary>
    /// 移除该关卡怪物生成数据
    /// </summary>
    /// <param name="levelIndex"></param>
    public void RemoveMonsterGeneratorInfo(int levelIndex)
    {
        monsterGeneratorInfoList.RemoveAt(levelIndex);
    }

    /// <summary>
    /// 得到指定关卡ID的怪物生成数据
    /// </summary>
    /// <param name="levelID"></param>
    /// <returns></returns>
    public MonsterGeneratorInfo GetMonsterGeneratorInfo(int levelID)
    {
        for (int i = 0; i < monsterGeneratorInfoList.Count; i++)
        {
            if (monsterGeneratorInfoList[i].levelId == levelID)
                return monsterGeneratorInfoList[i];
        }
        return null;
    }
}
