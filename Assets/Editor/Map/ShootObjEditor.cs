using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ShootObjEditor : EditorWindow
{
    List<ShootObjInfo> shootObjInfoList = new List<ShootObjInfo>();

    ShootObjInfo shootObjInfo;


    int lookIndex;
    int beforeLookIndex;



    [MenuItem("编辑器拓展/道具/子弹")]
    public static void Create()
    {
        EditorWindow win = EditorWindow.GetWindow<ShootObjEditor>();
        win.Show();
    }

    private void OnEnable()
    {
        lookIndex = 0;
        beforeLookIndex = -1;

        shootObjInfoList = DataMgr.Instance().GetAllShootObjInfo();
        if(shootObjInfoList.Count <= 0)
            AddShootObjInfo();
    }

    private void OnGUI()
    {
        if (shootObjInfoList.Count <= 0)
            AddShootObjInfo();
        else
        {
            string[] names = new string[shootObjInfoList.Count];
            for (int i = 0; i < names.Length; i++)
            {
                names[i] = shootObjInfoList[i].resName;
            }

            lookIndex = EditorGUILayout.Popup("查看", lookIndex, names);
        }

        if(beforeLookIndex != lookIndex)
        {
            shootObjInfo = shootObjInfoList[lookIndex];
        }
        ChineseDisplayField.Instance().DrawFields(shootObjInfo);

        if (GUILayout.Button("添加"))
        {
            AddShootObjInfo();
        }

        if (GUILayout.Button("保存"))
        {
            if (EditorUtility.DisplayDialogComplex("", "确定要保存?", "确定保存", "取消", "不保存") == 0)
            {
                DataMgr.Instance().SaveShootObjData(shootObjInfoList);
            }
        }

        if (GUILayout.Button("移除"))
        {
            if (EditorUtility.DisplayDialogComplex("", "确定要移除该数据", "确定", "取消", "否") == 0)
            {
                shootObjInfoList.RemoveAt(lookIndex);
                lookIndex -= 1;
                DataMgr.Instance().SaveShootObjData(shootObjInfoList);
            }
        }
    }


    void AddShootObjInfo()
    {
        shootObjInfo = new ShootObjInfo();

        shootObjInfoList.Add(shootObjInfo);
        lookIndex = shootObjInfoList.Count-1;
    }
}
