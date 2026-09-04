using Codice.Client.Commands;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Unity.VisualScripting.YamlDotNet.Core.Tokens;
using UnityEditor;
using UnityEngine;

public class SkillConfigEditor : EditorWindow
{
    private LvInfo lvInfo;
    private LvSkillInfo lvSkillInfo;

    private Vector2 scrollPosition;

    private bool isInitialized = false;

    /// <summary>
    /// 打开技能数值配置窗口
    /// </summary>
    public static void Open(LvInfo lvInfo, LvSkillInfo lvSkillInfo)
    {
        if (lvInfo == null)
        {
            Debug.LogError("SkillConfigEditor：LvInfo 不能为空！");
            return;
        }

        if (lvSkillInfo == null)
        {
            Debug.LogError("SkillConfigEditor：LvSkillInfo 不能为空！");
            return;
        }

        if (lvSkillInfo.skillInfo == null)
        {
            Debug.LogError("SkillConfigEditor：LvSkillInfo.skillInfo 不能为空！");
            return;
        }

        SkillConfigEditor window =
            GetWindow<SkillConfigEditor>("技能数值配置");

        window.lvInfo = lvInfo;
        window.lvSkillInfo = lvSkillInfo;

        window.isInitialized = false;

        window.Show();
    }

    private void OnEnable()
    {
        isInitialized = false;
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

        InitializeConfig();

        DrawHeader();

        EditorGUILayout.Space(10);

        scrollPosition = EditorGUILayout.BeginScrollView(
            scrollPosition
        );

        DrawBuffConfigs();

        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space(10);

        DrawBottomButtons();
    }

    /// <summary>
    /// 初始化当前等级的技能配置
    /// </summary>
    private void InitializeConfig()
    {
        if (isInitialized)
            return;

        isInitialized = true;

        SkillInfo skillInfo = lvSkillInfo.skillInfo;

        if (lvSkillInfo.buffConfigList == null)
        {
            lvSkillInfo.buffConfigList =
                new List<SkillBuffConfig>();
        }

        /*
         * SkillInfo：
         *     定义这个技能有哪些 Buff
         *
         * LvSkillInfo：
         *     保存当前等级这些 Buff 的具体数值
         *
         * 所以这里需要检查：
         * SkillInfo 中定义的 Buff 是否已经存在于当前 LvSkillInfo。
         */

        foreach (SkillBuffConfig templateBuff in lvSkillInfo.buffConfigList)
        {
            if (templateBuff == null)
                continue;

            SkillBuffConfig currentBuff =
                FindBuffConfig(templateBuff.buffId);

            if (currentBuff == null)
            {
                currentBuff =
                    CreateValueConfig(templateBuff);

                lvSkillInfo.buffConfigList.Add(
                    currentBuff
                );
            }
            else
            {
                /*
                 * SkillEditor 可能后来给这个 Buff
                 * 增加了新的 buffChangeDic 属性。
                 *
                 * 这里把缺少的 Key 补进当前等级配置。
                 *
                 * 但绝对不会覆盖当前等级已经填写好的数值。
                 */
                SyncBuffKeys(
                    templateBuff,
                    currentBuff
                );
            }
        }
    }

    /// <summary>
    /// 根据 Buff ID 查找当前等级的 Buff 配置
    /// </summary>
    private SkillBuffConfig FindBuffConfig(int buffId)
    {
        if (lvSkillInfo.buffConfigList == null)
            return null;

        for (int i = 0;
             i < lvSkillInfo.buffConfigList.Count;
             i++)
        {
            SkillBuffConfig config =
                lvSkillInfo.buffConfigList[i];

            if (config == null)
                continue;

            if (config.buffId == buffId)
                return config;
        }

        return null;
    }

    private BuffInfo FindBuff(int buffId)
    {
        return BuffDataMgr.Instance().GetBuffInfo(buffId);
    }

    /// <summary>
    /// 根据 SkillInfo 中的模板创建当前等级的配置
    ///
    /// 注意：
    /// 这里不会复制 value。
    /// 因为 value 属于当前等级的数据。
    /// </summary>
    private SkillBuffConfig CreateValueConfig(
        SkillBuffConfig template)
    {
        SkillBuffConfig result =
            new SkillBuffConfig();

        result.buffId = template.buffId;

        result.buffChangeDic =
            new Dictionary<string, PercentAndValue>();

        if (template.buffChangeDic == null)
            return result;

        foreach (var item in template.buffChangeDic)
        {
            PercentAndValue templateValue =
                item.Value;

            if (templateValue == null)
            {
                result.buffChangeDic[item.Key] =
                    new PercentAndValue();

                continue;
            }

            /*
             * value 设置成 0。
             *
             * isPercent 和 isMaxOrCurrent
             * 属于这个属性的配置方式，
             * 可以从 SkillInfo 模板继承。
             */
            result.buffChangeDic[item.Key] =
                new PercentAndValue(
                    0,
                    templateValue.isPercent,
                    templateValue.isMaxOrCurrent
                );
        }

        return result;
    }

    /// <summary>
    /// 同步 SkillInfo 模板中新增的属性
    /// </summary>
    private void SyncBuffKeys(
        SkillBuffConfig template,
        SkillBuffConfig current)
    {
        if (template.buffChangeDic == null)
            return;

        if (current.buffChangeDic == null)
        {
            current.buffChangeDic =
                new Dictionary<string, PercentAndValue>();
        }

        foreach (var item in template.buffChangeDic)
        {
            if (current.buffChangeDic.ContainsKey(item.Key))
                continue;

            PercentAndValue templateValue =
                item.Value;

            if (templateValue == null)
            {
                current.buffChangeDic[item.Key] =
                    new PercentAndValue();

                continue;
            }

            current.buffChangeDic[item.Key] =
                new PercentAndValue(
                    0,
                    templateValue.isPercent,
                    templateValue.isMaxOrCurrent
                );
        }
    }

    /// <summary>
    /// 顶部信息
    /// </summary>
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
    }

    /// <summary>
    /// 绘制所有 Buff
    /// </summary>
    private void DrawBuffConfigs()
    {
        SkillInfo skillInfo =
            lvSkillInfo.skillInfo;

        if (lvSkillInfo.buffConfigList == null ||
            lvSkillInfo.buffConfigList.Count == 0)
        {
            EditorGUILayout.HelpBox(
                "这个技能没有配置 Buff。\n" +
                "请先在技能编辑器中配置这个技能对应的 Buff。",
                MessageType.Info
            );

            return;
        }

        BuffInfo buffInfo = null;

        foreach (int buffId in skillInfo.buffIdList)
        {
            buffInfo = FindBuff(buffId);

            if (buffInfo == null)
                return;

            EditorGUILayout.LabelField(
                buffInfo.buffName,
                EditorStyles.boldLabel
            );

            DrawSingleBuff(buffInfo);
        }

        for (int i = 0;i < lvSkillInfo.buffConfigList.Count;i++)
        {
            SkillBuffConfig templateBuff = lvSkillInfo.buffConfigList[i];

            if (templateBuff == null)
                continue;

            SkillBuffConfig currentBuff =
                FindBuffConfig(templateBuff.buffId);

            if (currentBuff == null)
                continue;

            DrawSingleBuff(
                templateBuff,
                currentBuff
            );

            EditorGUILayout.Space(10);
        }

    }

    /// <summary>
    /// 绘制一个 Buff
    /// </summary>
    private void DrawSingleBuff(
        SkillBuffConfig templateBuff,
        SkillBuffConfig currentBuff)
    {
        EditorGUILayout.BeginVertical("box");

        EditorGUILayout.Space(5);



        if (templateBuff.buffChangeDic == null ||
            templateBuff.buffChangeDic.Count == 0)
        {
            EditorGUILayout.HelpBox(
                "这个 Buff 没有配置修改属性。",
                MessageType.Info
            );

            EditorGUILayout.EndVertical();
            return;
        }

        foreach (var item in templateBuff.buffChangeDic)
        {
            string key = item.Key;

            if (currentBuff.buffChangeDic == null)
            {
                currentBuff.buffChangeDic =
                    new Dictionary<string, PercentAndValue>();
            }

            if (!currentBuff.buffChangeDic.ContainsKey(key))
            {
                currentBuff.buffChangeDic[key] =
                    CreatePercentAndValue(item.Value);
            }

            PercentAndValue value =
                currentBuff.buffChangeDic[key];

            DrawPercentAndValue(
                key,
                value
            );
        }

        EditorGUILayout.EndVertical();
    }

    private void DrawSingleBuff(BuffInfo buffInfo)
    {


        buffInfo.maxTier = 
            EditorGUILayout.IntField(
            "最大层级",
            buffInfo.maxTier);

        buffInfo.duration =
            EditorGUILayout.FloatField(
            "持续时间",
            buffInfo.duration);

        buffInfo.intervalTime =
            EditorGUILayout.FloatField(
            "间隔时间",
            buffInfo.intervalTime);

        buffInfo.isPermanent =
            EditorGUILayout.Toggle(
                "是否永久",
                buffInfo.isPermanent);
    }

    /// <summary>
    /// 创建 PercentAndValue
    /// </summary>
    private PercentAndValue CreatePercentAndValue(
        PercentAndValue source)
    {
        if (source == null)
            return new PercentAndValue();

        return new PercentAndValue(
            0,
            source.isPercent,
            source.isMaxOrCurrent
        );
    }

    /// <summary>
    /// 绘制具体的数值
    /// </summary>
    private void DrawPercentAndValue(
        string key,
        PercentAndValue value)
    {
        if (value == null)
        {
            value = new PercentAndValue();
        }

        EditorGUILayout.BeginVertical("helpBox");

        EditorGUILayout.LabelField(
            key,
            EditorStyles.boldLabel
        );

        value.value =
            EditorGUILayout.FloatField(
                "数值",
                value.value
            );

        value.isPercent =
            EditorGUILayout.Toggle(
                "是否百分比",
                value.isPercent
            );

        value.isMaxOrCurrent =
            EditorGUILayout.Toggle(
                "使用最大值计算",
                value.isMaxOrCurrent
            );

        EditorGUILayout.EndVertical();
    }

    /// <summary>
    /// 底部按钮
    /// </summary>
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
    }

    /// <summary>
    /// 保存
    /// </summary>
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

        /*
         * 这里的数据实际上已经直接修改到了
         * LvSkillInfo。
         *
         * 所以这里主要负责：
         * 1. 标记数据发生变化
         * 2. 刷新编辑器
         *
         * 真正的 ItemInfo 保存仍然由 ItemListEditor
         * 的“保存当前数据”负责。
         */

        EditorUtility.SetDirty(
            Selection.activeObject
        );

        Repaint();

        Debug.Log(
            "技能数值配置保存成功：" +
            lvSkillInfo.skillInfo.skillName +
            " Lv" +
            lvInfo.lvId
        );
    }
}