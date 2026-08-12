using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

public class GeneratorMonsterList : EditorWindow
{
    MonsterGeneratorData monsterGeneratorData;
    MonsterGeneratorInfo monsterGeneratorInfo;

    List<LevelInfo> levelInfoList;
    public int levelIndex;
    int beforeLevelIndex =1;

    int currentWave;
    int beforeWave;

    int beforeEntrance;//之前人口
    int currentEntrance;//当前入口
    int allWave;//当前入口的波数
    Dictionary<string, Dictionary<string, List<MonsterInfo>>> waveDic;

    string[] levelNameCount;
    string[] entranceCount;
    string[] waveCount;

    private ReorderableList list;

    Vector2 ve;

    [MenuItem("编辑器拓展/关卡怪物窗口/怪物生成列表")]
    public static void Create()
    {
        GeneratorMonsterList generatorMonsterList = EditorWindow.GetWindow<GeneratorMonsterList>();
        generatorMonsterList.Show();
    }

    private void OnEnable()
    {
        monsterGeneratorData = DataMgr.Instance().MonsterGeneratorData;
        levelInfoList = DataMgr.Instance().GetAllLevelInfo();


        if (monsterGeneratorData.monsterGeneratorInfoList.Count <= 0)
        {
            Debug.LogError("并没有添加任何关卡中的怪物生成信息");
            return;
        }

        //怪物生成数据 = 该关卡的数据
        monsterGeneratorInfo = monsterGeneratorData.monsterGeneratorInfoList[levelIndex];

        SetNameCount();
        SetEntranceCount();
    }

    private void OnGUI()
    {
        if (monsterGeneratorData.monsterGeneratorInfoList.Count <= 0)
            return;


        EditorGUIUtility.labelWidth = 100;


        //哪个关卡
        levelIndex = EditorGUILayout.Popup("查看哪个关卡的怪物生成数据：", levelIndex, levelNameCount);
        //当前入口
        currentEntrance = EditorGUILayout.Popup("查看哪个入口：", currentEntrance, entranceCount);

        if (monsterGeneratorData.monsterGeneratorInfoList.Count <= 0)
            return;




        //如果之前关卡索引 ！= 当前关卡索引，才进入
        if (beforeLevelIndex != levelIndex)
        {
            beforeLevelIndex = levelIndex;
            //怪物生成数据 = 该关卡的数据
            monsterGeneratorInfo = monsterGeneratorData.monsterGeneratorInfoList[levelIndex];

            waveDic = monsterGeneratorData.monsterGeneratorInfoList[levelIndex].waveDic;

            SetEntranceCount();

            SetWaveCount();

            SetList();
        }

        if(beforeEntrance != currentEntrance)
        {
            beforeEntrance = currentEntrance;
            SetWaveCount();
            SetList();
        }

        //当前波数
        currentWave = EditorGUILayout.Popup("查看哪个波数的怪物生成数据：", currentWave, waveCount);

        if (GUILayout.Button("删除该波的数据"))
        {
            if (EditorUtility.DisplayDialogComplex("", "确定删除", "是", "取消", "否") == 0)
            {
                monsterGeneratorInfo.RemoveWaveMonster(currentEntrance,currentWave);
                DataMgr.Instance().SaveMonsterGeneratorData(monsterGeneratorData);

                SetList();
            }
        }
        if (GUILayout.Button("删除该关卡的数据"))
        {
            if (EditorUtility.DisplayDialogComplex("", "确定删除", "是", "取消", "否") == 0)
            {
                monsterGeneratorData.RemoveMonsterGeneratorInfo(levelIndex);
                DataMgr.Instance().SaveMonsterGeneratorData(monsterGeneratorData);
                levelIndex = monsterGeneratorData.monsterGeneratorInfoList.Count - 1;

                SetNameCount();
                SetList();
            }
        }

        GUILayout.Space(10);

        if (!waveDic.ContainsKey((currentEntrance + 1).ToString()))
            return;
        if (!waveDic[(currentEntrance +1).ToString()].ContainsKey((currentWave +1).ToString()))
            return;

        if(beforeWave!= currentWave + 1)
        {
            beforeWave = currentWave + 1;
            SetList();
        }


        ve = EditorGUILayout.BeginScrollView(ve, false, true, GUILayout.Width(Screen.width));

        list.DoLayoutList();

        EditorGUILayout.EndScrollView();
    }



    private void DrawNameElement(Rect rect, int index, bool isActive, bool isFocused)
    {
        string indexName = monsterGeneratorInfo.waveDic[(currentEntrance+1).ToString()][(currentWave+1).ToString()][index].characterName;

        rect.y += 2;
        rect.height = EditorGUIUtility.singleLineHeight;


        EditorGUI.HelpBox(rect, "", MessageType.None);//每条数据的背景盒子
        EditorGUI.LabelField(rect, indexName);//列表中显示的名字
        GUI.backgroundColor = Color.white;//－背景
    }

    void SetList()
    {
        string entrance = (currentEntrance + 1).ToString();
        string wave = (currentWave + 1).ToString();

        list = new ReorderableList(waveDic[entrance][wave], typeof(MonsterInfo), true, false, false, true);
        if (list != null)
            list.drawElementCallback += DrawNameElement;
    }

    void SetNameCount()
    {
        //添加关卡名字数组
        levelNameCount = new string[monsterGeneratorData.monsterGeneratorInfoList.Count];
        for (int i = 0; i < monsterGeneratorData.monsterGeneratorInfoList.Count; i++)
        {
            levelNameCount[i] = levelInfoList[i].levelName;

        }
    }

    void SetEntranceCount()
    {
        //添加入口数组
        entranceCount = new string[monsterGeneratorInfo.allWaveDic.Count];
        for (int i = 1; i <= entranceCount.Length; i++)
        {
            entranceCount[i - 1] = i.ToString();
        }
        currentEntrance = 0;
    }
    void SetWaveCount()
    {
        //添加波数数组
        waveCount = new string[monsterGeneratorInfo.allWaveDic[(currentEntrance + 1).ToString()]];
        //所有波数 = 数据中的波数，并且添加在waveCount数组中，用于设置当前波数的列表
        allWave = monsterGeneratorInfo.allWaveDic[(currentEntrance + 1).ToString()];
        for (int i = 1; i <= allWave; i++)
        {
            waveCount[i - 1] = i.ToString();
        }
        currentWave = 0;
    }

    private void OnDisable()
    {
        DataMgr.Instance().SaveMonsterGeneratorData(monsterGeneratorData);
    }
}
