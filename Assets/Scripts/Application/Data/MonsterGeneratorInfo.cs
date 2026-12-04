using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 单个刷怪小组：支持“在某波开始后第 startTimeOffset 秒，以 spawnInterval 间隔（0 表示同时齐出）刷出 count 只指定怪物”。
/// </summary>
[Serializable]
public class SpawnGroupInfo
{
    public string monsterResName;      // 怪物资源名（如 "僵尸"、"狼"）
    public string monsterDisplayName;  // 显示名称
    public int count = 1;              // 本组数量
    public double spawnInterval = 1.0; // 组内每只间隔秒数（0 表示本组同时齐出）
    public double startTimeOffset = 0.0; // 相对本波开始的延迟秒数

    public SpawnGroupInfo()
    {
    }

    public SpawnGroupInfo(string resName, string displayName, int count, float spawnInterval, float startTimeOffset)
    {
        this.monsterResName = resName;
        this.monsterDisplayName = string.IsNullOrEmpty(displayName) ? resName : displayName;
        this.count = Mathf.Max(1, count);
        this.spawnInterval = Mathf.Max(0f, spawnInterval);
        this.startTimeOffset = Mathf.Max(0f, startTimeOffset);
    }
}

/// <summary>
/// 单个入口某一波的刷怪排期：包含本波独立倒计时延迟与多个并行/时间轴刷怪小组。
/// </summary>
[Serializable]
public class WaveScheduleInfo
{
    /// <summary>
    /// 本波独立倒计时秒数；&lt; 0 表示沿用关卡默认间隔（第1波等待点击，第2波起沿用 waveTime）。
    /// </summary>
    public double waveDelay = -1.0;

    public List<SpawnGroupInfo> groupList = new List<SpawnGroupInfo>();

    public WaveScheduleInfo()
    {
    }
}

public class MonsterGeneratorInfo
{
    public int levelId; // 关卡ID

    public Dictionary<string, int> allWaveDic = new Dictionary<string, int>(); // 每个入口的波数

    // 旧版数据结构（保留 100% 向后兼容）：[入口][波数] -> 怪物列表
    public Dictionary<string, Dictionary<string, List<MonsterInfo>>> waveDic = new Dictionary<string, Dictionary<string, List<MonsterInfo>>>();

    // 新版时间轴小组数据结构：[入口][波数] -> WaveScheduleInfo（含独立倒计时 + 多小组）
    public Dictionary<string, Dictionary<string, WaveScheduleInfo>> waveScheduleDic = new Dictionary<string, Dictionary<string, WaveScheduleInfo>>();

    public int firstWaveTime; // 默认首次波数出现时间
    public int waveTime;      // 默认波数之间间隔
    public int waveOneTime;   // 默认旧版波数内怪物出现间隔

    public MonsterGeneratorInfo()
    {
    }

    public MonsterGeneratorInfo(int levelId, Dictionary<string, int> allWaveDic, int firstWaveTime, int waveTime, int waveOneTime)
    {
        this.levelId = levelId;
        this.allWaveDic = allWaveDic;
        this.firstWaveTime = firstWaveTime;
        this.waveTime = waveTime;
        this.waveOneTime = waveOneTime;
    }

    public void AddWaveMonster(int currentEntrance, int currentWave, MonsterInfo monsterInfo)
    {
        string entrance = currentEntrance.ToString();
        string wave = currentWave.ToString();

        if (!waveDic.ContainsKey(entrance))
            waveDic.Add(entrance, new Dictionary<string, List<MonsterInfo>>());

        if (!waveDic[entrance].ContainsKey(wave))
            waveDic[entrance].Add(wave, new List<MonsterInfo> { monsterInfo });
        else
            waveDic[entrance][wave].Add(monsterInfo);
    }

    public void ChangeGeneratorInfo(Dictionary<string, int> allWaveDic, int firstWaveTime, int waveTime, int waveOneTime)
    {
        this.allWaveDic = allWaveDic;
        this.firstWaveTime = firstWaveTime;
        this.waveTime = waveTime;
        this.waveOneTime = waveOneTime;

        List<string> toRemove = new List<string>();
        foreach (var waveDicItem in waveDic.Keys)
        {
            if (!allWaveDic.ContainsKey(waveDicItem))
                toRemove.Add(waveDicItem);
        }
        for (int i = 0; i < toRemove.Count; i++)
            RemoveEntranceMonster(toRemove[i]);

        if (waveScheduleDic != null)
        {
            List<string> schedRemove = new List<string>();
            foreach (var key in waveScheduleDic.Keys)
            {
                if (!allWaveDic.ContainsKey(key))
                    schedRemove.Add(key);
            }
            for (int i = 0; i < schedRemove.Count; i++)
                waveScheduleDic.Remove(schedRemove[i]);
        }
    }

    public void RemoveEntranceMonster(string entrance)
    {
        waveDic.Remove(entrance);
        if (waveScheduleDic != null)
            waveScheduleDic.Remove(entrance);
    }

    public void RemoveWaveMonster(int entrance, int wave)
    {
        string entKey = (entrance + 1).ToString();
        string waveKey = (wave + 1).ToString();

        if (waveDic != null && waveDic.ContainsKey(entKey))
            waveDic[entKey].Remove(waveKey);
        if (waveScheduleDic != null && waveScheduleDic.ContainsKey(entKey))
            waveScheduleDic[entKey].Remove(waveKey);
    }

    /// <summary>
    /// 获取或创建指定入口指定波次的排期配置（供编辑器使用）。
    /// </summary>
    public WaveScheduleInfo GetOrCreateWaveSchedule(int entrance, int wave)
    {
        if (waveScheduleDic == null)
            waveScheduleDic = new Dictionary<string, Dictionary<string, WaveScheduleInfo>>();

        string entKey = entrance.ToString();
        string waveKey = wave.ToString();

        if (!waveScheduleDic.ContainsKey(entKey))
            waveScheduleDic[entKey] = new Dictionary<string, WaveScheduleInfo>();

        if (!waveScheduleDic[entKey].ContainsKey(waveKey) || waveScheduleDic[entKey][waveKey] == null)
            waveScheduleDic[entKey][waveKey] = new WaveScheduleInfo();

        if (waveScheduleDic[entKey][waveKey].groupList == null)
            waveScheduleDic[entKey][waveKey].groupList = new List<SpawnGroupInfo>();

        return waveScheduleDic[entKey][waveKey];
    }

    /// <summary>
    /// 运行时读取指定入口指定波次的排期：优先使用新版 waveScheduleDic，未配置时自动兼容转换旧版 waveDic。
    /// </summary>
    public WaveScheduleInfo GetRuntimeWaveSchedule(int entrance, int wave)
    {
        string entKey = entrance.ToString();
        string waveKey = wave.ToString();

        if (waveScheduleDic != null &&
            waveScheduleDic.TryGetValue(entKey, out var entSchedules) &&
            entSchedules != null &&
            entSchedules.TryGetValue(waveKey, out var schedule) &&
            schedule != null &&
            schedule.groupList != null &&
            schedule.groupList.Count > 0)
        {
            return schedule;
        }

        // 兼容旧版 waveDic：把旧版怪物列表自动转换为按 waveOneTime 依次刷出的时间轴小组
        if (waveDic != null &&
            waveDic.TryGetValue(entKey, out var entLegacy) &&
            entLegacy != null &&
            entLegacy.TryGetValue(waveKey, out var legacyList) &&
            legacyList != null &&
            legacyList.Count > 0)
        {
            return ConvertLegacyListToSchedule(legacyList, waveOneTime);
        }

        return null;
    }

    public static WaveScheduleInfo ConvertLegacyListToSchedule(List<MonsterInfo> legacyList, float defaultInterval)
    {
        WaveScheduleInfo schedule = new WaveScheduleInfo();
        if (legacyList == null || legacyList.Count == 0)
            return schedule;

        float interval = Mathf.Max(0f, defaultInterval);
        float timeCursor = 0f;

        int i = 0;
        while (i < legacyList.Count)
        {
            MonsterInfo first = legacyList[i];
            if (first == null || string.IsNullOrEmpty(first.resName))
            {
                i++;
                continue;
            }

            // 合并连续相同的怪物为同一小组，保持完全一致的出怪节奏
            int count = 1;
            while (i + count < legacyList.Count &&
                   legacyList[i + count] != null &&
                   legacyList[i + count].resName == first.resName)
            {
                count++;
            }

            schedule.groupList.Add(new SpawnGroupInfo(
                first.resName,
                first.characterName,
                count,
                interval,
                timeCursor));

            timeCursor += count * interval;
            i += count;
        }

        return schedule;
    }

    public bool HasWaveData(int entrance, int wave)
    {
        return GetRuntimeWaveSchedule(entrance, wave) != null;
    }

    public int GetEntranceMaxWave(int entrance)
    {
        string entKey = entrance.ToString();
        int maxWave = 0;

        if (allWaveDic != null && allWaveDic.TryGetValue(entKey, out int configured))
            maxWave = Mathf.Max(maxWave, configured);

        if (waveScheduleDic != null && waveScheduleDic.TryGetValue(entKey, out var entSchedules) && entSchedules != null)
        {
            foreach (string k in entSchedules.Keys)
            {
                if (int.TryParse(k, out int w) && w > maxWave)
                    maxWave = w;
            }
        }

        if (waveDic != null && waveDic.TryGetValue(entKey, out var entLegacy) && entLegacy != null)
        {
            foreach (string k in entLegacy.Keys)
            {
                if (int.TryParse(k, out int w) && w > maxWave)
                    maxWave = w;
            }
        }

        return maxWave;
    }
}
