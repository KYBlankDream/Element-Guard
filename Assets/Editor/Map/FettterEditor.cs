using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEditor;
using UnityEditor.PackageManager.UI;
using UnityEngine;

public class FettterEditor : EditorWindow
{
    List<FetterInfo> fetterInfoList = new List<FetterInfo>();
    FetterInfo info;

    int beforeLookIndex;
    int lookIndex;
    string[] infoNames;

    List< E_ElementStats> elementList = new List<E_ElementStats>();
    
    List<E_ElementStats> beforeElementIndexList = new List<E_ElementStats>();

    List<int> elementNumList = new List<int>();

    [MenuItem("编辑器拓展/羁绊")]
    public static void Create()
    {
        EditorWindow win = EditorWindow.GetWindow<FettterEditor>();
        win.Show();
    }


    private void OnEnable()
    {
        fetterInfoList = DataMgr.Instance().GetAllFetterInfo();
        if(fetterInfoList.Count <= 0)
        {
            AddFetterInfo();
        }
        else
        {
            info = fetterInfoList[0];
            string[] keys = info.fetterDic.GetKeys();


            for (int i = 0; i < keys.Length; i++)
            {
                E_ElementStats element = Enum.Parse<E_ElementStats>(keys[i]);

                elementList.Add(element);
                beforeElementIndexList.Add(element);
                elementNumList.Add(info.fetterDic[keys[i]]);
            }

        }

    }


    private void OnGUI()
    {
        if(fetterInfoList.Count > 0)
        {
            infoNames = new string[fetterInfoList.Count];
            for (int i = 0;i < infoNames.Length; i++)
            {
                infoNames[i] = fetterInfoList[i].fetterName;
            }
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("查看:");
            lookIndex = EditorGUILayout.Popup(lookIndex, infoNames);
            info = fetterInfoList[lookIndex];

            if(beforeLookIndex != lookIndex)
            {
                elementList.Clear();
                beforeElementIndexList.Clear();
                elementNumList.Clear();

                string[] s = info.fetterDic.GetKeys();
                for (int i = 0; i < s.Length; i++)
                {
                    E_ElementStats element = Enum.Parse<E_ElementStats>(s[i]);

                    elementList.Add(element);
                    beforeElementIndexList.Add(element);
                    elementNumList.Add(info.fetterDic[s[i]]);
                }

                beforeLookIndex = lookIndex;
            }

            EditorGUILayout.EndHorizontal();
        }


        EditorGUILayout.LabelField(info.fetterName);

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("羁绊所需的元素");
        if (GUILayout.Button("+"))
        {
            if(info.fetterDic.ContainsKey(E_ElementStats.None.ToString()))
            {
                if (EditorUtility.DisplayDialog("", "请先把None元素设置", "确定"))
                {
                    EditorGUILayout.EndHorizontal();
                    return;
                }

            }

            info.fetterDic.Add(E_ElementStats.None.ToString(), 0);
            elementList.Add(E_ElementStats.None);
            beforeElementIndexList.Add(E_ElementStats.None);
            elementNumList.Add(0);
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginVertical();

        for (int i = 0; i < info.fetterDic.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            elementList[i] = (E_ElementStats)EditorGUILayout.EnumPopup(elementList[i]);
            elementNumList[i] = EditorGUILayout.IntField(elementNumList[i]);

            if(info.fetterDic.ContainsKey(elementList[i].ToString()))
                info.fetterDic[elementList[i].ToString()] = elementNumList[i];

            EditorGUILayout.EndHorizontal();

            if (beforeElementIndexList[i] != elementList[i])
            {
                if (info.fetterDic.ContainsKey(elementList[i].ToString()))
                {
                    if (EditorUtility.DisplayDialog("", "不允许有相同的元素", "确定"))
                    {
                        elementList[i] = beforeElementIndexList[i];
                        break;
                    }
                }

                info.fetterDic.Remove(beforeElementIndexList[i].ToString());
                info.fetterDic.Add(elementList[i].ToString(), elementNumList[i]);

                beforeElementIndexList[i] = elementList[i];
            }
        }


        string keyName = "";
        string[] keys = info.fetterDic.GetKeys();
        for (int x = 0; x < keys.Length; x++)
        {
            keyName += keys[x];
        }
        info.fetterName = keyName;

        if (GUILayout.Button("-"))
        {
            if(info.fetterDic.Count > 1)
            {
                
            }
        }

        EditorGUILayout.EndVertical();


        info.description = EditorGUILayout.TextField("描述：",info.description);

        GUILayout.Space(20);

        if (GUILayout.Button("添加羁绊"))
        {
            elementList.Clear();
            beforeElementIndexList.Clear();
            elementNumList.Clear();

            AddFetterInfo();

            lookIndex = fetterInfoList.Count - 1;
        }

        if (GUILayout.Button("保存"))
        {
            DataMgr.Instance().SaveFetterData(fetterInfoList);
        }

        if (GUILayout.Button("移除该羁绊"))
        {
            fetterInfoList.Remove(info);
            elementList.Clear();
            beforeElementIndexList.Clear();
            elementNumList.Clear();

            lookIndex = 0;
            beforeLookIndex = -1;
            DataMgr.Instance().SaveFetterData(fetterInfoList);

            if (fetterInfoList.Count <= 0)
            {
                AddFetterInfo();
            }

        }
    }



    void AddFetterInfo()
    {
        info = new FetterInfo();
        elementList.Add(E_ElementStats.None);
        beforeElementIndexList.Add(E_ElementStats.None);
        elementNumList.Add(0);

        info.fetterDic.Add(E_ElementStats.None.ToString(), 0);

        fetterInfoList.Add(info);
    }


}
