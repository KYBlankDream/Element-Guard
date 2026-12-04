using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterGenerator : SingleMono<MonsterGenerator>
{
    public List<CellVector> spawnPosList; // 怪物生成格子

    public Dictionary<string, int> alllWaveDic; // 每个入口的怪物生成波数

    // 保留旧字段兼容外部引用
    public Dictionary<int, Dictionary<int, Queue>> waveDic = new Dictionary<int, Dictionary<int, Queue>>();

    public int firstWaveTime; // 默认首次波次出现时间
    public int waveTime;      // 默认波次之间间隔
    public int waveOneTime;   // 默认旧版波次内怪物出现间隔

    public MonsterGeneratorInfo monsterGeneratorInfo;

    private int levelId;

    private List<List<Cell>> shortesPathList = new List<List<Cell>>();
    private readonly List<MonsterGeneratorTip> allTips = new List<MonsterGeneratorTip>();

    // 各入口独立的当前波次与刷怪状态（不再强制所有入口同步等待）
    private readonly Dictionary<int, int> entranceCurrentWaveDic = new Dictionary<int, int>();
    private readonly Dictionary<int, bool> entranceSpawningDic = new Dictionary<int, bool>();

    public override void Awake()
    {
        base.Awake();
        levelId = LevelMgr.Instance().levelId;
        this.monsterGeneratorInfo = DataMgr.Instance().GetMonsterGeneratorInfo(levelId);

        spawnPosList = LevelMgr.Instance().startPosList;
        SetShortesPath();

        if (monsterGeneratorInfo == null)
            return;

        alllWaveDic = monsterGeneratorInfo.allWaveDic;
        firstWaveTime = monsterGeneratorInfo.firstWaveTime;
        waveTime = monsterGeneratorInfo.waveTime;
        waveOneTime = monsterGeneratorInfo.waveOneTime;

        int entranceCount = spawnPosList != null ? spawnPosList.Count : 0;
        for (int e = 1; e <= entranceCount; e++)
        {
            entranceCurrentWaveDic[e] = 1;
            entranceSpawningDic[e] = false;
        }
    }

    /// <summary>
    /// 设置最短路径
    /// </summary>
    public void SetShortesPath()
    {
        shortesPathList = LevelMgr.Instance().GetShortesPath();
        CurrentSceneMonsterResetPath();
    }

    /// <summary>
    /// 当前场景中怪物重新设置路径
    /// </summary>
    public void CurrentSceneMonsterResetPath()
    {
        if (LevelMgr.Instance().CurrentMonsterNum > 0)
        {
            Monster[] monsterArray = FindObjectsByType<Monster>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            for (int i = 0; i < monsterArray.Length; i++)
            {
                monsterArray[i].GetPath();
            }
        }
    }

    public void AddAllTips(MonsterGeneratorTip tip)
    {
        if (tip == null)
            return;

        if (!allTips.Contains(tip))
            allTips.Add(tip);

        // 若该入口第 1 波配置了自定义倒计时(waveDelay > 0)，则自动进入独立倒计时；否则保持等待玩家点击
        if (monsterGeneratorInfo != null)
        {
            WaveScheduleInfo firstWave = monsterGeneratorInfo.GetRuntimeWaveSchedule(tip.entrance, 1);
            if (firstWave == null)
            {
                tip.ShowHide(false);
            }
            else if (firstWave.waveDelay > 0.0)
            {
                tip.SetSecond((float)firstWave.waveDelay);
            }
        }
    }

    public int GetEntranceCurrentWave(int entrance)
    {
        return entranceCurrentWaveDic.TryGetValue(entrance, out int w) ? w : 1;
    }

    public float GetWaveDelay(int entrance, int wave)
    {
        if (monsterGeneratorInfo != null)
        {
            WaveScheduleInfo schedule = monsterGeneratorInfo.GetRuntimeWaveSchedule(entrance, wave);
            if (schedule != null && schedule.waveDelay >= 0.0)
                return (float)schedule.waveDelay;
        }
        return wave <= 1 ? firstWaveTime : waveTime;
    }

    /// <summary>
    /// 开始指定入口的当前波次刷怪（各入口完全独立运行，互不阻塞）。
    /// </summary>
    public void StartGenerator(int entrance, MonsterGeneratorTip tipComp, bool isPoint)
    {
        if (monsterGeneratorInfo == null)
            return;

        if (entranceSpawningDic.TryGetValue(entrance, out bool spawning) && spawning)
            return;

        int wave = GetEntranceCurrentWave(entrance);
        WaveScheduleInfo schedule = monsterGeneratorInfo.GetRuntimeWaveSchedule(entrance, wave);
        if (schedule == null || schedule.groupList == null || schedule.groupList.Count == 0)
        {
            if (tipComp != null)
                tipComp.ShowHide(false);
            return;
        }

        if (isPoint && tipComp != null)
        {
            tipComp.ShowHide(false); // 仅隐藏当前入口的提示图标，不影响其他入口独立倒计时
        }

        StartCoroutine(SpawnWaveCoroutine(entrance, wave, schedule, tipComp));
    }

    private IEnumerator SpawnWaveCoroutine(int entrance, int wave, WaveScheduleInfo schedule, MonsterGeneratorTip tipComp)
    {
        entranceSpawningDic[entrance] = true;

        int remainingGroups = 0;
        for (int i = 0; i < schedule.groupList.Count; i++)
        {
            SpawnGroupInfo group = schedule.groupList[i];
            if (group == null || string.IsNullOrEmpty(group.monsterResName) || group.count <= 0)
                continue;

            remainingGroups++;
            StartCoroutine(SpawnGroupCoroutine(entrance, group, () => remainingGroups--));
        }

        // 等待本入口当前波次的全部小组刷怪完毕（不等待其他入口）
        while (remainingGroups > 0)
        {
            yield return null;
        }

        entranceSpawningDic[entrance] = false;
        int nextWave = wave + 1;
        entranceCurrentWaveDic[entrance] = nextWave;

        // 仅为本入口安排下一波独立倒计时
        WaveScheduleInfo nextSchedule = monsterGeneratorInfo.GetRuntimeWaveSchedule(entrance, nextWave);
        if (nextSchedule != null && nextSchedule.groupList != null && nextSchedule.groupList.Count > 0)
        {
            float delay = nextSchedule.waveDelay >= 0.0 ? (float)nextSchedule.waveDelay : waveTime;
            MonsterGeneratorTip targetTip = tipComp ?? FindTipByEntrance(entrance);
            if (targetTip != null)
            {
                if (delay <= 0f)
                {
                    StartGenerator(entrance, targetTip, false);
                }
                else
                {
                    targetTip.SetSecond(delay);
                }
            }
        }
    }

    private IEnumerator SpawnGroupCoroutine(int entrance, SpawnGroupInfo group, System.Action onGroupFinished)
    {
        if (group.startTimeOffset > 0.0)
            yield return new WaitForSeconds((float)group.startTimeOffset);

        float interval = Mathf.Max(0f, (float)group.spawnInterval);

        for (int i = 0; i < group.count; i++)
        {
            if (shortesPathList != null && entrance - 1 >= 0 && entrance - 1 < shortesPathList.Count)
            {
                List<Cell> path = shortesPathList[entrance - 1];
                if (path != null && path.Count > 0)
                {
                    SpawnMgr.Instance().SpawnMonster(
                        entrance,
                        new List<Cell>(path),
                        Consts.Res_Monster + group.monsterResName);
                }
            }

            // interval == 0 表示本组所有怪物同时齐出
            if (interval > 0f && i + 1 < group.count)
                yield return new WaitForSeconds(interval);
        }

        onGroupFinished?.Invoke();
    }

    private MonsterGeneratorTip FindTipByEntrance(int entrance)
    {
        for (int i = 0; i < allTips.Count; i++)
        {
            if (allTips[i] != null && allTips[i].entrance == entrance)
                return allTips[i];
        }
        return null;
    }
}
