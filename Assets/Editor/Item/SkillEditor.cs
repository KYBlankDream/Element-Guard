using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class SkillEditor : EditorWindow
{
    // =========================================================
    // 数据
    // =========================================================

    private List<SkillInfo> skillInfoList = new List<SkillInfo>();
    private List<BuffInfo> buffInfoList = new List<BuffInfo>();

    // 当前正在编辑的副本
    private SkillInfo editingSkill;

    // 当前选择的技能
    private int skillSelectedIndex = 0;

    //当前选择的Buff
    private int buffSelectedIndex = 0;

    // 是否正在编辑已经保存的技能
    private bool isEditingExistingSkill = false;

    // 是否有未保存修改
    private bool isDirty = false;

    private string[] skillNames = new string[0];
    private string[] buffNames = new string[0];

    private Vector2 scroll;


    // =========================================================
    // 创建
    // =========================================================

    [MenuItem("编辑器拓展/道具/技能")]
    public static void Create()
    {
        SkillEditor window = GetWindow<SkillEditor>("技能");

        window.Show();
    }


    // =========================================================
    // 初始化
    // =========================================================

    private void OnEnable()
    {
        skillInfoList = DataMgr.Instance().GetAllSkillInfo();
        buffInfoList = BuffDataMgr.Instance().GetAllBuffInfo();

        RefreshSkillNames();
        RefreashBuffNames();

        if (skillInfoList.Count > 0)
        {
            skillSelectedIndex = 0;
            LoadSkillForEdit(skillSelectedIndex);
        }
        else
        {
            editingSkill = null;
            isEditingExistingSkill = false;
            isDirty = false;
        }
    }


    // =========================================================
    // GUI
    // =========================================================

    private void OnGUI()
    {
        EditorGUILayout.Space(10);

        DrawSkillSelector();

        EditorGUILayout.Space(10);

        if (editingSkill == null)
        {
            EditorGUILayout.HelpBox("当前没有正在编辑的技能",MessageType.Info);

            if (GUILayout.Button("新建技能"))
            {
                CreateNewSkill();
            }

            return;
        }

        scroll = EditorGUILayout.BeginScrollView(scroll);

        DrawSkillInfo();

        EditorGUILayout.Space(20);

        DrawBottomButtons();

        EditorGUILayout.EndScrollView();
    }


    // =========================================================
    // 技能选择
    // =========================================================

    private void DrawSkillSelector()
    {
        EditorGUILayout.BeginHorizontal();

        EditorGUILayout.LabelField("当前技能",GUILayout.Width(70));

        if (skillNames.Length > 0)
        {
            int newIndex = EditorGUILayout.Popup(skillSelectedIndex,skillNames);

            if (newIndex != skillSelectedIndex)
            {
                if (!CheckBeforeSwitch())
                {
                    EditorGUILayout.EndHorizontal();
                    return;
                }

                skillSelectedIndex = newIndex;

                LoadSkillForEdit(skillSelectedIndex);
            }
        }
        else
        {
            EditorGUILayout.LabelField("暂无技能");
        }

        if (GUILayout.Button("新建",GUILayout.Width(70)))
        {
            if (!CheckBeforeSwitch())
            {
                EditorGUILayout.EndHorizontal();
                return;
            }

            CreateNewSkill();
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.LabelField("技能数量：" + skillInfoList.Count);
    }


    // =========================================================
    // 加载技能
    // =========================================================

    private void LoadSkillForEdit(int index)
    {
        if (index < 0 || index >= skillInfoList.Count)
        {
            editingSkill = null;
            return;
        }

        SkillInfo source = skillInfoList[index];

        // SkillInfo 目前没有 Clone 方法的话，
        // 这里先直接引用。
        //
        // 如果你的 SkillInfo 后面增加 Clone，
        // 建议改成：
        //
        // editingSkill = source.Clone();

        editingSkill = CloneSkillInfo(source);

        isEditingExistingSkill = true;
        isDirty = false;
    }


    // =========================================================
    // 新建技能
    // =========================================================

    private void CreateNewSkill()
    {
        editingSkill = new SkillInfo();

        editingSkill.id =
            GetNextSkillId();

        editingSkill.skillName =
            "新技能";

        editingSkill.iconName = "";

        editingSkill.isAuto = false;

        editingSkill.description = "";

        editingSkill.skillType =
            default;

        editingSkill.skillTriggerType =
            default;

        isEditingExistingSkill = false;

        isDirty = true;
    }


    // =========================================================
    // 技能信息
    // =========================================================

    private void DrawSkillInfo()
    {
        EditorGUILayout.LabelField("技能基础信息",EditorStyles.boldLabel);

        EditorGUILayout.BeginVertical("box");


        // -----------------------------------------------------
        // ID
        // -----------------------------------------------------

        EditorGUI.BeginDisabledGroup(isEditingExistingSkill);

        int oldId =editingSkill.id;

        int newId =EditorGUILayout.IntField("技能ID",oldId);

        if (newId != oldId)
        {
            editingSkill.id = newId;
            isDirty = true;
        }

        EditorGUI.EndDisabledGroup();


        // -----------------------------------------------------
        // 技能名字
        // -----------------------------------------------------

        DrawTextField("技能名字",ref editingSkill.skillName);


        // -----------------------------------------------------
        // 图片
        // -----------------------------------------------------

        DrawTextField("图片名字",ref editingSkill.iconName);


        // -----------------------------------------------------
        // 是否自动
        // -----------------------------------------------------

        bool oldAuto = editingSkill.isAuto;

        editingSkill.isAuto =EditorGUILayout.Toggle("是否是自动",editingSkill.isAuto);

        if (oldAuto != editingSkill.isAuto)
            isDirty = true;


        // -----------------------------------------------------
        // 描述
        // -----------------------------------------------------

        EditorGUILayout.LabelField("描述");
        EditorGUILayout.Space(1);

        string oldDescription = editingSkill.description;

        editingSkill.description =EditorGUILayout.TextArea(editingSkill.description,GUILayout.MinHeight(60));

        if (oldDescription != editingSkill.description)
            isDirty = true;


        // -----------------------------------------------------
        // 技能类型
        // -----------------------------------------------------

        E_SkillType oldSkillType =editingSkill.skillType;

        editingSkill.skillType =(E_SkillType)EditorGUILayout.EnumPopup("技能类型",editingSkill.skillType);

        if (oldSkillType != editingSkill.skillType)
            isDirty = true;


        // -----------------------------------------------------
        // 技能触发类型
        // -----------------------------------------------------

        E_SkillTriggerType oldTriggerType =editingSkill.skillTriggerType;

        editingSkill.skillTriggerType =(E_SkillTriggerType)EditorGUILayout.EnumPopup("技能触发类型",editingSkill.skillTriggerType);

        if (oldTriggerType != editingSkill.skillTriggerType)
            isDirty = true;

        // -----------------------------------------------------
        // 拥有的Buff
        // -----------------------------------------------------
        EditorGUILayout.LabelField("技能 Buff 配置",EditorStyles.boldLabel);
        List<int> buffIdList = new List<int>();

        for (int i = 0; i < buffInfoList.Count; i++)
        {
            BuffInfo buffInfo = buffInfoList[i];


            bool isSelected = editingSkill.buffIdList.Contains(buffInfo.buffId);

            bool newSelected = EditorGUILayout.ToggleLeft(
                buffInfo.buffName,
                isSelected
            );

            if (newSelected != isSelected)
            {
                if (newSelected)
                {
                    if (!editingSkill.buffIdList.Contains(buffInfo.buffId))
                    {
                        editingSkill.buffIdList.Add(buffInfo.buffId);
                    }
                }
                else
                {
                    editingSkill.buffIdList.Remove(buffInfo.buffId);
                }
            }
        }


        EditorGUILayout.EndVertical();

        EditorGUILayout.Space(10);

        EditorGUILayout.HelpBox(
            "技能的具体数值、Buff具体参数、冷却、持续时间等效果参数，不在这里配置。\n" +
            "这些数据由实体自己的等级配置决定",
            MessageType.Info
        );
    }


    // =========================================================
    // 底部按钮
    // =========================================================

    private void DrawBottomButtons()
    {
        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button(
            "保存当前技能",
            GUILayout.Height(35)))
        {
            SaveCurrentSkill();
        }

        if (GUILayout.Button(
            "放弃当前修改",
            GUILayout.Height(35)))
        {
            DiscardCurrentChanges();
        }

        if (isEditingExistingSkill)
        {
            if (GUILayout.Button(
                "删除技能",
                GUILayout.Height(35)))
            {
                RemoveCurrentSkill();
            }
        }

        EditorGUILayout.EndHorizontal();


        if (isDirty)
        {
            EditorGUILayout.HelpBox(
                "当前技能有未保存的修改。",
                MessageType.Warning
            );
        }
    }


    // =========================================================
    // 保存
    // =========================================================

    private void SaveCurrentSkill()
    {
        if (editingSkill == null)
            return;


        if (editingSkill.id <= 0)
        {
            EditorUtility.DisplayDialog(
                "保存失败",
                "技能ID必须大于0。",
                "确定"
            );

            return;
        }


        if (string.IsNullOrWhiteSpace(
            editingSkill.skillName))
        {
            EditorUtility.DisplayDialog(
                "保存失败",
                "技能名字不能为空。",
                "确定"
            );

            return;
        }


        // 防止ID重复
        for (int i = 0;
             i < skillInfoList.Count;
             i++)
        {
            if (i == skillSelectedIndex)
                continue;

            if (skillInfoList[i].id ==
                editingSkill.id)
            {
                EditorUtility.DisplayDialog(
                    "保存失败",
                    "技能ID已经存在。",
                    "确定"
                );

                return;
            }
        }


        // =====================================================
        // 新建
        // =====================================================

        if (!isEditingExistingSkill)
        {
            skillInfoList.Add(
                editingSkill
            );

            skillSelectedIndex =
                skillInfoList.Count - 1;

            isEditingExistingSkill = true;
        }

        // =====================================================
        // 修改已有技能
        // =====================================================

        else
        {
            skillInfoList[skillSelectedIndex] =
                editingSkill;
        }


        DataMgr.Instance().SaveSkillData(
            skillInfoList
        );

        RefreshSkillNames();

        isDirty = false;

        EditorUtility.DisplayDialog(
            "保存成功",
            "技能保存成功。",
            "确定"
        );
    }


    // =========================================================
    // 放弃修改
    // =========================================================

    private void DiscardCurrentChanges()
    {
        if (!isDirty)
            return;


        if (!isEditingExistingSkill)
        {
            // 新技能还没有保存
            editingSkill = null;

            isDirty = false;

            return;
        }


        // 重新从数据读取
        LoadSkillForEdit(
            skillSelectedIndex
        );
    }


    // =========================================================
    // 切换前检查
    // =========================================================

    private bool CheckBeforeSwitch()
    {
        if (!isDirty)
            return true;


        int result =
            EditorUtility.DisplayDialogComplex(
                "存在未保存的修改",
                "当前技能有未保存的修改。",
                "保存",
                "取消",
                "不保存"
            );


        // 保存
        if (result == 0)
        {
            SaveCurrentSkill();

            if (isDirty)
                return false;

            return true;
        }


        // 取消
        if (result == 1)
        {
            return false;
        }


        // 不保存
        if (result == 2)
        {
            if (isEditingExistingSkill)
            {
                LoadSkillForEdit(
                    skillSelectedIndex
                );
            }
            else
            {
                editingSkill = null;

                isEditingExistingSkill = false;

                isDirty = false;
            }

            return true;
        }


        return false;
    }


    // =========================================================
    // 删除
    // =========================================================

    private void RemoveCurrentSkill()
    {
        if (!isEditingExistingSkill ||
            editingSkill == null)
        {
            return;
        }


        bool confirm =
            EditorUtility.DisplayDialog(
                "删除技能",
                "确定要删除：\n\n" +
                editingSkill.skillName +
                "\n\nID：" +
                editingSkill.id,
                "删除",
                "取消"
            );


        if (!confirm)
            return;


        skillInfoList.RemoveAt(
            skillSelectedIndex
        );


        DataMgr.Instance().SaveSkillData(
            skillInfoList
        );


        RefreshSkillNames();


        if (skillInfoList.Count > 0)
        {
            skillSelectedIndex =
                Mathf.Clamp(
                    skillSelectedIndex,
                    0,
                    skillInfoList.Count - 1
                );

            LoadSkillForEdit(
                skillSelectedIndex
            );
        }
        else
        {
            editingSkill = null;

            isEditingExistingSkill = false;

            isDirty = false;
        }
    }


    // =========================================================
    // 工具
    // =========================================================

    private void RefreshSkillNames()
    {
        skillNames =
            new string[
                skillInfoList.Count
            ];

        for (int i = 0;
             i < skillNames.Length;
             i++)
        {
            skillNames[i] =
                skillInfoList[i].skillName;
        }
    }

    private void RefreashBuffNames()
    {
        buffNames = new string[buffInfoList.Count];
        for (int i = 0; i < buffNames.Length; i++)
        {
            buffNames[i] = buffInfoList[i].buffName;
        }
    }

    private int GetNextSkillId()
    {
        int id = 1;

        while (true)
        {
            bool hasId = false;

            for (int i = 0;
                 i < skillInfoList.Count;
                 i++)
            {
                if (skillInfoList[i].id == id)
                {
                    hasId = true;
                    break;
                }
            }

            if (!hasId)
                return id;

            id++;
        }
    }


    private void DrawTextField(
        string label,
        ref string value)
    {
        string oldValue = value;

        value =
            EditorGUILayout.TextField(
                label,
                value
            );

        if (oldValue != value)
            isDirty = true;
    }


    // =========================================================
    // SkillInfo复制
    // =========================================================

    private SkillInfo CloneSkillInfo(
        SkillInfo source)
    {
        SkillInfo clone =
            new SkillInfo();

        clone.skillName =
            source.skillName;

        clone.id =
            source.id;

        clone.iconName =
            source.iconName;

        clone.isAuto =
            source.isAuto;

        clone.coolTime =
            source.coolTime;

        clone.mp =
            source.mp;

        clone.description =
            source.description;

        clone.skillType =
            source.skillType;

        clone.skillTriggerType =
            source.skillTriggerType;

        clone.needLv =
            source.needLv;

        clone.needElement =
            source.needElement;

        clone.buffIdList =
            source.buffIdList != null
                ? new List<int>(
                    source.buffIdList)
                : new List<int>();

        clone.skillEffectType =
            source.skillEffectType;

        clone.isOnlyRelease =
            source.isOnlyRelease;

        clone.effectName =
            source.effectName;

        clone.radius =
            source.radius;

        clone.valueList =
            source.valueList != null
                ? (float[])source.valueList.Clone()
                : new float[1];

        clone.duration =
            source.duration;

        clone.isInfinityTime =
            source.isInfinityTime;

        clone.damageIntervalTime =
            source.damageIntervalTime;

        clone.isProbabilityTrigger =
            source.isProbabilityTrigger;

        clone.triggerProbability =
            source.triggerProbability;

        return clone;
    }
}