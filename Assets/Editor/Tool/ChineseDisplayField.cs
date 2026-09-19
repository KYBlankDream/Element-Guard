using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Unity.Collections.LowLevel.Unsafe;
using UnityEditor;
using UnityEngine;

public class ChineseDisplayField : Single<ChineseDisplayField>
{
    public int lvIndex = 0;
    public int shootObjIndex = 0;

    public void DrawFields<T>(T info)
    {
        Type type = typeof(T);
        FieldInfo[] fields = type.GetFields(BindingFlags.Public | BindingFlags.Instance);

        // 存储所有与目标字段有关联的字段
        Dictionary<string, bool> showFields = new Dictionary<string, bool>();

        foreach (FieldInfo field in fields)
        {
            // 跳过标记为 HideInEditor 的字段
            if (field.GetCustomAttribute<HideInEditorAttribute>() != null)
            {
                continue;
            }

            // 获取字段的显示名称
            string displayName = field.Name; // 默认使用字段名称
            DisplayNameAttribute displayNameAttribute = field.GetCustomAttribute<DisplayNameAttribute>();
            if (displayNameAttribute != null)
            {
                displayName = displayNameAttribute.DisplayName; // 使用自定义的中文名称
            }


            // 检查字段是否带有 ShowIfTrueAttribute 属性
            ShowIfTrueAttribute showIfTrue = field.GetCustomAttribute<ShowIfTrueAttribute>();
            if (showIfTrue != null)
            {
                // 获取目标字段的值，判断是否需要显示
                FieldInfo targetField = type.GetField(showIfTrue.TargetFieldName);
                if (targetField != null && targetField.FieldType == typeof(bool))
                {
                    bool targetValue = (bool)targetField.GetValue(info);
                    showFields[field.Name] = targetValue;
                    if (!targetValue)  // 如果目标字段的值为false，则隐藏这个字段
                    {
                        continue;
                    }
                }
            }

            // 检查字段是否带有 ShowIfEnumValueAttribute 属性
            ShowIfEnumValueAttribute showIfEnumValue = field.GetCustomAttribute<ShowIfEnumValueAttribute>();
            if (showIfEnumValue != null)
            {
                // 获取目标枚举字段的值
                FieldInfo enumField = type.GetField(showIfEnumValue.TargetEnumField);
                if (enumField != null && enumField.FieldType.IsEnum)
                {
                    object enumValue = enumField.GetValue(info);

                    
                    // 如果不满足条件，则跳过该字段
                    if (!showIfEnumValue.Matches(enumValue))
                    {
                        continue;
                    }
                }
            }

            // 绘制字段的输入控件
            object value = field.GetValue(info);
            if (field.FieldType == typeof(string))
            {
                string newValue = EditorGUILayout.TextField(displayName, (string)value);
                field.SetValue(info, newValue);
            }
            else if (field.FieldType == typeof(float))
            {
                float currentValue = (float)value;
                float newValue;
                RangeAttribute range = field.GetCustomAttribute<RangeAttribute>();
                if (range != null)
                {
                    // 使用 Slider 并限制范围
                    newValue = EditorGUILayout.Slider(displayName, currentValue, range.min, range.max);
                    field.SetValue(info, newValue);
                }
                else
                {
                    newValue = EditorGUILayout.FloatField(displayName, currentValue);
                    field.SetValue(info, newValue);
                }
                field.SetValue(info, newValue);
            }
            else if (field.FieldType == typeof(int))
            {
                int newValue = EditorGUILayout.IntField(displayName, (int)value);
                field.SetValue(info, newValue);
            }
            else if(field.FieldType == typeof(bool))
            {
                bool newValue = EditorGUILayout.Toggle(displayName, (bool)value);
                field.SetValue(info, newValue);
            }
            else if (field.FieldType.IsArray) // 处理数组类型
            {
                Array array = field.GetValue(info) as Array;
                Type elementType = field.FieldType.GetElementType();

                if (array == null)
                {
                    array = Array.CreateInstance(elementType, 0);
                }

                int arraySize = array.Length;
                arraySize = EditorGUILayout.IntField(displayName + " 数组大小", arraySize);

                // 重新创建数组
                if (arraySize != array.Length)
                {
                    Array newArray = Array.CreateInstance(elementType, arraySize);
                    for (int i = 0; i < Mathf.Min(arraySize, array.Length); i++)
                    {
                        newArray.SetValue(array.GetValue(i), i);
                    }
                    array = newArray;
                    field.SetValue(info, array);
                }

                // 遍历数组并绘制
                for (int i = 0; i < array.Length; i++)
                {
                    EditorGUILayout.LabelField($"元素 {i}");

                    object elementValue = array.GetValue(i);
                    object newElementValue = elementValue;

                    // 递归处理复杂类型
                    if (elementType.IsClass && elementType != typeof(string))
                    {
                        DrawFields(elementValue);
                    }
                    else if (elementType == typeof(int))
                    {
                        newElementValue = EditorGUILayout.IntField($"[{i}]", (int)elementValue);
                    }
                    else if (elementType == typeof(float))
                    {
                        newElementValue = EditorGUILayout.FloatField($"[{i}]", (float)elementValue);
                    }
                    else if (elementType == typeof(bool))
                    {
                        newElementValue = EditorGUILayout.Toggle($"[{i}]", (bool)elementValue);
                    }
                    else if (elementType == typeof(string))
                    {
                        newElementValue = EditorGUILayout.TextField($"[{i}]", (string)elementValue);
                    }
                    else if (elementType.IsEnum)
                    {
                        newElementValue = EditorGUILayout.EnumPopup($"[{i}]", (Enum)elementValue);
                    }

                    array.SetValue(newElementValue, i);
                }

                // 更新字段值
                field.SetValue(info, array);
            }

            else if (field.FieldType.IsEnum)
            {
                EnumMultiSelectOrSingleSelectAttribute ms = field.GetCustomAttribute<EnumMultiSelectOrSingleSelectAttribute>();
                bool isMultiSelect = false;
                if (ms != null)
                    isMultiSelect = ms.isMultiSelect;
                object newValue = DrawEnumWithCustomNames(displayName, field.FieldType,isMultiSelect, value);
                field.SetValue(info, newValue);
            }
            else if (field.FieldType == typeof(List<LvInfo>))
            {
                List<LvInfo> lvList = value as List<LvInfo>;

                if (lvList == null || lvList.Count == 0)
                {
                    EditorGUILayout.HelpBox("没有可用的等级数据。", MessageType.Warning);
                    return;
                }


                string[] names = new string[lvList.Count];
                for (int i = 0; i < names.Length; i++)
                {
                    names[i] = lvList[i].lvId.ToString();
                }

                // 确保 `lvIndex` 不越界
                lvIndex = Mathf.Clamp(lvIndex, 0, lvList.Count - 1);

                lvIndex = EditorGUILayout.Popup("查看哪个等级", lvIndex, names);

                DrawFields(lvList[lvIndex]);
            }
            else if( field.FieldType == typeof(ShootObjInfo))
            {
                ShootObjInfo v = value as ShootObjInfo;
                if(v != null)
                    shootObjIndex = DataMgr.Instance().GetIndexByName(v.resName);

                // [v4修改] 防止子弹数据为空，或者当前索引已经超出范围时访问 names[shootObjIndex] 导致 IndexOutOfRangeException。
                string[] names = DataMgr.Instance().GetAllShootObjName();

                if (names == null || names.Length == 0)
                {
                    EditorGUILayout.HelpBox("当前没有可用的子弹数据，请先配置子弹数据。", MessageType.Warning);
                    continue;
                }

                // [v4修改] GetIndexByName 找不到时可能返回 -1，这里统一限制在合法范围。
                shootObjIndex = Mathf.Clamp(shootObjIndex, 0, names.Length - 1);
                shootObjIndex = EditorGUILayout.Popup("哪个子弹", shootObjIndex, names);
                shootObjIndex = Mathf.Clamp(shootObjIndex, 0, names.Length - 1);

                ShootObjInfo newvalue = DataMgr.Instance().GetShootObjInfo(names[shootObjIndex]);
                field.SetValue(info, newvalue);

            }
            else if (field.FieldType.IsClass)  // 如果字段是一个类类型（例如 ShootObjInfo）
            {
                // 递归调用，以绘制这个类中的字段
                DrawFields(value);
            }
        }
    }

    /// <summary>
    /// 绘制带有自定义显示名称的枚举值
    /// </summary>
    private object DrawEnumWithCustomNames(string label, Type enumType,bool isMultiSelect, object enumValue)
    {
        // 强制检查是否是 Flags 枚举
        if (enumType.GetCustomAttribute<FlagsAttribute>() != null)
        {
            isMultiSelect = true; // 如果有 Flags 标记，必须作为多选处理
        }

        // 获取所有枚举值
        Array enumValues = Enum.GetValues(enumType);

        // 获取自定义显示名称数组
        string[] displayNames = enumValues.Cast<object>().Select(value =>
        {
            FieldInfo fieldInfo = enumType.GetField(value.ToString());
            DisplayNameAttribute attribute = fieldInfo?.GetCustomAttribute<DisplayNameAttribute>();
            return attribute?.DisplayName ?? value.ToString();
        }).ToArray();



        if (isMultiSelect)
        {
            // 获取当前选中的枚举值的位标志
            int enumValueIndex = (int)Enum.ToObject(enumType, enumValue);

            // 使用 MaskField 来处理多选
            int newEnumValueIndex = EditorGUILayout.MaskField(label, enumValueIndex, displayNames);

            // 将选择的位标志转换回枚举值
            enumValue = Enum.ToObject(enumType, newEnumValueIndex);
        }
        else
        {
            // 当前选中的索引
            int selectedIndex = Array.IndexOf(enumValues, enumValue);

            // 显示下拉框并返回新的值
            int newSelectedIndex = EditorGUILayout.Popup(label, selectedIndex, displayNames);
            enumValue = enumValues.GetValue(newSelectedIndex);
        }

        return enumValue;
    }
}
