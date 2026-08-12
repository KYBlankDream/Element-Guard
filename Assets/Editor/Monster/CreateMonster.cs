using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class CreateMonster : EditorWindow
{
    static CreateMonster window;

    MonsterInfo monsterInfo;
    public List<MonsterInfo> monsterInfoList;


    string[] nameCount;
    int lookMonsterInfoIndex;
    int beforeId = 1;

    [MenuItem("编辑器拓展/关卡怪物窗口/创建怪物")]
    public static void Create()
    {
        window = EditorWindow.GetWindow<CreateMonster>();
        window.Show();
    }

    private void OnEnable()
    {
        monsterInfoList = DataMgr.Instance().GetAllMonsterInfo();

        //如果怪物数据列表中有怪物数据，再进行 刷新数据 和 设置查看ID的数组内容
        if (monsterInfoList.Count <= 0 )
            AddMonster();

        SetLookMonsterInfoListData();
    }



    private void OnGUI()
    {
        if (nameCount.Length >= 0)
            lookMonsterInfoIndex = EditorGUILayout.Popup("查看哪个ID的怪物数据", lookMonsterInfoIndex, nameCount);

        if (beforeId != lookMonsterInfoIndex)
        {
            beforeId = lookMonsterInfoIndex;
            monsterInfo = monsterInfoList[lookMonsterInfoIndex];
        }

        GUILayout.Space(20);

        if (monsterInfoList.Count >0)
        {
            monsterInfo.characterName = EditorGUILayout.TextField("名字", monsterInfo.characterName);
            ChineseDisplayField.Instance().DrawFields<MonsterInfo>(monsterInfo);
        }


        GUILayout.Space(20);

        if (GUILayout.Button("新建怪物"))
        {
            AddMonster();
        }

        if(GUILayout.Button(new GUIContent("保存数据")))
        {
            int value = EditorUtility.DisplayDialogComplex("", "确定保存", "是", "取消", "否");
            if(value == 0)
            {
                //如果怪物名字列表中并没有这个名字
                if (!DataMgr.Instance().IsMonsterHasThisId(monsterInfo.id) && !DataMgr.Instance().IsMonsterHasThisName(monsterInfo.characterName))
                {
                    //序列化
                    DataMgr.Instance().SaveMonsterData(monsterInfoList);
                    EditorUtility.DisplayDialog("", "保存成功", "确定");
                }
                else
                    EditorUtility.DisplayDialog("", "保存失败，请查看是否具有相同的名字出现", "确定");
            }
        }


        if(GUILayout.Button(new GUIContent("删除这个怪物数据")))
        {
            int value = EditorUtility.DisplayDialogComplex("", "确定移除", "是", "取消", "否");
            if (value == 0)
            {
                monsterInfoList.RemoveAt(lookMonsterInfoIndex);
                //移除单个怪物数据
                DataMgr.Instance().RemoveMonsterData(monsterInfo.characterName);
                SetLookMonsterInfoListData();
                lookMonsterInfoIndex = 0;
                DataMgr.Instance().SaveMonsterData(monsterInfoList);
            }
        }

 
    }


    void AddMonster()
    {
        //新建怪物数据
        monsterInfo = new MonsterInfo();

        monsterInfo.characterName = "默认";

        monsterInfoList.Add(monsterInfo);
        lookMonsterInfoIndex = monsterInfoList.Count -1;

        SetLookMonsterInfoListData();
    }



    /// <summary>
    /// 设置查看怪物数据列表的数据
    /// </summary>
    private void SetLookMonsterInfoListData()
    {
        Sort();

        //名字数组，遍历怪物数据列表中的名字
        nameCount = new string[monsterInfoList.Count];
        for (int i = 0; i < monsterInfoList.Count; i++)
        {
            nameCount[i] = monsterInfoList[i].characterName;
        }
    }


    void Sort()
    {
        monsterInfoList.Sort((a, b) =>
        {
            if (a.id < b.id) 
                return -1;
            else 
                return 1;
        });
    }
}
