using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;


public class CreateGeneratorMonster : EditorWindow
{
    static CreateGeneratorMonster window;

    public MonsterGeneratorData monsterGeneratorData;//怪物生成数据
    public MonsterGeneratorInfo monsterGeneratorInfo;//怪物生成单个数据

    public int levelId = 1;//关卡
    public int beforeLevelIndex = 99;//之前关卡数

    public Dictionary<string, int> allWaveDic = new Dictionary<string, int>();//每个入口的多少波数
    int allWave;//当前入口怪物生成总波数
    int beforeEntrance;//之前入口
    int currentEntrance;//当前入口
    string[] entranceCount;//全部入口

    //怪物每波，每波需要出现的怪物进行先进先出
    public MonsterInfo monsterInfo;

    public int firstWaveTime;//首次波数出现时间
    public int waveTime;//波数之间间隔
    public int waveOneTime;//波数内怪物出现间隔


    public int index;
    public string[] nameCount;
    public int currentWave;//当前设置波数
    public string[] waveSelectCount;

    List<ReorderableList> list = new List<ReorderableList>();
    int indexWave = 0;
    string indexName;

    Vector2 ve;

    [MenuItem("编辑器拓展/关卡怪物窗口/创建关卡中怪物数据")]
    public static void Create()
    {
        window = EditorWindow.GetWindow<CreateGeneratorMonster>();
        window.Show();
    }

    private void OnEnable()
    {
        monsterGeneratorData = DataMgr.Instance().MonsterGeneratorData;

        //设置一些固定的值
        if(monsterGeneratorData!= null && monsterGeneratorData.monsterGeneratorInfoList.Count > 0)
        {
            SetMonsterGeneratorInfo(monsterGeneratorData.monsterGeneratorInfoList[levelId - 1]);
            SetEntranceCount(monsterGeneratorData.monsterGeneratorInfoList[levelId - 1]);
            SetWaveSelectCount(monsterGeneratorData.monsterGeneratorInfoList[levelId - 1]);
        }


        SetMonsterName();
    }

    private void OnGUI()
    {
        levelId = EditorGUILayout.IntField("关卡", levelId);
        if(entranceCount != null&& entranceCount.Length > 0)
        {
            currentEntrance = EditorGUILayout.Popup("入口", currentEntrance, entranceCount);
            allWave = EditorGUILayout.IntField("怪物生成总波数", allWave);

        }

        firstWaveTime = EditorGUILayout.IntField("首波出现时间", firstWaveTime);
        waveTime = EditorGUILayout.IntField("波数之间间隔", waveTime);
        waveOneTime = EditorGUILayout.IntField("波数内怪物出现间隔", waveOneTime);

        //更换关卡
        if(beforeLevelIndex != levelId)
            ChangeLevelId();
        if (beforeEntrance != currentEntrance)
            ChangeEntrance();


        GUILayout.Space(10);
        if (GUILayout.Button("保存关卡数据"))
        {
            RemoveMoreWave();
            SetReorderableList();

            //单个怪物生成数据 = new 一个数据
            monsterGeneratorInfo = new MonsterGeneratorInfo(levelId, allWaveDic, firstWaveTime, waveTime, waveOneTime);  

            SetEntranceCount(monsterGeneratorInfo);
            SetWaveSelectCount(monsterGeneratorInfo);

            monsterGeneratorData.AddMonsterGeneratorInfo(levelId, monsterGeneratorInfo);

            monsterGeneratorData.ChangeMonsterGeneratorInfo(levelId, allWaveDic, firstWaveTime, waveTime, waveOneTime);

            monsterGeneratorInfo = DataMgr.Instance().GetMonsterGeneratorInfo(levelId);

            DataMgr.Instance().SaveMonsterGeneratorData(monsterGeneratorData);
        }

        GUILayout.Space(10);

        if(waveSelectCount!= null && waveSelectCount.Length > 0)
            currentWave = EditorGUILayout.Popup(new GUIContent("当前怪物波数"), currentWave ,waveSelectCount);

        if(nameCount.Length > 0)
            index = EditorGUILayout.Popup("添加哪个怪物", index, nameCount);

        GUILayout.Space(10);

        if (GUILayout.Button(new GUIContent("添加怪物")))
        {
            if (monsterGeneratorInfo == null)
                return;
            //得到怪物数据
            monsterInfo = DataMgr.Instance().GetMonsterInfo(nameCount[index]);

            //并且添加到怪物生成数据中
            monsterGeneratorData.AddMonsterGeneratorInfo(levelId,currentEntrance+1, currentWave + 1, monsterGeneratorInfo, monsterInfo);
            //序列化
            DataMgr.Instance().SaveMonsterGeneratorData(monsterGeneratorData);

            SetReorderableList();
        }


        GUILayout.Space(10);


        if (list.Count <= 0)
            return;


        ve = EditorGUILayout.BeginScrollView(ve, false, true, GUILayout.Width(Screen.width));

        for (int i = 0; i < list.Count; i++)
        {
            list[i].DoLayoutList();

            GUILayout.Space(10);
        }
        EditorGUILayout.EndScrollView();

    }

    /// <summary>
    /// 移除多的波数
    /// </summary>
    private void RemoveMoreWave()
    {

        if (monsterGeneratorInfo == null)
            return;
        for (int i = 0; i < allWaveDic[(currentEntrance + 1).ToString()]; i++)
        {
            if (monsterGeneratorInfo.waveDic.ContainsKey((allWave + 1).ToString()))
            {
                allWaveDic.Remove((allWave + 1).ToString());
                monsterGeneratorInfo.RemoveWaveMonster(currentEntrance,allWave);
            }
        }

        allWaveDic[(currentEntrance + 1).ToString()] = allWave;
    }

    private void DrawNameElement(Rect rect, int index, bool isActive, bool isFocused)
    {

        if ((index == 0) || !monsterGeneratorInfo.waveDic[(currentEntrance + 1).ToString()].ContainsKey(indexWave.ToString()))
        {
            do
            {
                indexWave++;
                if (indexWave >= allWaveDic[(currentEntrance + 1).ToString()] + 1 && !monsterGeneratorInfo.waveDic[(currentEntrance + 1).ToString()].ContainsKey(indexWave.ToString()))
                {
                    indexWave = 1;

                    break;
                }

            } while (!monsterGeneratorInfo.waveDic[(currentEntrance + 1).ToString()].ContainsKey(indexWave.ToString()));

        }
        if (monsterGeneratorInfo.waveDic.Count > 0 && indexWave <= allWave && index < monsterGeneratorInfo.waveDic[(currentEntrance + 1).ToString()][indexWave.ToString()].Count)
            indexName = monsterGeneratorInfo.waveDic[(currentEntrance + 1).ToString()][indexWave.ToString()][index].characterName;


        rect.y += 2;
        rect.height = EditorGUIUtility.singleLineHeight;


        EditorGUI.HelpBox(rect, "", MessageType.None);//每条数据的背景盒子
        EditorGUI.LabelField(rect, indexName);//列表中显示的名字
        GUI.backgroundColor = Color.white;//－背景
    }


    public void SetReorderableList()
    {

        list.Clear();
        indexWave = 0;

        string entrance = (currentEntrance + 1).ToString();

        if (monsterGeneratorInfo == null || allWaveDic[entrance] <= 0)
            return;
        int j =0;

        //遍历怪物生成数据中的所有波数
        for (int i = 1; i <= allWaveDic[entrance]; i++)
        {
            if (!monsterGeneratorInfo.waveDic.ContainsKey(entrance) || !monsterGeneratorInfo.waveDic[entrance].ContainsKey(i.ToString()) || monsterGeneratorInfo.waveDic[entrance][i.ToString()].Count <= 0)
                continue;

            int index = i;

            list.Add(new ReorderableList(monsterGeneratorInfo.waveDic[entrance][i.ToString()], typeof(MonsterInfo), true, true, false, false));

            list[j].drawElementCallback += DrawNameElement;
            list[j].drawHeaderCallback += (Rect rect) =>
            {
                GUI.Label(rect,"第"+ (currentEntrance+1) + "个入口，第"+ index.ToString()+"波");
            };

            j++;
        }
    }

    void ChangeLevelId()
    {
        beforeLevelIndex = levelId;

        //当前关卡的怪物生成数据
        monsterGeneratorInfo = DataMgr.Instance().GetMonsterGeneratorInfo(levelId);
        //设置怪物生成数据
        SetMonsterGeneratorInfo(monsterGeneratorInfo);
        //刷新名字列表
        SetReorderableList();
        //怪物入口数量
        SetEntranceCount(monsterGeneratorInfo);
        //设置波数选择
        SetWaveSelectCount(monsterGeneratorInfo);
    }
    void ChangeEntrance()
    {
        beforeEntrance = currentEntrance;
        allWave = allWaveDic[(currentEntrance+1).ToString()];
        //设置选择波数
        SetWaveSelectCount(monsterGeneratorInfo);
        SetReorderableList();

    }

    void SetMonsterGeneratorInfo(MonsterGeneratorInfo monsterGeneratorInfo)
    {
        if (monsterGeneratorInfo == null)
            return;
        firstWaveTime = monsterGeneratorInfo.firstWaveTime;
        waveTime = monsterGeneratorInfo.waveTime;
        waveOneTime = monsterGeneratorInfo.waveOneTime;
    }
    /// <summary>
    /// 设置怪物名字
    /// </summary>
    void SetMonsterName()
    {
        //所有怪物数据
        List<MonsterInfo> allMonsterInfo = DataMgr.Instance().GetAllMonsterInfo();

        nameCount = new string[allMonsterInfo.Count];

        //如果nameCount没有数据，就说明没有任何的怪物数据，然后直接退出
        if (nameCount.Length <= 0)
        {
            Debug.LogError("并没有任何怪物数据");
            return;
        }
        //遍历所有怪物数据，取出名字放入
        for (int i = 0; i < allMonsterInfo.Count; i++)
        {
            nameCount[i] = allMonsterInfo[i].characterName;
        }
    }

    /// <summary>
    /// 设置入口数量
    /// </summary>
    /// <param name="monsterGeneratorInfo"></param>
    void SetEntranceCount(MonsterGeneratorInfo monsterGeneratorInfo)
    {
        int count = DataMgr.Instance().GetLevelInfo(levelId).startPosList.Count;

        entranceCount = new string[count];

        for (int i = 1; i <= entranceCount.Length; i++)
        {
            entranceCount[i - 1] = i.ToString();
            if (!allWaveDic.ContainsKey(i.ToString()))
                allWaveDic.Add(i.ToString(), 0);
        }


        if (monsterGeneratorInfo == null)
            return;

        allWaveDic = monsterGeneratorInfo.allWaveDic;

        if(allWaveDic.Count > count)
        {
            int co = allWaveDic.Count - count;
            for (int i = 0; i < co; i++)
            {
                allWaveDic.Remove((allWaveDic.Count-i).ToString());
            }
        }

        for (int i = 1; i <= count; i++)
        {
            if (!monsterGeneratorInfo.allWaveDic.ContainsKey(i.ToString()))
            {
                if (!allWaveDic.ContainsKey(i.ToString()))
                    allWaveDic.Add(i.ToString(), 0);
            }
        }

        allWave = allWaveDic[(currentEntrance + 1).ToString()];
    }

    /// <summary>
    /// 设置选择波数
    /// </summary>
    /// <param name="monsterGeneratorInfo"></param>
    void SetWaveSelectCount(MonsterGeneratorInfo monsterGeneratorInfo)
    {
        if (monsterGeneratorInfo == null || monsterGeneratorInfo.allWaveDic.Count <= 0)
            return;
        waveSelectCount = new string[monsterGeneratorInfo.allWaveDic[(currentEntrance + 1).ToString()]];
        for (int i = 1; i <= monsterGeneratorInfo.allWaveDic[(currentEntrance + 1).ToString()]; i++)
        {
            waveSelectCount[i - 1] = i.ToString();
        }
    }
}
