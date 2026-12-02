using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ItemListEditor : EditorWindow
{
    private List<ItemInfo> ItemInfoList = new List<ItemInfo>();
    private ItemInfo itemInfo;
    private string[] itemNames;

    private int selectedIndex = 0;
    private int beforeIndex = -1;

    private List<LvInfo> lvInfoList = new List<LvInfo>();
    private int lvIndex = 0;
    private int beforeLvIndex = -1;

    private List<SkillInfo> skillInfoList = new List<SkillInfo>();

    private Vector2 skillScroll;
    private Vector2 activeSkillScroll;
    private Vector2 passiveSkillScroll;

    private string activeSkillSearch = "";
    private string passiveSkillSearch = "";

    [MenuItem("编辑器拓展/道具/墙列表")]
    public static void Create()
    {
        EditorWindow win = EditorWindow.GetWindow<ItemListEditor>();
        win.Show();
    }

    private void OnEnable()
    {
        ItemInfoList = DataMgr.Instance().GetAllItemInfo();

        if (ItemInfoList == null)
            ItemInfoList = new List<ItemInfo>();

        skillInfoList = DataMgr.Instance().GetAllSkillInfo();

        if (skillInfoList == null)
            skillInfoList = new List<SkillInfo>();

        if (ItemInfoList.Count == 0)
        {
            AddNewData();
        }
        else
        {
            selectedIndex = Mathf.Clamp(
                selectedIndex,
                0,
                ItemInfoList.Count - 1
            );

            lvInfoList = ItemInfoList[selectedIndex].lvInfoList;

            if (lvInfoList == null)
                lvInfoList = new List<LvInfo>();

            if (lvInfoList.Count > 0)
            {
                lvIndex = Mathf.Clamp(
                    ChineseDisplayField.Instance().lvIndex,
                    0,
                    lvInfoList.Count - 1
                );
            }
            else
            {
                lvIndex = 0;
            }

            ChineseDisplayField.Instance().lvIndex = lvIndex;
            beforeIndex = selectedIndex;
            beforeLvIndex = lvIndex;
        }
    }

    private void OnGUI()
    {
        skillScroll = EditorGUILayout.BeginScrollView(
            skillScroll,
            GUILayout.Height(800)
        );

        lvIndex = ChineseDisplayField.Instance().lvIndex;

        if (ItemInfoList != null && ItemInfoList.Count > 0)
        {
            DrawItemSelector();

            if (selectedIndex >= 0 &&
                selectedIndex < ItemInfoList.Count)
            {
                itemInfo = ItemInfoList[selectedIndex];

                if (beforeIndex != selectedIndex)
                {
                    beforeIndex = selectedIndex;

                    lvInfoList = itemInfo.lvInfoList ??
                                 new List<LvInfo>();

                    ChineseDisplayField.Instance().lvIndex = 0;
                    ChineseDisplayField.Instance().shootObjIndex = 0;

                    lvIndex = 0;
                    beforeLvIndex = -1;
                }

                if (lvInfoList == null)
                    lvInfoList = new List<LvInfo>();

                if (lvInfoList.Count > 0)
                {
                    lvIndex = Mathf.Clamp(
                        lvIndex,
                        0,
                        lvInfoList.Count - 1
                    );

                    ChineseDisplayField.Instance().lvIndex = lvIndex;
                }

                if (beforeLvIndex != lvIndex)
                {
                    ChangeSkillIndex();
                }

                if (lvInfoList.Count > 0)
                {
                    EditorGUILayout.HelpBox(
                        lvIndex == 0
                            ? "1级填写炮塔的初始属性；后续等级填写本级增加的数值。"
                            : "当前等级的攻击力、攻速和范围填写相对上一级增加的数值；填0表示该属性不变。",
                        MessageType.Info
                    );

                    itemInfo.itemName =
                        lvInfoList[lvIndex].characterName =
                            EditorGUILayout.TextField(
                                "名字",
                                itemInfo.itemName
                            );

                    itemInfo.itemDescription =
                        lvInfoList[lvIndex].description =
                            EditorGUILayout.TextField(
                                "描述",
                                itemInfo.itemDescription
                            );
                }

                ChineseDisplayField.Instance().DrawFields(itemInfo);

                DrawSkillInfo();
            }
        }

        EditorGUILayout.Space(10);

        if (GUILayout.Button("添加新数据"))
        {
            AddNewData();
        }

        if (GUILayout.Button("保存当前数据"))
        {
            SaveCurrentData();
        }

        if (ItemInfoList.Count > 0 &&
            GUILayout.Button("移除当前数据"))
        {
            RemoveCurrentData();
        }

        if (GUILayout.Button("添加该数据中的等级"))
        {
            AddNewLv();
        }

        EditorGUILayout.EndScrollView();
    }

    private void DrawItemSelector()
    {
        itemNames = new string[ItemInfoList.Count];

        for (int i = 0; i < ItemInfoList.Count; i++)
        {
            itemNames[i] = ItemInfoList[i].itemName;
        }

        int newSelectedIndex =
            EditorGUILayout.Popup(
                "查看：",
                selectedIndex,
                itemNames
            );

        if (newSelectedIndex != selectedIndex)
        {
            selectedIndex = newSelectedIndex;
        }

        EditorGUILayout.LabelField(
            "等级",
            lvInfoList != null && lvInfoList.Count > 0
                ? (lvIndex + 1).ToString()
                : "暂无等级"
        );
    }

    private void SaveCurrentData()
    {
        if (ItemInfoList == null ||
            ItemInfoList.Count == 0 ||
            selectedIndex < 0 ||
            selectedIndex >= ItemInfoList.Count)
        {
            return;
        }

        if (EditorUtility.DisplayDialogComplex(
                "",
                "确定要保存?",
                "确定保存",
                "取消",
                "不保存") != 0)
        {
            return;
        }

        if (IsHasThisName())
        {
            EditorUtility.DisplayDialog(
                "",
                "很抱歉，该炮塔已经创建，请重新输入名字",
                "确定"
            );

            return;
        }

        ItemInfoList[selectedIndex].SaveLvInfoList(
            lvInfoList
        );

        DataMgr.Instance().SaveItemData(
            ItemInfoList
        );

        Debug.Log(
            "ItemData 保存成功：" +
            ItemInfoList[selectedIndex].itemName
        );
    }

    private void AddNewData()
    {
        lvInfoList = new List<LvInfo>();

        ItemInfo newItemInfo = new ItemInfo();
        newItemInfo.itemName = "默认";
        newItemInfo.SaveLvInfoList(lvInfoList);

        ItemInfoList.Add(newItemInfo);

        selectedIndex = ItemInfoList.Count - 1;
        beforeIndex = selectedIndex;

        AddNewLv();

        DataMgr.Instance().SaveItemData(ItemInfoList);
    }

    private void AddNewLv()
    {
        if (lvInfoList == null)
            lvInfoList = new List<LvInfo>();

        LvInfo lvInfo =
            new LvInfo(lvInfoList.Count + 1);

        lvInfoList.Add(lvInfo);

        lvIndex = lvInfoList.Count - 1;

        ChineseDisplayField.Instance().lvIndex = lvIndex;
        ChineseDisplayField.Instance().shootObjIndex = 0;

        beforeLvIndex = -1;
    }

    private void RemoveCurrentData()
    {
        if (ItemInfoList == null ||
            ItemInfoList.Count == 0)
        {
            return;
        }

        if (EditorUtility.DisplayDialogComplex(
                "",
                "确定要移除该数据",
                "确定",
                "取消",
                "否") != 0)
        {
            return;
        }

        ItemInfoList.RemoveAt(selectedIndex);

        if (ItemInfoList.Count == 0)
        {
            selectedIndex = 0;
            itemInfo = null;
            lvInfoList = new List<LvInfo>();
            DataMgr.Instance().SaveItemData(ItemInfoList);
            return;
        }

        selectedIndex = Mathf.Clamp(
            selectedIndex - 1,
            0,
            ItemInfoList.Count - 1
        );

        beforeIndex = -1;

        lvInfoList =
            ItemInfoList[selectedIndex].lvInfoList ??
            new List<LvInfo>();

        DataMgr.Instance().SaveItemData(ItemInfoList);
    }

    private void DrawSkillInfo()
    {
        if (skillInfoList == null ||
            skillInfoList.Count == 0)
        {
            return;
        }

        if (lvInfoList == null ||
            lvInfoList.Count == 0)
        {
            return;
        }

        if (lvIndex < 0 ||
            lvIndex >= lvInfoList.Count)
        {
            return;
        }

        LvInfo currentLvInfo = lvInfoList[lvIndex];

        if (currentLvInfo.initiactiveSkillInfoList == null)
        {
            currentLvInfo.initiactiveSkillInfoList =
                new List<LvSkillInfo>();
        }

        if (currentLvInfo.passivitySkillInfoList == null)
        {
            currentLvInfo.passivitySkillInfoList =
                new List<LvSkillInfo>();
        }

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField(
            "主动技能",
            EditorStyles.boldLabel
        );

        activeSkillSearch =
            EditorGUILayout.TextField(
                "搜索",
                activeSkillSearch
            );

        activeSkillScroll =
            EditorGUILayout.BeginScrollView(
                activeSkillScroll,
                GUILayout.Height(150)
            );

        for (int i = 0; i < skillInfoList.Count; i++)
        {
            SkillInfo skill = skillInfoList[i];

            if (skill == null ||
                skill.skillType != E_SkillType.Initiactive)
            {
                continue;
            }

            if (!string.IsNullOrEmpty(activeSkillSearch) &&
                !skill.skillName.Contains(activeSkillSearch))
            {
                continue;
            }

            LvSkillInfo selectedSkill =
                FindLvSkillInfo(
                    currentLvInfo.initiactiveSkillInfoList,
                    skill.id
                );

            bool isSelected = selectedSkill != null;

            EditorGUILayout.BeginHorizontal();

            bool newSelected =
                EditorGUILayout.ToggleLeft(
                    skill.skillName,
                    isSelected
                );

            if (newSelected != isSelected)
            {
                if (newSelected)
                {
                    selectedSkill =
                        CreateLvSkillInfo(skill);

                    currentLvInfo.initiactiveSkillInfoList.Add(
                        selectedSkill
                    );
                }
                else
                {
                    RemoveLvSkillInfo(
                        currentLvInfo.initiactiveSkillInfoList,
                        skill.id
                    );
                }
            }

            if (isSelected)
            {
                if (GUILayout.Button(
                    "技能数值配置",
                    GUILayout.Width(100)))
                {
                    SkillConfigEditor.Open(
                        currentLvInfo,
                        selectedSkill
                    );
                }
            }

            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField(
            "被动技能",
            EditorStyles.boldLabel
        );

        passiveSkillSearch =
            EditorGUILayout.TextField(
                "搜索",
                passiveSkillSearch
            );

        passiveSkillScroll =
            EditorGUILayout.BeginScrollView(
                passiveSkillScroll,
                GUILayout.Height(150)
            );

        for (int i = 0; i < skillInfoList.Count; i++)
        {
            SkillInfo skill = skillInfoList[i];

            if (skill == null ||
                skill.skillType != E_SkillType.Passivity)
            {
                continue;
            }

            if (!string.IsNullOrEmpty(passiveSkillSearch) &&
                !skill.skillName.Contains(passiveSkillSearch))
            {
                continue;
            }

            LvSkillInfo selectedSkill =
                FindLvSkillInfo(
                    currentLvInfo.passivitySkillInfoList,
                    skill.id
                );

            bool isSelected = selectedSkill != null;

            EditorGUILayout.BeginHorizontal();

            bool newSelected =
                EditorGUILayout.ToggleLeft(
                    skill.skillName,
                    isSelected
                );

            if (newSelected != isSelected)
            {
                if (newSelected)
                {
                    selectedSkill =
                        CreateLvSkillInfo(skill);

                    currentLvInfo.passivitySkillInfoList.Add(
                        selectedSkill
                    );
                }
                else
                {
                    RemoveLvSkillInfo(
                        currentLvInfo.passivitySkillInfoList,
                        skill.id
                    );
                }
            }

            if (isSelected)
            {
                if (GUILayout.Button(
                    "技能数值配置",
                    GUILayout.Width(100)))
                {
                    SkillConfigEditor.Open(
                        currentLvInfo,
                        selectedSkill
                    );
                }
            }

            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndScrollView();
    }

    private LvSkillInfo CreateLvSkillInfo(SkillInfo skill)
    {
        LvSkillInfo result =
            new LvSkillInfo(skill);

        if (result.skillInfo != null)
        {
            result.skillInfo.needLv =
                lvInfoList[lvIndex].lvId;
        }

        return result;
    }

    private LvSkillInfo FindLvSkillInfo(
        List<LvSkillInfo> list,
        int skillId)
    {
        if (list == null)
            return null;

        for (int i = 0; i < list.Count; i++)
        {
            LvSkillInfo info = list[i];

            if (info == null ||
                info.skillInfo == null)
            {
                continue;
            }

            if (info.skillInfo.id == skillId)
                return info;
        }

        return null;
    }

    private void RemoveLvSkillInfo(
        List<LvSkillInfo> list,
        int skillId)
    {
        if (list == null)
            return;

        for (int i = list.Count - 1; i >= 0; i--)
        {
            LvSkillInfo info = list[i];

            if (info != null &&
                info.skillInfo != null &&
                info.skillInfo.id == skillId)
            {
                list.RemoveAt(i);
            }
        }
    }

    private void ChangeSkillIndex()
    {
        beforeLvIndex = lvIndex;
    }

    private bool IsHasThisName()
    {
        if (ItemInfoList == null ||
            ItemInfoList.Count == 0)
        {
            return false;
        }

        for (int i = 0; i < ItemInfoList.Count; i++)
        {
            if (i == selectedIndex)
                continue;

            if (ItemInfoList[i].itemName ==
                ItemInfoList[selectedIndex].itemName)
            {
                return true;
            }
        }

        return false;
    }

    private void OnDisable()
    {
        ChineseDisplayField.Instance().lvIndex = 0;
        ChineseDisplayField.Instance().shootObjIndex = 0;
    }
}
