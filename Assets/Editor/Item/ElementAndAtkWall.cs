using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ElementAndAtkWall : EditorWindow
{
    private List<ItemInfo> itemInfoList = new List<ItemInfo>();
    ItemInfo itemInfo;
    int itemIndex = 0;
    int beforeItemIndex = -1;

    List<ElementInfo> elementInfoList = new List<ElementInfo>();
    ElementInfo elementInfo;
    int elementIndex = 0;
    int beforeElementIndex = -1;
    List<LvInfo> elementLvInfoList = new List<LvInfo>();
    int lvIndex = 0;
    int beforeLvIndex = -1;

    List<SkillInfo> skillInfoList = new List<SkillInfo>();
    Vector2 activeSkillScroll;
    Vector2 passiveSkillScroll;
    string activeSkillSearch = "";
    string passiveSkillSearch = "";

    [MenuItem("编辑器拓展/道具/元素和攻击炮塔")]
    public static void Create()
    {
        EditorWindow win = EditorWindow.GetWindow<ElementAndAtkWall>();
        win.Show();
    }

    private void OnEnable()
    {
        List<ItemInfo> list = DataMgr.Instance().GetAllItemInfo();

        itemInfoList = new List<ItemInfo>();

        if (list != null)
        {
            foreach (ItemInfo item in list)
            {
                if (item.tab == E_UITab.AtkWall)
                    itemInfoList.Add(item);
            }
        }

        skillInfoList = DataMgr.Instance().GetAllSkillInfo();

        if (skillInfoList == null)
            skillInfoList = new List<SkillInfo>();

        if (itemInfoList.Count == 0)
        {
            Debug.LogError("没有AtkWall标签的数据");
            return;
        }

        itemIndex = Mathf.Clamp(itemIndex, 0, itemInfoList.Count - 1);
        itemInfo = itemInfoList[itemIndex];
        ChangeItemInfo();
    }

    private void OnGUI()
    {
        if (itemInfoList == null || itemInfoList.Count == 0)
            return;

        if (itemInfo != null)
        {
            string[] itemNames = new string[itemInfoList.Count];

            for (int i = 0; i < itemInfoList.Count; i++)
                itemNames[i] = itemInfoList[i].itemName;

            int newItemIndex = EditorGUILayout.Popup(
                "选择攻击炮塔:",
                itemIndex,
                itemNames
            );

            if (newItemIndex != itemIndex)
            {
                itemIndex = newItemIndex;
                itemInfo = itemInfoList[itemIndex];
                ChangeItemInfo();
            }
        }

        if (elementInfoList == null || elementInfoList.Count == 0)
        {
            EditorGUILayout.HelpBox("当前炮塔没有元素配置。", MessageType.Info);

            if (GUILayout.Button("添加新元素"))
                AddNewElement();

            return;
        }

        string[] elementNames = new string[elementInfoList.Count];
        for (int i = 0; i < elementNames.Length; i++)
            elementNames[i] = elementInfoList[i].element.ToString();

        int newElementIndex = EditorGUILayout.Popup(
            "查看哪个元素",
            elementIndex,
            elementNames
        );

        if (newElementIndex != elementIndex)
        {
            elementIndex = newElementIndex;
            elementInfo = elementInfoList[elementIndex];
            elementLvInfoList = elementInfo.lvInfoList;
            lvIndex = 0;
            ChineseDisplayField.Instance().lvIndex = 0;
            ChangeSkillIndex();
        }

        if (elementInfo == null)
            return;

        if (elementLvInfoList == null)
            elementLvInfoList = new List<LvInfo>();

        if (elementLvInfoList.Count > 0)
        {
            lvIndex = Mathf.Clamp(
                ChineseDisplayField.Instance().lvIndex,
                0,
                elementLvInfoList.Count - 1
            );

            if (beforeLvIndex != lvIndex)
                ChangeSkillIndex();

            string[] levelNames = new string[elementLvInfoList.Count];
            for (int i = 0; i < elementLvInfoList.Count; i++)
                levelNames[i] = elementLvInfoList[i].lvId + "级";

            int selectedLvIndex = EditorGUILayout.Popup("等级", lvIndex, levelNames);
            if (selectedLvIndex != lvIndex)
            {
                lvIndex = selectedLvIndex;
                ChineseDisplayField.Instance().lvIndex = lvIndex;
                ChangeSkillIndex();
            }

            EditorGUILayout.HelpBox(
                "元素路线每级的攻击力、攻速和范围都是额外增量，会叠加在普通路线累计属性上。元素1级也填增量；填0表示不增加。",
                MessageType.Info
            );

            ChineseDisplayField.Instance().DrawFields(
                elementLvInfoList[lvIndex]
            );

            DrawSkillInfo();
        }

        EditorGUILayout.Space(10);

        if (GUILayout.Button("添加新元素"))
        {
            for (int i = 0; i < elementInfoList.Count; i++)
            {
                if (elementInfoList[i].element == E_ElementStats.None)
                {
                    EditorUtility.DisplayDialog(
                        "",
                        "你应该先看一下是否有None元素没有被设置",
                        "确定"
                    );
                    return;
                }
            }

            AddNewElement();
        }

        if (GUILayout.Button("移除该元素"))
        {
            if (EditorUtility.DisplayDialogComplex(
                    "",
                    "确定要移除该元素",
                    "确定",
                    "取消",
                    "否") == 0)
            {
                RemoveThisElement();
            }
        }

        if (GUILayout.Button("添加该元素等级"))
            AddElementLv();

        if (GUILayout.Button("移除最后一个等级"))
        {
            if (EditorUtility.DisplayDialogComplex(
                    "",
                    "确定要移除该等级",
                    "确定",
                    "取消",
                    "否") == 0)
            {
                RemoveThisElementLv();
            }
        }

        if (GUILayout.Button("保存元素数据"))
        {
            if (EditorUtility.DisplayDialogComplex(
                    "",
                    "确定保存数据",
                    "确定",
                    "取消",
                    "否") == 0)
            {
                SaveElementData();
            }
        }
    }

    private void DrawSkillInfo()
    {
        if (elementLvInfoList == null ||
            elementLvInfoList.Count == 0 ||
            lvIndex < 0 ||
            lvIndex >= elementLvInfoList.Count)
            return;

        LvInfo currentLvInfo = elementLvInfoList[lvIndex];

        if (currentLvInfo.initiactiveSkillInfoList == null)
            currentLvInfo.initiactiveSkillInfoList = new List<LvSkillInfo>();

        if (currentLvInfo.passivitySkillInfoList == null)
            currentLvInfo.passivitySkillInfoList = new List<LvSkillInfo>();

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("元素主动技能", EditorStyles.boldLabel);

        activeSkillSearch = EditorGUILayout.TextField(
            "搜索",
            activeSkillSearch
        );

        activeSkillScroll = EditorGUILayout.BeginScrollView(
            activeSkillScroll,
            GUILayout.Height(150)
        );

        for (int i = 0; i < skillInfoList.Count; i++)
        {
            SkillInfo skill = skillInfoList[i];

            if (skill == null ||
                skill.skillType != E_SkillType.Initiactive)
                continue;

            if (!string.IsNullOrEmpty(activeSkillSearch) &&
                !skill.skillName.Contains(activeSkillSearch))
                continue;

            LvSkillInfo selectedSkill = FindLvSkillInfo(
                currentLvInfo.initiactiveSkillInfoList,
                skill.id
            );

            bool isSelected = selectedSkill != null;

            EditorGUILayout.BeginHorizontal();

            bool newSelected = EditorGUILayout.ToggleLeft(
                skill.skillName,
                isSelected
            );

            if (newSelected != isSelected)
            {
                if (newSelected)
                {
                    selectedSkill = CreateLvSkillInfo(skill);
                    currentLvInfo.initiactiveSkillInfoList.Add(selectedSkill);
                }
                else
                {
                    RemoveLvSkillInfo(
                        currentLvInfo.initiactiveSkillInfoList,
                        skill.id
                    );
                }
            }

            if (isSelected && selectedSkill != null)
            {
                if (GUILayout.Button("技能数值配置", GUILayout.Width(100)))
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
        EditorGUILayout.LabelField("元素被动技能", EditorStyles.boldLabel);

        passiveSkillSearch = EditorGUILayout.TextField(
            "搜索",
            passiveSkillSearch
        );

        passiveSkillScroll = EditorGUILayout.BeginScrollView(
            passiveSkillScroll,
            GUILayout.Height(150)
        );

        for (int i = 0; i < skillInfoList.Count; i++)
        {
            SkillInfo skill = skillInfoList[i];

            if (skill == null ||
                skill.skillType != E_SkillType.Passivity)
                continue;

            if (!string.IsNullOrEmpty(passiveSkillSearch) &&
                !skill.skillName.Contains(passiveSkillSearch))
                continue;

            LvSkillInfo selectedSkill = FindLvSkillInfo(
                currentLvInfo.passivitySkillInfoList,
                skill.id
            );

            bool isSelected = selectedSkill != null;

            EditorGUILayout.BeginHorizontal();

            bool newSelected = EditorGUILayout.ToggleLeft(
                skill.skillName,
                isSelected
            );

            if (newSelected != isSelected)
            {
                if (newSelected)
                {
                    selectedSkill = CreateLvSkillInfo(skill);
                    currentLvInfo.passivitySkillInfoList.Add(selectedSkill);
                }
                else
                {
                    RemoveLvSkillInfo(
                        currentLvInfo.passivitySkillInfoList,
                        skill.id
                    );
                }
            }

            if (isSelected && selectedSkill != null)
            {
                if (GUILayout.Button("技能数值配置", GUILayout.Width(100)))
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
        LvSkillInfo result = new LvSkillInfo(skill);

        if (result.skillInfo != null)
        {
            result.skillInfo.needLv = elementLvInfoList[lvIndex].lvId;
            result.skillInfo.needElement = elementInfo.element;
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

            if (info == null || info.skillInfo == null)
                continue;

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
            if (list[i] == null || list[i].skillInfo == null)
                continue;

            if (list[i].skillInfo.id == skillId)
            {
                list.RemoveAt(i);
                return;
            }
        }
    }

    void AddNewElement()
    {
        elementLvInfoList = new List<LvInfo>();

        elementInfo = new ElementInfo();
        elementInfoList.Add(elementInfo);

        elementIndex = elementInfoList.Count - 1;

        AddElementLv();
        Repaint();
    }

    void AddElementLv()
    {
        if (elementInfo == null)
            return;

        LvInfo elementLvInfo =
            new LvInfo(elementLvInfoList.Count + 1);

        elementLvInfo.element = elementInfo.element;
        elementLvInfoList.Add(elementLvInfo);
        elementInfo.lvInfoList = elementLvInfoList;

        lvIndex = elementLvInfoList.Count - 1;
        ChineseDisplayField.Instance().lvIndex = lvIndex;
    }

    void RemoveThisElement()
    {
        if (elementInfoList.Count == 0)
            return;

        elementInfoList.RemoveAt(elementIndex);

        if (elementInfoList.Count <= 0)
        {
            elementIndex = 0;
            AddNewElement();
            return;
        }

        elementIndex = Mathf.Clamp(
            elementIndex - 1,
            0,
            elementInfoList.Count - 1
        );

        elementInfo = elementInfoList[elementIndex];
        elementLvInfoList = elementInfo.lvInfoList;
        ChangeSkillIndex();
        Repaint();
    }

    void RemoveThisElementLv()
    {
        if (elementLvInfoList == null ||
            elementLvInfoList.Count == 0)
            return;

        elementLvInfoList.RemoveAt(elementLvInfoList.Count - 1);

        if (elementLvInfoList.Count <= 0)
            AddElementLv();
        else
        {
            lvIndex = Mathf.Clamp(
                lvIndex,
                0,
                elementLvInfoList.Count - 1
            );
            ChineseDisplayField.Instance().lvIndex = lvIndex;
        }

        Repaint();
    }

    private void ChangeItemInfo()
    {
        elementInfoList = new List<ElementInfo>();

        if (itemInfo.elementInfoList == null ||
            itemInfo.elementInfoList.Count <= 0)
        {
            AddNewElement();
        }
        else
        {
            for (int i = 0; i < itemInfo.elementInfoList.Count; i++)
                elementInfoList.Add(itemInfo.elementInfoList[i]);

            elementIndex = 0;
            elementInfo = elementInfoList[0];
            elementLvInfoList = elementInfo.lvInfoList ?? new List<LvInfo>();
        }

        beforeItemIndex = itemIndex;
        beforeElementIndex = elementIndex;
        ChangeSkillIndex();
    }

    private void ChangeSkillIndex()
    {
        beforeElementIndex = elementIndex;
        beforeLvIndex = lvIndex;

        if (elementInfo != null)
        {
            elementLvInfoList =
                elementInfo.lvInfoList ?? new List<LvInfo>();
        }
    }

    private void SaveElementData()
    {
        for (int i = 0; i < elementInfoList.Count; i++)
        {
            ElementInfo currentElement = elementInfoList[i];

            if (currentElement == null ||
                currentElement.lvInfoList == null)
                continue;

            for (int j = 0; j < currentElement.lvInfoList.Count; j++)
            {
                LvInfo lvInfo = currentElement.lvInfoList[j];
                lvInfo.element = currentElement.element;

                SetSkillNeedInfo(
                    lvInfo.initiactiveSkillInfoList,
                    lvInfo.lvId,
                    currentElement.element
                );

                SetSkillNeedInfo(
                    lvInfo.passivitySkillInfoList,
                    lvInfo.lvId,
                    currentElement.element
                );
            }
        }

        itemInfo.elementInfoList = elementInfoList;
        DataMgr.Instance().SaveItemInfo(itemInfo);

        EditorUtility.DisplayDialog(
            "保存成功",
            "元素技能、元素等级以及技能数值配置已经保存。",
            "确定"
        );
    }

    private void SetSkillNeedInfo(
        List<LvSkillInfo> list,
        int lv,
        E_ElementStats element)
    {
        if (list == null)
            return;

        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] == null || list[i].skillInfo == null)
                continue;

            list[i].skillInfo.needLv = lv;
            list[i].skillInfo.needElement = element;
        }
    }

    private void OnDisable()
    {
        ChineseDisplayField.Instance().lvIndex = 0;
    }
}
