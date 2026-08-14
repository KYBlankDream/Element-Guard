using Codice.CM.Common;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class ElementAndAtkWall : EditorWindow
{
    private List<ItemInfo> itemInfoList = new List<ItemInfo>(); // 存储数据
    ItemInfo itemInfo;
    int itemIndex = 0;
    int beforeItemIndex = -1;

    List<ElementInfo> elementInfoList = new List<ElementInfo>();//存储元素数据
    ElementInfo elementInfo;
    string[] elementNames;
    int elementIndex = 0;
    int beforeElementIndex;
    List<LvInfo> elementLvInfoList = new List<LvInfo>();//元素的等级数据列表
    int lvIndex = 0;
    int beforeLvIndex = 0;


    List<SkillInfo> skillInfoList = new List<SkillInfo>();
    int initiactiveSkillSelectGroupIndex = 0;
    int passivitySkillSelectGroupIndex = 0;
    string[] initiactiveNames;
    string[] passivityNames;
    List<string> initiactiveNamesCount;
    List<string> passivityNamesCount;


    [MenuItem("编辑器拓展/道具/元素和攻击塔")]
    public static void Create()
    {
        EditorWindow win = EditorWindow.GetWindow(typeof(ElementAndAtkWall));
        win.Show();
    }

    private void OnEnable()
    {
        List<ItemInfo> list = DataMgr.Instance().GetAllItemInfo();

        foreach (ItemInfo item in list)
        {
            if (item.tab == E_UITab.AtkWall)
            {
                itemInfoList.Add(item);
            }
        }

        if (itemInfoList.Count == 0)
            Debug.LogError("并没有AtkWall标签的数据");
        itemInfo = itemInfoList[0];
        ChangeItemInfo();


        skillInfoList = DataMgr.Instance().GetAllSkillInfo();
    }


    private void OnGUI()
    {
        lvIndex = ChineseDisplayField.Instance().lvIndex;

        if (itemInfo != null)
        {
            string[] itemNames = new string[itemInfoList.Count];
            for (int i = 0; i < itemInfoList.Count; i++)
            {
                itemNames[i] = itemInfoList[i].itemName;
            }
           itemIndex = EditorGUILayout.Popup("选择攻击塔:", itemIndex, itemNames);
        }

        if(beforeItemIndex != itemIndex)
        {
            beforeItemIndex = itemIndex;
            itemInfo = itemInfoList[itemIndex];
            ChangeItemInfo();
            ChangeSkillIndex();
        }
        if(beforeElementIndex != elementIndex)
        {
            beforeElementIndex = elementIndex;
            elementInfo = elementInfoList[elementIndex];
            elementLvInfoList = elementInfo.lvInfoList;
            ChangeSkillIndex();
        }

        if (beforeLvIndex != lvIndex)
        {
            ChangeSkillIndex();
        }


        elementNames = new string[elementInfoList.Count];
        for (int i = 0; i < elementNames.Length; i++)
        {
            elementNames[i] = elementInfoList[i].element.ToString();
        }
        elementIndex = EditorGUILayout.Popup("查看哪个元素", elementIndex, elementNames);
        if (itemInfo.tab == E_UITab.AtkWall)
        {
            ChineseDisplayField.Instance().DrawFields(elementInfo);
        }

        //技能信息部分
        SkillInfo();


        if (GUILayout.Button("添加新元素"))
        {
            for (int i = 0; i < elementInfoList.Count; i++)
            {
                if (elementInfoList[i].element == E_ElementStats.None)
                {
                    EditorUtility.DisplayDialog("", "你应该查看一下是否有None元素没有被设置", "确定");
                    return;
                }
            }
            AddNewElement();
        }
        if (GUILayout.Button("移除该元素"))
        {
            if (EditorUtility.DisplayDialogComplex("", "确定移除该元素", "确定", "取消", "否") == 0)
                RemoveThisElement();

        }

        if (GUILayout.Button("保存元素数据"))
        {
            if (EditorUtility.DisplayDialogComplex("", "确定保存数据", "确定", "取消", "否") == 0)
            {
                for (int i = 0; i < elementInfoList.Count; i++)
                {
                    for (int j = 0; j < elementInfoList[i].lvInfoList.Count; j++)
                    {
                        elementInfoList[i].lvInfoList[j].element = elementInfoList[i].element;
                    }
                }

                itemInfo.elementInfoList = elementInfoList;
                DataMgr.Instance().SaveItemInfo(itemInfo);
            }

        }

        if (GUILayout.Button("添加该元素等级"))
        {
            AddElementLv();
        }
        if (GUILayout.Button("移除最后一个等级"))
        {
            if (EditorUtility.DisplayDialogComplex("", "确定移除该等级", "确定", "取消", "否") == 0)
                RemoveThisElementLv();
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
        LvInfo elementLvInfo = new LvInfo(elementLvInfoList.Count + 1);

        elementLvInfoList.Add(elementLvInfo);

        elementInfo.lvInfoList = elementLvInfoList;

        lvIndex = elementLvInfoList.Count-1;
        ChineseDisplayField.Instance().lvIndex = lvIndex;
    }
    void RemoveThisElement()
    {
        elementInfoList.Remove(elementInfo);
        elementIndex = 0;

        if (elementInfoList.Count <= 0)
            AddNewElement();
        Repaint();
    }
    void RemoveThisElementLv()
    {
        elementLvInfoList.RemoveAt(elementLvInfoList.Count-1);
        lvIndex = 0;

        ChineseDisplayField.Instance().lvIndex = lvIndex;

        if (elementLvInfoList.Count <= 0)
            AddElementLv();
        Repaint();
    }


    private void ChangeItemInfo()
    {
        elementInfoList = new List<ElementInfo>();

        if (itemInfo.elementInfoList.Count <= 0)
            AddNewElement();
        else
        {
            ElementInfo element;
            for (int i = 0; i < itemInfo.elementInfoList.Count; i++)
            {
                element = itemInfo.elementInfoList[i];
                elementInfoList.Add(element);
            }

            elementInfo = elementInfoList[0];
            elementLvInfoList = elementInfo.lvInfoList;
        }
        elementIndex = 0;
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


            initiactiveSkillSelectGroupIndex = EditorGUILayout.MaskField("主动技能",initiactiveSkillSelectGroupIndex, initiactiveNames);
            passivitySkillSelectGroupIndex = EditorGUILayout.MaskField("被动技能", passivitySkillSelectGroupIndex, passivityNames);

            //string[] skills = this.GetSelectedNames(initiactiveSkillSelectGroupIndex, initiactiveNames);
            //for (int i = 0; i < skills.Length; i++)
            //{
            //    elementLvInfoList[lvIndex].initiactiveSkillInfoList.Add(DataMgr.Instance().GetSkillInfo(skills[i]));
            //}

            //skills = this.GetSelectedNames(passivitySkillSelectGroupIndex, passivityNames);
            //for (int i = 0; i < skills.Length; i++)
            //{
            //    elementLvInfoList[lvIndex].passivitySkillInfoList.Add(DataMgr.Instance().GetSkillInfo(skills[i]));
            //}
        }
    }


    private void ChangeSkillIndex()
    {
        beforeLvIndex = lvIndex;
        //initiactiveSkillIndex = DataMgr.Instance().GetSkillIndex(elementLvInfoList[lvIndex].initiactiveSkillInfoList.skillName, true);
        //passivitySkillIndex = DataMgr.Instance().GetSkillIndex(elementLvInfoList[lvIndex].passivitySkillInfoList.skillName, false);
    }



    private void OnDisable()
    {
        ChineseDisplayField.Instance().lvIndex = 0;
    }

}
