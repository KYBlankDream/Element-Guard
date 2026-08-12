using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class MonsterList : EditorWindow
{
    List<MonsterInfo> monsterInfoList;

    Vector2 ve;

    private GUIStyle labelStyle = new GUIStyle(); // 用于存储自定义样式

    [MenuItem("编辑器拓展/关卡怪物窗口/怪物列表")]
    public static void Create()
    {
        //打开怪物列表
        MonsterList monsterList = EditorWindow.GetWindow<MonsterList>();
        monsterList.Show();
    }

    private void OnEnable()
    {
        monsterInfoList = DataMgr.Instance().GetAllMonsterInfo();

        labelStyle.fontSize = 20;
        labelStyle.fontStyle = FontStyle.Bold;
        labelStyle.normal.textColor = Color.red;
    }

    private void OnGUI()
    {
        if (monsterInfoList == null || monsterInfoList.Count <= 0)
            return;

        ve = EditorGUILayout.BeginScrollView(ve, true, true, GUILayout.Width(Screen.width), GUILayout.Height(Screen.height - 20)); //开启滚动视图


        GUILayout.BeginHorizontal();
        EditorGUIUtility.labelWidth = 100;
        
        for (int i = 0; i < monsterInfoList.Count; i++)
        {
            

            GUILayout.BeginVertical();
            EditorGUILayout.LabelField(monsterInfoList[i].characterName, labelStyle, GUILayout.Width(300));
            ChineseDisplayField.Instance().DrawFields(monsterInfoList[i]);
            if(GUILayout.Button("在入口生成"))
                SpawnMgr.Instance().SpawnMonster(0, LevelMgr.Instance().GetShortesPath()[0], Consts.Res_Monster + monsterInfoList[i].resName);
            GUILayout.EndVertical(); 
        }
        GUILayout.EndHorizontal();

        if (GUILayout.Button("保存修改"))
            DataMgr.Instance().SaveMonsterData(monsterInfoList);

        EditorGUILayout.EndScrollView(); //结束滚动视图
    }
}
