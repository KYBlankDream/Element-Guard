using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 关卡怪物波次编辑器（方案 A — 时间轴小组刷怪 + 多入口独立波次）：
/// - 每个入口独立配置总波数、各波独立倒计时(waveDelay)与多个并行/时间轴刷怪小组(SpawnGroupInfo)；
/// - 每个小组支持配置：怪物类型、数量、组内间隔（0 = 同时齐出）、相对本波开始延迟(startTimeOffset)；
/// - 100% 兼容旧版 MonsterGeneratorData.json，支持一键将旧版怪物列表导入为时间轴小组。
/// </summary>
public class CreateGeneratorMonster : EditorWindow
{
    private MonsterGeneratorData monsterGeneratorData;
    private MonsterGeneratorInfo monsterGeneratorInfo;

    private int levelId = 1;
    private int loadedLevelId = -1;

    private int currentEntrance = 1; // 1-based
    private int entranceTotalCount = 1;
    private int currentWave = 1;     // 1-based
    private int currentEntranceMaxWaves = 3;

    private int firstWaveTime = 3;
    private int waveTime = 5;
    private int waveOneTime = 2;

    private List<MonsterInfo> allMonsterInfos = new List<MonsterInfo>();
    private string[] monsterNames = new string[0];

    private Vector2 scrollPos;

    [MenuItem("编辑器拓展/关卡怪物窗口/创建关卡中怪物数据")]
    public static void Create()
    {
        CreateGeneratorMonster window = EditorWindow.GetWindow<CreateGeneratorMonster>("关卡怪物波次编辑");
        window.minSize = new Vector2(640f, 520f);
        window.Show();
    }

    private void OnEnable()
    {
        monsterGeneratorData = DataMgr.Instance().MonsterGeneratorData;
        LoadMonsterChoices();
        LoadLevel(levelId);
    }

    private void LoadMonsterChoices()
    {
        allMonsterInfos.Clear();
        List<MonsterInfo> list = DataMgr.Instance().GetAllMonsterInfo();
        if (list != null)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null && !string.IsNullOrEmpty(list[i].resName))
                    allMonsterInfos.Add(list[i]);
            }
        }

        monsterNames = new string[allMonsterInfos.Count];
        for (int i = 0; i < allMonsterInfos.Count; i++)
        {
            monsterNames[i] = string.IsNullOrEmpty(allMonsterInfos[i].characterName)
                ? allMonsterInfos[i].resName
                : allMonsterInfos[i].characterName;
        }
    }

    private void LoadLevel(int targetLevelId)
    {
        loadedLevelId = targetLevelId;
        monsterGeneratorInfo = DataMgr.Instance().GetMonsterGeneratorInfo(targetLevelId);

        LevelInfo lvInfo = DataMgr.Instance().GetLevelInfo(targetLevelId);
        entranceTotalCount = (lvInfo != null && lvInfo.startPosList != null && lvInfo.startPosList.Count > 0)
            ? lvInfo.startPosList.Count
            : 1;

        if (monsterGeneratorInfo != null)
        {
            firstWaveTime = monsterGeneratorInfo.firstWaveTime;
            waveTime = monsterGeneratorInfo.waveTime;
            waveOneTime = monsterGeneratorInfo.waveOneTime;
        }
        else
        {
            firstWaveTime = 3;
            waveTime = 5;
            waveOneTime = 2;
        }

        currentEntrance = Mathf.Clamp(currentEntrance, 1, entranceTotalCount);
        SyncEntranceWaveCount();
    }

    private void SyncEntranceWaveCount()
    {
        if (monsterGeneratorInfo != null)
        {
            int maxW = monsterGeneratorInfo.GetEntranceMaxWave(currentEntrance);
            currentEntranceMaxWaves = Mathf.Max(1, maxW);
        }
        else
        {
            currentEntranceMaxWaves = 3;
        }
        currentWave = Mathf.Clamp(currentWave, 1, currentEntranceMaxWaves);
    }

    private void EnsureMonsterGeneratorInfo()
    {
        if (monsterGeneratorInfo != null)
            return;

        Dictionary<string, int> allWaveDic = new Dictionary<string, int>();
        for (int e = 1; e <= entranceTotalCount; e++)
            allWaveDic[e.ToString()] = currentEntranceMaxWaves;

        monsterGeneratorInfo = new MonsterGeneratorInfo(levelId, allWaveDic, firstWaveTime, waveTime, waveOneTime);
        monsterGeneratorData.AddMonsterGeneratorInfo(levelId, monsterGeneratorInfo);
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(6f);
        EditorGUILayout.LabelField("关卡怪物波次编辑器（多入口独立波次 + 时间轴小组刷怪）", EditorStyles.boldLabel);

        // 1. 关卡 & 全局默认时间
        EditorGUILayout.BeginVertical("box");
        int newLevelId = EditorGUILayout.IntField("关卡 ID", levelId);
        if (newLevelId < 1) newLevelId = 1;
        if (newLevelId != loadedLevelId)
        {
            levelId = newLevelId;
            LoadLevel(levelId);
        }

        EditorGUILayout.BeginHorizontal();
        firstWaveTime = Mathf.Max(0, EditorGUILayout.IntField("默认首波倒计时(s)", firstWaveTime));
        waveTime = Mathf.Max(0, EditorGUILayout.IntField("默认波间间隔(s)", waveTime));
        waveOneTime = Mathf.Max(0, EditorGUILayout.IntField("旧版默认单怪间隔(s)", waveOneTime));
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space(6f);

        // 2. 入口切换 & 当前入口总波数
        EditorGUILayout.BeginVertical("box");
        string[] entLabels = new string[entranceTotalCount];
        for (int e = 0; e < entranceTotalCount; e++)
            entLabels[e] = $"入口 {e + 1}";

        int newEntIdx = EditorGUILayout.Popup("选择出生入口（各入口波次完全独立）", currentEntrance - 1, entLabels);
        if (newEntIdx + 1 != currentEntrance)
        {
            currentEntrance = newEntIdx + 1;
            SyncEntranceWaveCount();
        }

        int newMaxWaves = Mathf.Max(1, EditorGUILayout.IntField($"入口 {currentEntrance} 总波数", currentEntranceMaxWaves));
        if (newMaxWaves != currentEntranceMaxWaves)
        {
            currentEntranceMaxWaves = newMaxWaves;
            currentWave = Mathf.Clamp(currentWave, 1, currentEntranceMaxWaves);
            EnsureMonsterGeneratorInfo();
            monsterGeneratorInfo.allWaveDic[currentEntrance.ToString()] = currentEntranceMaxWaves;
        }

        // 波次选择条
        string[] waveLabels = new string[currentEntranceMaxWaves];
        for (int w = 0; w < currentEntranceMaxWaves; w++)
            waveLabels[w] = $"第 {w + 1} 波";

        currentWave = EditorGUILayout.Popup($"编辑 入口 {currentEntrance} 的波次", currentWave - 1, waveLabels) + 1;
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space(6f);

        EnsureMonsterGeneratorInfo();
        WaveScheduleInfo schedule = monsterGeneratorInfo.GetOrCreateWaveSchedule(currentEntrance, currentWave);

        // 3. 本波独立倒计时 + 小组列表
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField($"入口 {currentEntrance} — 第 {currentWave} 波排期设置", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();
        schedule.waveDelay = EditorGUILayout.DoubleField("本波独立倒计时(s，-1=用默认)", schedule.waveDelay);
        if (GUILayout.Button("设为默认(-1)", GUILayout.Width(96f)))
            schedule.waveDelay = -1.0;
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.HelpBox(
            "说明：第 1 波填 -1 表示等待玩家点击眼睛图标开始；填 >0（如入口2填 20）表示开局自动独立倒计时。\n" +
            "每个小组按【延迟开始(s)】并行执行；【组内间隔(s)】填 0 表示本组怪物同时齐出！",
            MessageType.Info);

        EditorGUILayout.Space(4f);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("+ 添加刷怪小组", GUILayout.Height(28f)))
        {
            string defaultRes = allMonsterInfos.Count > 0 ? allMonsterInfos[0].resName : "僵尸";
            string defaultName = monsterNames.Length > 0 ? monsterNames[0] : defaultRes;
            schedule.groupList.Add(new SpawnGroupInfo(defaultRes, defaultName, 3, 1.0f, 0f));
        }

        if (GUILayout.Button("从旧版列表导入本波", GUILayout.Width(160f), GUILayout.Height(28f)))
        {
            ImportLegacyWaveToSchedule(schedule);
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(6f);

        // 表头
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("怪物类型", EditorStyles.miniBoldLabel, GUILayout.Width(140f));
        GUILayout.Label("数量", EditorStyles.miniBoldLabel, GUILayout.Width(64f));
        GUILayout.Label("组内间隔(s,0=齐出)", EditorStyles.miniBoldLabel, GUILayout.Width(125f));
        GUILayout.Label("延迟开始(s)", EditorStyles.miniBoldLabel, GUILayout.Width(95f));
        GUILayout.Label("操作", EditorStyles.miniBoldLabel, GUILayout.Width(60f));
        EditorGUILayout.EndHorizontal();

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos, GUILayout.MinHeight(180f));
        for (int i = 0; i < schedule.groupList.Count; i++)
        {
            SpawnGroupInfo grp = schedule.groupList[i];
            EditorGUILayout.BeginHorizontal("box");

            int mIdx = FindMonsterIndex(grp.monsterResName);
            int newMIdx = EditorGUILayout.Popup(mIdx, monsterNames, GUILayout.Width(136f));
            if (newMIdx >= 0 && newMIdx < allMonsterInfos.Count)
            {
                grp.monsterResName = allMonsterInfos[newMIdx].resName;
                grp.monsterDisplayName = monsterNames[newMIdx];
            }

            grp.count = Mathf.Max(1, EditorGUILayout.IntField(grp.count, GUILayout.Width(60f)));
            grp.spawnInterval = System.Math.Max(0.0, EditorGUILayout.DoubleField(grp.spawnInterval, GUILayout.Width(120f)));
            grp.startTimeOffset = System.Math.Max(0.0, EditorGUILayout.DoubleField(grp.startTimeOffset, GUILayout.Width(90f)));

            if (GUILayout.Button("删除", GUILayout.Width(54f)))
            {
                schedule.groupList.RemoveAt(i);
                EditorGUILayout.EndHorizontal();
                break;
            }

            EditorGUILayout.EndHorizontal();
        }
        EditorGUILayout.EndScrollView();
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space(8f);

        if (GUILayout.Button("保存关卡怪物数据到 MonsterGeneratorData.json", GUILayout.Height(36f)))
        {
            SaveAll();
        }
    }

    private int FindMonsterIndex(string resName)
    {
        for (int i = 0; i < allMonsterInfos.Count; i++)
        {
            if (allMonsterInfos[i].resName == resName)
                return i;
        }
        return 0;
    }

    private void ImportLegacyWaveToSchedule(WaveScheduleInfo targetSchedule)
    {
        if (monsterGeneratorInfo == null || monsterGeneratorInfo.waveDic == null)
            return;

        string entKey = currentEntrance.ToString();
        string waveKey = currentWave.ToString();
        if (!monsterGeneratorInfo.waveDic.TryGetValue(entKey, out var entDict) ||
            !entDict.TryGetValue(waveKey, out var legacyList) ||
            legacyList == null || legacyList.Count == 0)
        {
            EditorUtility.DisplayDialog("提示", $"入口 {currentEntrance} 第 {currentWave} 波没有旧版怪物列表数据。", "确定");
            return;
        }

        WaveScheduleInfo converted = MonsterGeneratorInfo.ConvertLegacyListToSchedule(legacyList, waveOneTime);
        targetSchedule.groupList = converted.groupList;
    }

    private void SaveAll()
    {
        EnsureMonsterGeneratorInfo();
        monsterGeneratorInfo.firstWaveTime = firstWaveTime;
        monsterGeneratorInfo.waveTime = waveTime;
        monsterGeneratorInfo.waveOneTime = waveOneTime;
        monsterGeneratorInfo.allWaveDic[currentEntrance.ToString()] = currentEntranceMaxWaves;

        DataMgr.Instance().SaveMonsterGeneratorData(monsterGeneratorData);
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("保存成功", $"已保存关卡 {levelId}（入口 {currentEntrance} 第 {currentWave} 波等）的怪物排期数据！", "确定");
    }
}
