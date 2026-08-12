using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class SkillEditor : EditorWindow
{
    List<SkillInfo> skillInfoList = new List<SkillInfo>();

    SkillInfo skillInfo;


    int lookIndex;
    int beforeLookIndex;



    [MenuItem("编辑器拓展/道具/技能")]
    public static void Create()
    {
        EditorWindow win = EditorWindow.GetWindow<SkillEditor>();
        win.Show();
    }

    private void OnEnable()
    {
        lookIndex = 0;
        beforeLookIndex = -1;

        skillInfoList = DataMgr.Instance().GetAllSkillInfo();
        if (skillInfoList.Count <= 0)
            AddSkillEditor();
    }

    private void OnGUI()
    {
        if (skillInfoList.Count <= 0)
            AddSkillEditor();
        else
        {
            string[] names = new string[skillInfoList.Count];
            for (int i = 0; i < names.Length; i++)
            {
                names[i] = skillInfoList[i].skillName;
            }

            lookIndex = EditorGUILayout.Popup("查看", lookIndex, names);
        }

        if (beforeLookIndex != lookIndex)
        {
            skillInfo = skillInfoList[lookIndex];
        }
        ChineseDisplayField.Instance().DrawFields(skillInfo);

        if (GUILayout.Button("添加"))
        {
            AddSkillEditor();
        }

        if (GUILayout.Button("保存"))
        {
            if (EditorUtility.DisplayDialogComplex("", "确定要保存?", "确定保存", "取消", "不保存") == 0)
            {
                DataMgr.Instance().SaveSkillData(skillInfoList);
            }
        }

        if (GUILayout.Button("移除"))
        {
            if (EditorUtility.DisplayDialogComplex("", "确定要移除该数据", "确定", "取消", "否") == 0)
            {
                skillInfoList.RemoveAt(lookIndex);
                lookIndex -= 1;
                DataMgr.Instance().SaveSkillData(skillInfoList);
            }
        }
    }

    void AddSkillEditor()
    {
        skillInfo = new SkillInfo();

        skillInfoList.Add(skillInfo);
        lookIndex = skillInfoList.Count - 1;
    }
}
