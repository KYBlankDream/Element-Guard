using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class SkillConfigEditor : EditorWindow
{
    private LvInfo lvInfo;
    private LvSkillInfo lvSkillInfo;

    private Vector2 scrollPosition;
    private bool isDirty;

    public static void Open(
        LvInfo lvInfo,
        LvSkillInfo lvSkillInfo)
    {
        if (lvInfo == null)
        {
            Debug.LogError(
                "SkillConfigEditor：LvInfo 不能为空！"
            );
            return;
        }

        if (lvSkillInfo == null)
        {
            Debug.LogError(
                "SkillConfigEditor：LvSkillInfo 不能为空！"
            );
            return;
        }

        if (lvSkillInfo.skillInfo == null)
        {
            Debug.LogError(
                "SkillConfigEditor：LvSkillInfo.skillInfo 不能为空！"
            );
            return;
        }

        SkillConfigEditor window =
            GetWindow<SkillConfigEditor>("技能数值配置");

        window.lvInfo = lvInfo;
        window.lvSkillInfo = lvSkillInfo;
        window.isDirty = false;
        window.scrollPosition = Vector2.zero;

        window.Show();
    }

    private void OnGUI()
    {
        if (lvInfo == null ||
            lvSkillInfo == null ||
            lvSkillInfo.skillInfo == null)
        {
            EditorGUILayout.HelpBox(
                "当前没有有效的技能配置数据。",
                MessageType.Warning
            );

            return;
        }

        // 每次打开窗口以及技能定义发生变化时，
        // 确保当前等级的配置和 SkillInfo.buffIdList 一致。
        lvSkillInfo.SyncBuffConfigsFromSkill();

        DrawHeader();

        EditorGUILayout.Space(10);

        scrollPosition =
            EditorGUILayout.BeginScrollView(
                scrollPosition
            );

        DrawSkillValues();

        DrawBuffConfigs();

        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space(10);

        DrawBottomButtons();
    }

    private void DrawHeader()
    {
        SkillInfo skillInfo =
            lvSkillInfo.skillInfo;

        EditorGUILayout.LabelField(
            "技能数值配置",
            EditorStyles.boldLabel
        );

        EditorGUILayout.Space(5);

        EditorGUILayout.BeginVertical("box");

        EditorGUILayout.LabelField(
            "技能",
            skillInfo.skillName
        );

        EditorGUILayout.LabelField(
            "技能ID",
            skillInfo.id.ToString()
        );

        EditorGUILayout.LabelField(
            "等级",
            lvInfo.lvId.ToString()
        );

        EditorGUILayout.EndVertical();

        EditorGUILayout.HelpBox(
            "这里配置的是当前等级自己的 Buff 数值。\n" +
            "修改不会改变 BuffEditor 中的全局 Buff 数值。",
            MessageType.Info
        );
    }

    private void DrawSkillValues()
    {
        SkillInfo skillInfo = lvSkillInfo.skillInfo;
        if (skillInfo == null)
            return;

        EditorGUILayout.LabelField("技能参数", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical("box");

        bool usesBuffValue =
            skillInfo.runtimeSkillClassNameList != null &&
            (skillInfo.runtimeSkillClassNameList.Contains("MoveSpeedDownSkill") ||
             skillInfo.runtimeSkillClassNameList.Contains("BreakDefSkill"));

        if (usesBuffValue)
        {
            EditorGUILayout.HelpBox(
                "减速或破甲比例在下方对应 Buff 属性中按等级配置。",
                MessageType.Info
            );
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(8);
            return;
        }

        bool isFlameCritical =
            skillInfo.runtimeSkillClassNameList != null &&
            skillInfo.runtimeSkillClassNameList.Contains("FlameCriticalSkill");

        if (skillInfo.valueList == null || skillInfo.valueList.Length == 0)
            skillInfo.valueList = new float[1];

        if (isFlameCritical)
        {
            float oldMultiplier = skillInfo.valueList[0];
            float defaultMultiplier = oldMultiplier > 0 ? oldMultiplier : 3f;
            float newMultiplier = EditorGUILayout.FloatField(
                "攻击伤害倍率",
                defaultMultiplier
            );

            if (!Mathf.Approximately(oldMultiplier, newMultiplier))
            {
                skillInfo.valueList[0] = newMultiplier;
                isDirty = true;
            }

            EditorGUILayout.HelpBox(
                "填写总伤害倍率。3表示本次攻击总伤害为攻击力的3倍。",
                MessageType.Info
            );
        }
        else
        {
            for (int i = 0; i < skillInfo.valueList.Length; i++)
            {
                float oldValue = skillInfo.valueList[i];
                float newValue = EditorGUILayout.FloatField(
                    "技能参数 " + (i + 1),
                    oldValue
                );

                if (!Mathf.Approximately(oldValue, newValue))
                {
                    skillInfo.valueList[i] = newValue;
                    isDirty = true;
                }
            }
        }

        EditorGUILayout.EndVertical();
        EditorGUILayout.Space(8);
    }
    private void DrawBuffConfigs()
    {
        if (lvSkillInfo.buffConfigList == null ||
            lvSkillInfo.buffConfigList.Count == 0)
        {
            EditorGUILayout.HelpBox(
                "这个技能没有配置 Buff。\n" +
                "请先在技能编辑器中为这个技能选择 Buff。",
                MessageType.Info
            );

            return;
        }

        for (int i = 0;
             i < lvSkillInfo.buffConfigList.Count;
             i++)
        {
            SkillBuffConfig config =
                lvSkillInfo.buffConfigList[i];

            if (config == null)
                continue;

            BuffInfo buffInfo =
                BuffDataMgr.Instance().GetBuffInfo(
                    config.buffId
                );

            EditorGUILayout.BeginVertical("box");

            if (buffInfo == null)
            {
                EditorGUILayout.HelpBox(
                    "找不到 Buff ID：" +
                    config.buffId +
                    "。请检查技能中的 Buff 配置。",
                    MessageType.Warning
                );

                EditorGUILayout.EndVertical();
                EditorGUILayout.Space(10);
                continue;
            }

            EditorGUILayout.LabelField(
                buffInfo.buffName +
                "  (ID: " +
                buffInfo.buffId +
                ")",
                EditorStyles.boldLabel
            );

            int oldMaxTier = config.maxTier;
            config.maxTier = EditorGUILayout.IntField(
                "最大层级",
                config.maxTier
            );
            if (oldMaxTier != config.maxTier)
                isDirty = true;

            bool oldPermanent = config.isPermanent;
            config.isPermanent = EditorGUILayout.Toggle(
                "是否永久",
                config.isPermanent
            );
            if (oldPermanent != config.isPermanent)
                isDirty = true;

            float oldDuration = config.duration;
            config.duration = EditorGUILayout.FloatField(
                "持续时间",
                config.duration
            );
            if (!Mathf.Approximately(oldDuration, config.duration))
                isDirty = true;

            float oldInterval = config.intervalTime;
            config.intervalTime = EditorGUILayout.FloatField(
                "间隔时间",
                config.intervalTime
            );
            if (!Mathf.Approximately(oldInterval, config.intervalTime))
                isDirty = true;

            SyncConfigKeys(
                buffInfo,
                config
            );

            DrawSingleBuff(
                buffInfo,
                config
            );

            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(10);
        }
    }

    /// <summary>
    /// 将 BuffEditor 定义的属性 Key 同步到当前等级配置。
    /// 只补新增 Key，不覆盖当前等级已经填写的数值。
    /// </summary>
    private void SyncConfigKeys(
        BuffInfo buffInfo,
        SkillBuffConfig config)
    {
        if (config.buffChangeDic == null)
        {
            config.buffChangeDic =
                new Dictionary<string, PercentAndValue>();

            isDirty = true;
        }

        if (buffInfo.buffChangeDic == null)
            return;

        foreach (var item in buffInfo.buffChangeDic)
        {
            if (config.buffChangeDic.ContainsKey(item.Key))
                continue;

            PercentAndValue template =
                item.Value;

            config.buffChangeDic[item.Key] =
                template == null
                    ? new PercentAndValue()
                    : new PercentAndValue(
                        0,
                        template.isPercent,
                        template.isMaxOrCurrent
                    );

            isDirty = true;
        }
    }

    private void DrawSingleBuff(
        BuffInfo buffInfo,
        SkillBuffConfig config)
    {
        if (buffInfo.buffChangeDic == null ||
            buffInfo.buffChangeDic.Count == 0)
        {
            EditorGUILayout.HelpBox(
                "这个 Buff 没有配置修改属性。",
                MessageType.Info
            );

            return;
        }

        List<string> removeKeys =
            new List<string>();

        foreach (var item in buffInfo.buffChangeDic)
        {
            string key = item.Key;

            if (!config.buffChangeDic.ContainsKey(key))
            {
                PercentAndValue template =
                    item.Value;

                config.buffChangeDic[key] =
                    template == null
                        ? new PercentAndValue()
                        : new PercentAndValue(
                            0,
                            template.isPercent,
                            template.isMaxOrCurrent
                        );

                isDirty = true;
            }

            PercentAndValue value =
                config.buffChangeDic[key];

            if (value == null)
            {
                value = new PercentAndValue();
                config.buffChangeDic[key] = value;
                isDirty = true;
            }

            EditorGUILayout.BeginVertical("helpBox");

            EditorGUILayout.LabelField(
                GetStatDisplayName(key),
                EditorStyles.boldLabel
            );

            float oldValue = value.value;

            value.value =
                EditorGUILayout.FloatField(
                    "数值",
                    value.value
                );

            if (!Mathf.Approximately(
                    oldValue,
                    value.value))
            {
                isDirty = true;
            }

            bool oldPercent =
                value.isPercent;

            value.isPercent =
                EditorGUILayout.Toggle(
                    "是否百分比",
                    value.isPercent
                );

            if (oldPercent != value.isPercent)
                isDirty = true;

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

            EditorGUILayout.EndVertical();
        }

        // BuffEditor 删除属性后，
        // 当前等级也同步删除已经不存在的 Key。
        foreach (var item in config.buffChangeDic)
        {
            if (!buffInfo.buffChangeDic.ContainsKey(item.Key))
                removeKeys.Add(item.Key);
        }

        for (int i = 0; i < removeKeys.Count; i++)
        {
            config.buffChangeDic.Remove(
                removeKeys[i]
            );

            isDirty = true;
        }
    }

    private string GetStatDisplayName(string key)
    {
        switch (key)
        {
            case "CurrentHp":
                return "当前血量";

            case "CurrentMaxHp":
                return "最大血量";

            case "CurrentAtk":
                return "当前攻击力";

            case "CurrentAtkSpeed":
                return "当前攻击速度";

            case "CurrentDef":
                return "当前防御力";

            case "CurrentAtkRadius":
                return "当前攻击范围";

            case "Money":
                return "获得的金钱或是需要的金钱";

            case "CurrentMoveSpeed":
                return "当前移动速度";

            case "DamageBoostReduction":
                return "百分比增伤减伤";

            case "isCanMove":
                return "当前是否可以移动";

            case "isCanAtk":
                return "当前是否可以攻击";

            default:
                return key;
        }
    }

    private void DrawBottomButtons()
    {
        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button(
            "保存",
            GUILayout.Height(30)))
        {
            Save();
        }

        if (GUILayout.Button(
            "关闭",
            GUILayout.Height(30)))
        {
            Close();
        }

        EditorGUILayout.EndHorizontal();

        if (isDirty)
        {
            EditorGUILayout.HelpBox(
                "当前等级的技能数值有未保存修改。",
                MessageType.Warning
            );
        }
    }

    private void Save()
    {
        if (lvInfo == null ||
            lvSkillInfo == null ||
            lvSkillInfo.skillInfo == null)
        {
            Debug.LogError(
                "SkillConfigEditor：保存失败，数据无效。"
            );

            return;
        }

        lvSkillInfo.SyncBuffConfigsFromSkill();

        List<ItemInfo> itemInfoList =
            DataMgr.Instance().GetAllItemInfo();

        ItemInfo owner =
            FindOwnerItem(
                itemInfoList,
                lvInfo
            );

        if (owner == null)
        {
            EditorUtility.DisplayDialog(
                "保存失败",
                "找不到当前等级所属的道具。\n" +
                "请从道具编辑器中打开技能数值配置。",
                "确定"
            );

            return;
        }

        owner.SaveLvInfoList(
            owner.lvInfoList
        );

        DataMgr.Instance().SaveItemData(
            itemInfoList
        );

        isDirty = false;

        EditorUtility.DisplayDialog(
            "保存成功",
            "已保存：" +
            owner.itemName +
            " / Lv" +
            lvInfo.lvId +
            " / " +
            lvSkillInfo.skillInfo.skillName,
            "确定"
        );
    }

    private ItemInfo FindOwnerItem(
        List<ItemInfo> itemInfoList,
        LvInfo targetLvInfo)
    {
        if (itemInfoList == null)
            return null;

        for (int i = 0;
             i < itemInfoList.Count;
             i++)
        {
            ItemInfo item =
                itemInfoList[i];

            if (item == null)
                continue;

            if (item.lvInfoList != null)
            {
                for (int j = 0;
                     j < item.lvInfoList.Count;
                     j++)
                {
                    if (ReferenceEquals(
                        item.lvInfoList[j],
                        targetLvInfo))
                    {
                        return item;
                    }
                }
            }

            if (item.elementInfoList != null)
            {
                for (int j = 0;
                     j < item.elementInfoList.Count;
                     j++)
                {
                    ElementInfo elementInfo = item.elementInfoList[j];

                    if (elementInfo == null ||
                        elementInfo.lvInfoList == null)
                        continue;

                    for (int k = 0;
                         k < elementInfo.lvInfoList.Count;
                         k++)
                    {
                        if (ReferenceEquals(
                            elementInfo.lvInfoList[k],
                            targetLvInfo))
                        {
                            return item;
                        }
                    }
                }
            }
        }

        return null;
    }
}
