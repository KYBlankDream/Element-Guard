using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.PackageManager.UI;
using UnityEngine;
using static Unity.Burst.Intrinsics.X86.Avx;

public class ItemListEditor : EditorWindow
{
    private List<ItemInfo> ItemInfoList = new List<ItemInfo>(); // 存储数据
    ItemInfo itemInfo;
    string[] itemNames;
    private int selectedIndex = 0; // 当前选中的数据索引
    int beforeIndex = -1;

    List<LvInfo> lvInfoList = new List<LvInfo>();//等级存储数据
    int lvIndex = 0;
    int beforeLvIndex = 0;


    List<SkillInfo> skillInfoList = new List<SkillInfo>();
    int initiactiveSkillIndex = 0;
    int passivitySkillIndex = 0;
    string[] initiactiveNames;
    string[] passivityNames;
    List<string> initiactiveNamesCount;
    List<string> passivityNamesCount;

    [MenuItem("编辑器拓展/道具/墙列表")]
    public static void Create()
    {
        EditorWindow win = EditorWindow.GetWindow(typeof(ItemListEditor));
        win.Show();
    }

    private void OnEnable()
    {
        ItemInfoList = DataMgr.Instance().GetAllItemInfo();

        if (ItemInfoList.Count == 0)
        {
            AddNewData();
        }


        skillInfoList = DataMgr.Instance().GetAllSkillInfo();
    }

    private void OnGUI()
    {
        lvIndex = ChineseDisplayField.Instance().lvIndex;
        // 显示数据列表
        
        if(ItemInfoList.Count > 0)
        {

            itemNames = new string[ItemInfoList.Count];
            for (int i = 0; i < ItemInfoList.Count; i++)
            {
                itemNames[i] = ItemInfoList[i].itemName;
            }
            selectedIndex = EditorGUILayout.Popup("查看：", selectedIndex, itemNames);

            itemInfo = ItemInfoList[selectedIndex];

            if (beforeIndex != selectedIndex)
            {
                beforeIndex = selectedIndex;
                lvInfoList = ItemInfoList[selectedIndex].lvInfoList;
                ChineseDisplayField.Instance().lvIndex = 0;
                ChineseDisplayField.Instance().shootObjIndex = 0;
                ChangeSkillIndex();
            }
            if(beforeLvIndex != lvIndex)
            {
                ChangeSkillIndex();
            }

            if (lvInfoList.Count > 0 && lvIndex < lvInfoList.Count)
            {
                itemInfo.itemName = lvInfoList[lvIndex].characterName = EditorGUILayout.TextField("名字", itemInfo.itemName);
                itemInfo.itemDescription = lvInfoList[lvIndex].description = EditorGUILayout.TextField("描述", itemInfo.itemDescription);
            }


            // 显示选中数据的字段
            ItemInfo selectedInfo = ItemInfoList[selectedIndex];
            ChineseDisplayField.Instance().DrawFields(selectedInfo);


            //技能信息部分
            SkillInfo();
        }




        // 按钮区
        if (GUILayout.Button("添加新数据"))
        {
            
                AddNewData();
        }
        if (GUILayout.Button("保存当前数据"))
        {
            if (EditorUtility.DisplayDialogComplex("", "确定要保存?", "确定保存", "取消", "不保存") == 0)
            {
                if (!IsHasThisName())
                {
                    ItemInfoList[selectedIndex].SaveLvInfoList(lvInfoList);//等级的数据
                    DataMgr.Instance().SaveItemData(ItemInfoList);
                }
                else
                    EditorUtility.DisplayDialog("", "很抱歉，该炮塔已经创建，请重新输入名字", "确定");
            }

        }
        if (ItemInfoList.Count > 0 && GUILayout.Button("移除当前数据"))
        {
            if (EditorUtility.DisplayDialogComplex("", "确定要移除该数据", "确定", "取消", "否") == 0)
            {
                ItemInfoList.RemoveAt(selectedIndex);
                selectedIndex = Mathf.Clamp(selectedIndex - 1, 0, ItemInfoList.Count - 1);
                DataMgr.Instance().SaveItemData(ItemInfoList);
            }
        }


        if (GUILayout.Button("添加该数据中的等级"))
        {
            AddNewLv();
        }

    }


    void AddNewData()
    {
        lvInfoList = new List<LvInfo>();

        ItemInfo itemInfo = new ItemInfo();
        itemInfo.itemName = "默认";
        itemInfo.SaveLvInfoList(lvInfoList);
        ItemInfoList.Add(itemInfo);
        selectedIndex = ItemInfoList.Count - 1; // 自动选中新添加的数据

        AddNewLv();
    }
    void AddNewLv()
    {
        LvInfo lvInfo = new LvInfo(lvInfoList.Count + 1);
        lvInfoList.Add(lvInfo);
        lvIndex = lvInfoList.Count - 1;
        ChineseDisplayField.Instance().lvIndex = lvIndex;
        ChineseDisplayField.Instance().shootObjIndex = 0;
    }


    private void SkillInfo()
    {
        if (skillInfoList.Count > 0)
        {
            initiactiveNamesCount = new List<string>();
            passivityNamesCount = new List<string>();

            for (int i = 0; i < skillInfoList.Count; i++)
            {
                switch (skillInfoList[i].skillType)
                {
                    case E_SkillType.Initiactive:
                        initiactiveNamesCount.Add(skillInfoList[i].skillName);
                        break;
                    case E_SkillType.Passivity:
                        passivityNamesCount.Add(skillInfoList[i].skillName);
                        break;
                }

            }
            initiactiveNames = new string[initiactiveNamesCount.Count];
            passivityNames = new string[passivityNamesCount.Count];

            for (int i = 0; i < initiactiveNames.Length; i++)
            {
                initiactiveNames[i] = initiactiveNamesCount[i];
            }
            for (int i = 0; i < passivityNames.Length; i++)
            {
                passivityNames[i] = passivityNamesCount[i];
            }


            initiactiveSkillIndex = EditorGUILayout.Popup("主动技能",initiactiveSkillIndex, initiactiveNames);
            passivitySkillIndex = EditorGUILayout.Popup("被动技能", passivitySkillIndex, passivityNames);
            lvInfoList[lvIndex].initiactiveSkillInfoList = DataMgr.Instance().GetSkillInfo(initiactiveNames[initiactiveSkillIndex]);
            lvInfoList[lvIndex].passivitySkillInfoList = DataMgr.Instance().GetSkillInfo(passivityNames[passivitySkillIndex]);

        }
    }


    private void ChangeSkillIndex()
    {
        beforeLvIndex = lvIndex;
        initiactiveSkillIndex = DataMgr.Instance().GetSkillIndex(lvInfoList[lvIndex].initiactiveSkillInfoList.skillName, true);
        passivitySkillIndex = DataMgr.Instance().GetSkillIndex(lvInfoList[lvIndex].passivitySkillInfoList.skillName, false);
    }



    bool IsHasThisName()
    {
        for (int i = 0; i < ItemInfoList.Count; i++)
        {
            if (i == selectedIndex)
                continue;
            if (ItemInfoList[i].itemName == ItemInfoList[selectedIndex].itemName)
                return true;
        }
        return false;
    }

    private void OnDisable()
    {
        ChineseDisplayField.Instance().lvIndex = 0;
        ChineseDisplayField.Instance().shootObjIndex = 0;
    }
}
