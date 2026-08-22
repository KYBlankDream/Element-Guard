using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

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
    List<LvSkillInfo> lvSkillInfoList = new List<LvSkillInfo>();

    int initiactiveSkillIndex = 0;
    int passivitySkillIndex = 0;
    //int initiactiveSkillSelectGroupIndex;
    //int passivitySkillSelectGroupIndex;
    //string[] initiactiveNames;
    //string[] passivityNames;

    private Vector2 skillScroll;

    private Vector2 activeSkillScroll;
    private Vector2 passiveSkillScroll;

    private string activeSkillSearch = "";
    private string passiveSkillSearch = "";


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

        foreach (var item in skillInfoList)
        {
            lvSkillInfoList.Add(new LvSkillInfo(item));
        }
    }

    private void OnGUI()
    {
        skillScroll = EditorGUILayout.BeginScrollView(skillScroll, GUILayout.Height(800));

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

        EditorGUILayout.EndScrollView();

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
        if (skillInfoList == null || skillInfoList.Count == 0)
            return;

        if (lvInfoList == null || lvInfoList.Count == 0)
            return;

        if (lvIndex < 0 || lvIndex >= lvInfoList.Count)
            return;

        LvInfo currentLvInfo = lvInfoList[lvIndex];

        if (currentLvInfo.initiactiveSkillInfoList == null)
            currentLvInfo.initiactiveSkillInfoList = new List<LvSkillInfo>();

        if (currentLvInfo.passivitySkillInfoList == null)
            currentLvInfo.passivitySkillInfoList = new List<LvSkillInfo>();


        // =========================
        // 主动技能
        // =========================

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("主动技能", EditorStyles.boldLabel);

        activeSkillSearch = EditorGUILayout.TextField(
            "搜索",
            activeSkillSearch
        );

        activeSkillScroll = EditorGUILayout.BeginScrollView(
            activeSkillScroll,
            GUILayout.Height(150)
        );

        


        for (int i = 0; i < lvSkillInfoList.Count; i++)
        {
            LvSkillInfo skill = lvSkillInfoList[i];

            if (skill.skillInfo.skillType != E_SkillType.Initiactive)
                continue;

            // 搜索过滤
            if (!string.IsNullOrEmpty(activeSkillSearch) &&
                !skill.skillInfo.skillName.Contains(activeSkillSearch))
            {
                continue;
            }

            bool isSelected = currentLvInfo.GetSkillInfoList(true).Contains(skill.skillInfo);

            //=======
            EditorGUILayout.BeginHorizontal();

            bool newSelected = EditorGUILayout.ToggleLeft(
            skill.skillInfo.skillName,
            isSelected
            );

            if (newSelected != isSelected)
            {
                if (newSelected)
                {
                    if (!currentLvInfo.GetSkillInfoList(true).Contains(skill.skillInfo))
                    {
                        currentLvInfo.initiactiveSkillInfoList.Add(skill);
                    }
                }
                else
                {
                    currentLvInfo.initiactiveSkillInfoList.Remove(skill);
                }
            }

            if (newSelected)
            {
                
                if (GUILayout.Button(
                    "技能数值配置",
                    GUILayout.Width(100)))
                {
                    SkillConfigEditor.Open(
                        currentLvInfo,
                        skill
                    );
                }
            }

            EditorGUILayout.EndHorizontal();
            //=======
        }

        EditorGUILayout.EndScrollView();


        // =========================
        // 被动技能
        // =========================

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("被动技能", EditorStyles.boldLabel);

        passiveSkillSearch = EditorGUILayout.TextField(
            "搜索",
            passiveSkillSearch
        );

        passiveSkillScroll = EditorGUILayout.BeginScrollView(
            passiveSkillScroll,
            GUILayout.Height(150)
        );

        for (int i = 0; i < lvSkillInfoList.Count; i++)
        {
            LvSkillInfo skill = lvSkillInfoList[i];

            if (skill.skillInfo.skillType != E_SkillType.Passivity)
                continue;

            // 搜索过滤
            if (!string.IsNullOrEmpty(passiveSkillSearch) &&
                !skill.skillInfo.skillName.Contains(passiveSkillSearch))
            {
                continue;
            }

            bool isSelected =
                currentLvInfo.GetSkillInfoList(false).Contains(skill.skillInfo);

            //=======
            EditorGUILayout.BeginHorizontal();

            bool newSelected = EditorGUILayout.ToggleLeft(
                skill.skillInfo.skillName,
                isSelected
            );

            if (newSelected != isSelected)
            {
                if (newSelected)
                {
                    if (!currentLvInfo.GetSkillInfoList(false).Contains(skill.skillInfo))
                    {
                        currentLvInfo.passivitySkillInfoList.Add(skill);
                    }
                }
                else
                {
                    currentLvInfo.passivitySkillInfoList.Remove(skill);
                }
            }

            if (newSelected)
            {

                if (GUILayout.Button(
                    "技能数值配置",
                    GUILayout.Width(100)))
                {
                    SkillConfigEditor.Open(
                        currentLvInfo,
                        skill
                    );
                }
            }
            EditorGUILayout.EndHorizontal();
            //=======
        }

        EditorGUILayout.EndScrollView();
    }


    private void ChangeSkillIndex()
    {
        beforeLvIndex = lvIndex;
        //initiactiveSkillIndex = DataMgr.Instance().GetSkillIndex(lvInfoList[lvIndex].initiactiveSkillInfoList.skillName, true);
        //passivitySkillIndex = DataMgr.Instance().GetSkillIndex(lvInfoList[lvIndex].passivitySkillInfoList.skillName, false);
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
