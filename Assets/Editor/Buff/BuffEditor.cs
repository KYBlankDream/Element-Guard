using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class BuffEditor : EditorWindow
{
    private BuffData buffData;

    /// <summary>
    /// 当前正在编辑的Buff副本
    /// 注意：不是数据库里的原始Buff
    /// </summary>
    private BuffInfo editingBuff;

    /// <summary>
    /// 当前选中的Buff在列表中的索引
    /// </summary>
    private int selectedIndex = 0;

    /// <summary>
    /// 是否正在编辑已有Buff
    /// </summary>
    private bool isEditingExistingBuff = false;

    /// <summary>
    /// 是否有未保存修改
    /// </summary>
    private bool isDirty = false;

    private Vector2 scroll;

    private string[] buffNames = new string[0];

    // 添加属性时使用
    private int newStatIndex = 0;

    private Dictionary<string, string> characterStatsNameDic =
        new Dictionary<string, string>();

    private string[] characterStatsDisplayNames;


    [MenuItem("编辑器拓展/Buff系统")]
    public static void Create()
    {
        BuffEditor window =
            GetWindow<BuffEditor>("Buff系统");

        window.Show();
    }


    private void OnEnable()
    {
        AddCharacterStatsNameDic();

        buffData = BuffDataMgr.Instance().buffData;

        RefreshBuffNames();

        //判断Buff数据中是否有Buff
        //如果有
        if (buffData.buffInfoList.Count > 0)
        {
            //当前选择的Buff是第一个
            //并且加载所选择的这个Buff
            selectedIndex = 0;
            LoadBuffForEdit(selectedIndex);
        }
        //如果没有
        else
        {
            editingBuff = null;
            isEditingExistingBuff = false;
            isDirty = false;
        }
    }


    private void OnDisable()
    {
        
    }


    private void OnGUI()
    {
        if (buffData == null)
        {
            buffData =
                BuffDataMgr.Instance().buffData;
        }

        EditorGUILayout.Space(10);

        DrawBuffSelector();

        EditorGUILayout.Space(10);

        if (editingBuff == null)
        {
            EditorGUILayout.HelpBox(
                "当前没有正在编辑的Buff",
                MessageType.Info
            );

            if (GUILayout.Button("新建Buff"))
            {
                CreateNewBuff();
            }

            return;
        }


        scroll = EditorGUILayout.BeginScrollView(scroll);

        DrawBasicInfo();

        EditorGUILayout.Space(15);

        DrawTimeInfo();

        EditorGUILayout.Space(15);

        DrawUpdateInfo();

        EditorGUILayout.Space(15);

        DrawBuffChangeInfo();

        EditorGUILayout.Space(20);

        DrawBottomButtons();

        EditorGUILayout.EndScrollView();
    }


    // =========================================================
    // Buff选择
    // =========================================================

    private void DrawBuffSelector()
    {
        EditorGUILayout.BeginHorizontal();

        EditorGUILayout.LabelField(
            "当前Buff",
            GUILayout.Width(80)
        );

        if (buffNames.Length > 0)
        {
            int newIndex = EditorGUILayout.Popup(
                selectedIndex,
                buffNames
            );

            if (newIndex != selectedIndex)
            {
                if (!CheckBeforeSwitch())
                {
                    EditorGUILayout.EndHorizontal();
                    return;
                }

                selectedIndex = newIndex;

                LoadBuffForEdit(selectedIndex);
            }
        }
        else
        {
            EditorGUILayout.LabelField("暂无Buff");
        }

        if (GUILayout.Button(
            "新建",
            GUILayout.Width(70)))
        {
            if (!CheckBeforeSwitch())
            {
                EditorGUILayout.EndHorizontal();
                return;
            }

            CreateNewBuff();
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.LabelField(
            "Buff数量：" +
            buffData.buffInfoList.Count
        );
    }


    // =========================================================
    // 加载Buff
    // =========================================================

    private void LoadBuffForEdit(int index)
    {
        if (index < 0 ||
            index >= buffData.buffInfoList.Count)
        {
            editingBuff = null;
            return;
        }

        BuffInfo source =
            buffData.buffInfoList[index];

        // 重点：Clone
        editingBuff = source.Clone();

        isEditingExistingBuff = true;

        isDirty = false;

        newStatIndex = 0;
    }


    // =========================================================
    // 新建Buff
    // =========================================================

    private void CreateNewBuff()
    {
        editingBuff = new BuffInfo();

        editingBuff.buffId =
            GetNextBuffId();

        editingBuff.buffName =
            "新Buff";

        editingBuff.type =
            default;

        editingBuff.effect =
            "";

        editingBuff.iconResPath =
            "";

        editingBuff.maxTier = 1;

        editingBuff.priority = 0;

        editingBuff.tagList = 0;

        editingBuff.isPermanent = false;

        editingBuff.duration = 1;

        editingBuff.intervalTime = 1;

        editingBuff.buffChangeDic =
            new Dictionary<string, PercentAndValue>();

        isEditingExistingBuff = false;

        isDirty = true;

        newStatIndex = 0;
    }


    private int GetNextBuffId()
    {
        int id = 1;

        while (BuffDataMgr.Instance().IsHasThisId(id))
        {
            id++;
        }

        return id;
    }


    // =========================================================
    // 基础信息
    // =========================================================

    private void DrawBasicInfo()
    {
        EditorGUILayout.LabelField(
            "Buff基础信息",
            EditorStyles.boldLabel
        );

        EditorGUILayout.BeginVertical("box");

        // ID
        if (isEditingExistingBuff)
        {
            EditorGUI.BeginDisabledGroup(true);

            EditorGUILayout.IntField(
                "Buff ID",
                editingBuff.buffId
            );

            EditorGUI.EndDisabledGroup();
        }
        else
        {
            int oldId =
                editingBuff.buffId;

            int newId =
                EditorGUILayout.IntField(
                    "Buff ID",
                    oldId
                );

            if (newId != oldId)
            {
                editingBuff.buffId = newId;
                isDirty = true;
            }
        }


        DrawTextField(
            "Buff名字",
            ref editingBuff.buffName
        );


        editingBuff.type =
            (E_BuffType)EditorGUILayout.EnumPopup(
                "Buff类型",
                editingBuff.type
            );


        DrawTextField(
            "Buff效果",
            ref editingBuff.effect
        );


        DrawTextField(
            "图片资源路径",
            ref editingBuff.iconResPath
        );


        // 图片预览
        DrawIconPreview();


        editingBuff.maxTier =
            EditorGUILayout.IntField(
                "最大层数",
                editingBuff.maxTier
            );


        editingBuff.priority =
            EditorGUILayout.IntField(
                "优先级",
                editingBuff.priority
            );


        E_ElementStats tag =
            (E_ElementStats)editingBuff.tagList;

        E_ElementStats newTag =
            (E_ElementStats)EditorGUILayout.EnumFlagsField(
                "Buff标签",
                tag
            );

        if (newTag != tag)
        {
            editingBuff.tagList =
                (int)newTag;

            isDirty = true;
        }

        EditorGUILayout.EndVertical();
    }


    private void DrawIconPreview()
    {
        if (string.IsNullOrEmpty(
            editingBuff.iconResPath))
        {
            return;
        }

        Sprite icon =
            ResMgr.Instance().LoadRes<Sprite>(
                editingBuff.iconResPath
            );

        if (icon == null)
        {
            EditorGUILayout.HelpBox(
                "没有找到对应的图片资源",
                MessageType.Warning
            );

            return;
        }

        GUILayout.Label(
            "图片预览"
        );

        Rect rect =
            GUILayoutUtility.GetRect(
                100,
                100,
                GUILayout.Width(100),
                GUILayout.Height(100)
            );

        EditorGUI.DrawPreviewTexture(
            rect,
            icon.texture
        );
    }


    // =========================================================
    // 时间
    // =========================================================

    private void DrawTimeInfo()
    {
        EditorGUILayout.LabelField(
            "时间设置",
            EditorStyles.boldLabel
        );

        EditorGUILayout.BeginVertical("box");

        bool oldPermanent =
            editingBuff.isPermanent;

        editingBuff.isPermanent =
            EditorGUILayout.Toggle(
                "是否永久",
                editingBuff.isPermanent
            );

        if (oldPermanent != editingBuff.isPermanent)
            isDirty = true;


        EditorGUI.BeginDisabledGroup(
            editingBuff.isPermanent
        );

        DrawFloatField(
            "持续时间",
            ref editingBuff.duration
        );

        DrawFloatField(
            "触发间隔",
            ref editingBuff.intervalTime
        );

        EditorGUI.EndDisabledGroup();

        EditorGUILayout.EndVertical();
    }


    // =========================================================
    // 添加/移除方式
    // =========================================================

    private void DrawUpdateInfo()
    {
        EditorGUILayout.LabelField(
            "Buff更新方式",
            EditorStyles.boldLabel
        );

        EditorGUILayout.BeginVertical("box");

        E_BuffAddUpdate oldAdd =
            editingBuff.buffAddUpdate;

        editingBuff.buffAddUpdate =
            (E_BuffAddUpdate)EditorGUILayout.EnumPopup(
                "添加Buff时",
                editingBuff.buffAddUpdate
            );

        if (oldAdd != editingBuff.buffAddUpdate)
            isDirty = true;


        E_BuffRemoveUpdate oldRemove =
            editingBuff.buffRemoveUpdate;

        editingBuff.buffRemoveUpdate =
            (E_BuffRemoveUpdate)EditorGUILayout.EnumPopup(
                "移除Buff时",
                editingBuff.buffRemoveUpdate
            );

        if (oldRemove != editingBuff.buffRemoveUpdate)
            isDirty = true;

        EditorGUILayout.EndVertical();
    }


    // =========================================================
    // Buff修改属性
    // =========================================================

    private void DrawBuffChangeInfo()
    {
        EditorGUILayout.LabelField(
            "Buff修改属性",
            EditorStyles.boldLabel
        );

        EditorGUILayout.BeginVertical("box");

        if (editingBuff.buffChangeDic == null)
        {
            editingBuff.buffChangeDic =
                new Dictionary<string, PercentAndValue>();
        }


        List<string> removeList =
            new List<string>();


        foreach (var item in editingBuff.buffChangeDic)
        {
            string key = item.Key;

            PercentAndValue value =
                item.Value;

            EditorGUILayout.BeginVertical("box");

            EditorGUILayout.BeginHorizontal();

            string displayName =
                GetStatDisplayName(key);

            EditorGUILayout.LabelField(
                displayName,
                EditorStyles.boldLabel
            );

            if (GUILayout.Button(
                "删除",
                GUILayout.Width(60)))
            {
                removeList.Add(key);
            }

            EditorGUILayout.EndHorizontal();


            if (value == null)
            {
                value =
                    new PercentAndValue(
                        0,
                        false,
                        false
                    );

                editingBuff.buffChangeDic[key] =
                    value;

                isDirty = true;
            }


            float oldValue =
                value.value;

            value.value =
                EditorGUILayout.FloatField(
                    "数值",
                    value.value
                );

            if (oldValue != value.value)
                isDirty = true;


            bool oldPercent =
                value.isPercent;

            value.isPercent =
                EditorGUILayout.Toggle(
                    "是否百分比",
                    value.isPercent
                );

            if (oldPercent != value.isPercent)
                isDirty = true;


            if (value.isPercent)
            {
                bool oldMaxOrCurrent =
                    value.isMaxOrCurrent;

                value.isMaxOrCurrent =
                    EditorGUILayout.Toggle(
                        "使用最大值计算",
                        value.isMaxOrCurrent
                    );

                if (oldMaxOrCurrent !=
                    value.isMaxOrCurrent)
                {
                    isDirty = true;
                }
            }

            EditorGUILayout.EndVertical();
        }


        // 删除
        foreach (string key in removeList)
        {
            editingBuff.buffChangeDic.Remove(key);
            isDirty = true;
        }


        EditorGUILayout.Space(10);

        DrawAddStat();


        EditorGUILayout.EndVertical();
    }


    private void DrawAddStat()
    {
        if (characterStatsDisplayNames == null ||
            characterStatsDisplayNames.Length == 0)
        {
            return;
        }


        EditorGUILayout.BeginHorizontal();

        newStatIndex =
            EditorGUILayout.Popup(
                "添加属性",
                newStatIndex,
                characterStatsDisplayNames
            );


        if (GUILayout.Button(
            "添加",
            GUILayout.Width(70)))
        {
            AddStat();
        }

        EditorGUILayout.EndHorizontal();
    }


    private void AddStat()
    {
        if (newStatIndex < 0 ||
            newStatIndex >=
            characterStatsDisplayNames.Length)
        {
            return;
        }

        string displayName =
            characterStatsDisplayNames[newStatIndex];

        string key =
            characterStatsNameDic.GetKeyByValue(
                displayName
            );


        if (string.IsNullOrEmpty(key))
        {
            return;
        }


        if (editingBuff.buffChangeDic.ContainsKey(key))
        {
            EditorUtility.DisplayDialog(
                "添加失败",
                "这个属性已经存在。",
                "确定"
            );

            return;
        }


        editingBuff.buffChangeDic.Add(
            key,
            new PercentAndValue(
                0,
                false,
                false
            )
        );

        isDirty = true;
    }


    // =========================================================
    // 底部按钮
    // =========================================================

    private void DrawBottomButtons()
    {
        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button(
            "保存当前Buff",
            GUILayout.Height(35)))
        {
            SaveCurrentBuff();
        }


        if (GUILayout.Button(
            "放弃当前修改",
            GUILayout.Height(35)))
        {
            DiscardCurrentChanges();
        }


        if (isEditingExistingBuff)
        {
            if (GUILayout.Button(
                "删除Buff",
                GUILayout.Height(35)))
            {
                RemoveCurrentBuff();
            }
        }

        EditorGUILayout.EndHorizontal();


        if (isDirty)
        {
            EditorGUILayout.HelpBox(
                "当前Buff有未保存的修改。",
                MessageType.Warning
            );
        }
    }


    // =========================================================
    // 保存
    // =========================================================

    private void SaveCurrentBuff()
    {
        if (editingBuff == null)
            return;


        if (editingBuff.buffId <= 0)
        {
            EditorUtility.DisplayDialog(
                "保存失败",
                "Buff ID 必须大于0。",
                "确定"
            );

            return;
        }


        if (string.IsNullOrWhiteSpace(
            editingBuff.buffName))
        {
            EditorUtility.DisplayDialog(
                "保存失败",
                "Buff名字不能为空。",
                "确定"
            );

            return;
        }


        if (!isEditingExistingBuff)
        {
            // 新建
            if (BuffDataMgr.Instance().IsHasThisId(editingBuff.buffId))
            {
                EditorUtility.DisplayDialog(
                    "保存失败",
                    "Buff ID 已经存在。",
                    "确定"
                );

                return;
            }


            string result =
                BuffDataMgr.Instance().AddBuffInfo(
                    editingBuff.buffId,
                    editingBuff.buffName,
                    editingBuff.type,
                    editingBuff.effect,
                    editingBuff.iconResPath,
                    editingBuff.maxTier,
                    editingBuff.priority,
                    editingBuff.tagList,
                    editingBuff.isPermanent,
                    editingBuff.duration,
                    editingBuff.intervalTime,
                    editingBuff.buffAddUpdate,
                    editingBuff.buffRemoveUpdate
                );


            if (result != "添加成功")
            {
                EditorUtility.DisplayDialog(
                    "保存失败",
                    result,
                    "确定"
                );

                return;
            }


            BuffDataMgr.Instance().SetBuffChangeDic(
                editingBuff.buffId,
                editingBuff.buffChangeDic
            );


            RefreshBuffNames();

            selectedIndex =
                FindBuffIndex(
                    editingBuff.buffId
                );

            isEditingExistingBuff = true;

            isDirty = false;

            EditorUtility.DisplayDialog(
                "保存成功",
                "Buff创建成功。",
                "确定"
            );
        }
        else
        {
            // 修改
            string result =
                BuffDataMgr.Instance().ChangeBuffInfo(
                    editingBuff.buffId,
                    editingBuff.buffName,
                    editingBuff.type,
                    editingBuff.effect,
                    editingBuff.iconResPath,
                    editingBuff.maxTier,
                    editingBuff.priority,
                    editingBuff.tagList,
                    editingBuff.isPermanent,
                    editingBuff.duration,
                    editingBuff.intervalTime,
                    editingBuff.buffAddUpdate,
                    editingBuff.buffRemoveUpdate
                );


            if (result != "修改完毕")
            {
                EditorUtility.DisplayDialog(
                    "保存失败",
                    result,
                    "确定"
                );

                return;
            }


            BuffDataMgr.Instance().SetBuffChangeDic(
                editingBuff.buffId,
                editingBuff.buffChangeDic
            );


            RefreshBuffNames();

            isDirty = false;

            EditorUtility.DisplayDialog(
                "保存成功",
                "Buff修改成功。",
                "确定"
            );
        }
    }


    // =========================================================
    // 放弃修改
    // =========================================================

    private void DiscardCurrentChanges()
    {
        if (!isDirty)
            return;


        if (!isEditingExistingBuff)
        {
            // 新建Buff还没保存
            if (buffData.buffInfoList.Count > 0)
            {
                selectedIndex = 0;

                LoadBuffForEdit(
                    selectedIndex
                );
            }
            else
            {
                CreateNewBuff();
            }

            return;
        }


        // 重新从数据库Clone
        LoadBuffForEdit(
            selectedIndex
        );
    }


    // =========================================================
    // 切换前检查
    // =========================================================

    private bool CheckBeforeSwitch()
    {
        // 没有修改，直接允许切换
        if (!isDirty)
            return true;


        int result =
            EditorUtility.DisplayDialogComplex(
                "存在未保存的修改",
                "当前Buff有未保存的修改。",
                "保存",
                "取消",
                "不保存"
            );


        // =========================
        // 保存
        // =========================

        if (result == 0)
        {
            SaveCurrentBuff();

            // Save失败，不允许切换
            if (isDirty)
                return false;

            return true;
        }


        // =========================
        // 取消
        // =========================

        if (result == 1)
        {
            // 什么都不要做
            // 保持当前Buff继续编辑
            return false;
        }


        // =========================
        // 不保存
        // =========================

        if (result == 2)
        {
            if (isEditingExistingBuff)
            {
                // 重新从数据库读取
                LoadBuffForEdit(selectedIndex);
            }
            else
            {
                // 当前是一个还没有保存的新Buff
                editingBuff = null;
                isEditingExistingBuff = false;
                isDirty = false;
            }

            return true;
        }


        return false;
    }


    // =========================================================
    // 删除
    // =========================================================

    private void RemoveCurrentBuff()
    {
        if (!isEditingExistingBuff ||
            editingBuff == null)
        {
            return;
        }


        bool confirm =
            EditorUtility.DisplayDialog(
                "删除Buff",
                "确定要删除：\n\n" +
                editingBuff.buffName +
                "\n\nID：" +
                editingBuff.buffId,
                "删除",
                "取消"
            );


        if (!confirm)
            return;


        bool success =
            BuffDataMgr.Instance()
            .RemoveBuffInfo(
                editingBuff.buffId
            );


        if (!success)
        {
            EditorUtility.DisplayDialog(
                "删除失败",
                "没有找到这个Buff。",
                "确定"
            );

            return;
        }


        RefreshBuffNames();

        if (buffData.buffInfoList.Count > 0)
        {
            selectedIndex =
                Mathf.Clamp(
                    selectedIndex,
                    0,
                    buffData.buffInfoList.Count - 1
                );

            LoadBuffForEdit(
                selectedIndex
            );
        }
        else
        {
            CreateNewBuff();
        }


        isDirty = false;
    }


    // =========================================================
    // 工具
    // =========================================================

    private void RefreshBuffNames()
    {
        if (buffData == null)
        {
            buffNames =
                new string[0];

            return;
        }


        buffNames =
            new string[
                buffData.buffInfoList.Count
            ];


        for (int i = 0;
             i < buffNames.Length;
             i++)
        {
            buffNames[i] =
                buffData.buffInfoList[i].buffName;
        }
    }


    private int FindBuffIndex(int id)
    {
        for (int i = 0;
             i < buffData.buffInfoList.Count;
             i++)
        {
            if (buffData.buffInfoList[i].buffId == id)
                return i;
        }

        return -1;
    }


    private string GetStatDisplayName(
        string key)
    {
        if (characterStatsNameDic
            .ContainsKey(key))
        {
            return characterStatsNameDic[key];
        }

        return key;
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


    private void DrawFloatField(
        string label,
        ref float value)
    {
        float oldValue = value;

        value =
            EditorGUILayout.FloatField(
                label,
                value
            );

        if (!Mathf.Approximately(
            oldValue,
            value))
        {
            isDirty = true;
        }
    }


    // =========================================================
    // 属性列表
    // =========================================================

    private void AddCharacterStatsNameDic()
    {
        characterStatsNameDic.Clear();

        characterStatsNameDic.Add(
            "CurrentHp",
            "当前血量"
        );

        characterStatsNameDic.Add(
            "CurrentMaxHp",
            "最大血量"
        );

        characterStatsNameDic.Add(
            "CurrentAtk",
            "当前攻击力"
        );

        characterStatsNameDic.Add(
            "CurrentAtkSpeed",
            "当前攻击速度"
        );

        characterStatsNameDic.Add(
            "CurrentDef",
            "当前防御力"
        );

        characterStatsNameDic.Add(
            "CurrentAtkRadius",
            "当前攻击范围"
        );

        characterStatsNameDic.Add(
            "Money",
            "获得的金钱或是需要的金钱"
        );

        characterStatsNameDic.Add(
            "CurrentMoveSpeed",
            "当前移动速度"
        );

        characterStatsNameDic.Add(
            "DamageBoostReduction",
            "百分比增伤减伤"
        );

        characterStatsNameDic.Add(
            "isCanMove",
            "当前是否可以移动"
        );

        characterStatsNameDic.Add(
            "isCanAtk",
            "当前是否可以攻击"
        );


        characterStatsDisplayNames =
            new string[
                characterStatsNameDic.Count
            ];


        int index = 0;

        foreach (string value
            in characterStatsNameDic.Values)
        {
            characterStatsDisplayNames[index] =
                value;

            index++;
        }
    }
}