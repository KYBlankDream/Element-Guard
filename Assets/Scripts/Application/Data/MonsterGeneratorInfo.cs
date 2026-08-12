using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterGeneratorInfo
{
    public int levelId;//关卡ID

    public Dictionary<string, int> allWaveDic = new Dictionary<string, int>();//怪物生成波数

    //怪物每波，每波需要出现的怪物进行先进先出
    public Dictionary<string, Dictionary<string, List<MonsterInfo>>> waveDic = new Dictionary<string, Dictionary<string, List<MonsterInfo>>>();

    public int firstWaveTime;//首次波数出现时间
    public int waveTime;//波数之间间隔
    public int waveOneTime;//波数内怪物出现间隔

    public MonsterGeneratorInfo()
    {

    }
    public MonsterGeneratorInfo(int levelId, Dictionary<string, int> allWaveDic, int firstWaveTime, int waveTime,int waveOneTime)
    {
        this.levelId = levelId;
        this.allWaveDic = allWaveDic;
        this.firstWaveTime = firstWaveTime;
        this.waveTime = waveTime;
        this.waveOneTime = waveOneTime;
    }
    
    public void AddWaveMonster(int currentEntrance,int currentWave, MonsterInfo monsterInfo)
    {
        string entrance = currentEntrance.ToString();
        string wave = currentWave.ToString();

        if (!waveDic.ContainsKey(entrance))
            waveDic.Add(entrance, new Dictionary<string, List<MonsterInfo>>());

        if (!waveDic[entrance].ContainsKey(wave))
            waveDic[entrance].Add(wave, new List<MonsterInfo> { monsterInfo});
        else
            waveDic[entrance][wave].Add(monsterInfo);
    }

    public void ChangeGeneratorInfo(Dictionary<string, int> allWaveDic, int firstWaveTime, int waveTime, int waveOneTime)
    {
        this.allWaveDic = allWaveDic;
        this.firstWaveTime = firstWaveTime;
        this.waveTime = waveTime;
        this.waveOneTime = waveOneTime;

        foreach (var waveDicItem in waveDic.Keys)
        {
            if (allWaveDic.ContainsKey(waveDicItem))
                continue;
            else
                RemoveEntranceMonster(waveDicItem);
        }
    }
    public void RemoveEntranceMonster(string entrance)
    {
        waveDic.Remove(entrance);
    }
    public void RemoveWaveMonster(int entrance,int wave)
    {
        waveDic[(entrance +1).ToString()].Remove((wave + 1).ToString());

    }
}
