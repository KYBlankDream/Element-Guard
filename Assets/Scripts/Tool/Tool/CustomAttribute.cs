using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomAttribute
{
    
}

public class DisplayNameAttribute : Attribute
{
    public string DisplayName { get; }

    public DisplayNameAttribute(string displayName)
    {
        DisplayName = displayName;
    }
}

public class HideInEditorAttribute : Attribute
{
}

[AttributeUsage(AttributeTargets.All, Inherited = true, AllowMultiple = true)]
public class ShowIfTrueAttribute : Attribute
{
    public string TargetFieldName { get; private set; }

    public ShowIfTrueAttribute(string targetFieldName)
    {
        TargetFieldName = targetFieldName;
    }
}

public class ShowIfEnumValueAttribute : Attribute
{
    public string TargetEnumField { get; private set; }
    public object TargetEnumValue { get; private set; }
    public bool IsNot { get; private set; }  // 新增的标志位，用来控制反转逻辑

    public ShowIfEnumValueAttribute(string targetEnumField, object targetEnumValue, bool isNot = false)
    {
        TargetEnumField = targetEnumField;
        TargetEnumValue = targetEnumValue;
        IsNot = isNot;  // 如果 IsNot 为 true，则表示不等于时显示
    }
    public bool Matches(object currentEnumValue)
    {
        if (currentEnumValue == null || TargetEnumValue == null) return false;

        Type enumType = currentEnumValue.GetType();

        // **判断目标枚举是否带有 [Flags] 特性**
        bool isFlagsEnum = enumType.IsDefined(typeof(FlagsAttribute), false);

        bool isFieldVisible;
        if (isFlagsEnum)
        {
            // **`Flags` 枚举：用位运算判断是否包含**
            int currentValue = Convert.ToInt32(currentEnumValue);
            int targetValue = Convert.ToInt32(TargetEnumValue);
            isFieldVisible = (currentValue & targetValue) == targetValue;
        }
        else
        {
            // **普通 `Enum`：直接判断相等**
            isFieldVisible = currentEnumValue.Equals(TargetEnumValue);
        }

        return IsNot ? !isFieldVisible : isFieldVisible;
    }
}

public class EnumMultiSelectOrSingleSelectAttribute : Attribute
{
    public bool isMultiSelect { get;private set; }

    public EnumMultiSelectOrSingleSelectAttribute(bool isMultiSelect = false)
    {
        this.isMultiSelect = isMultiSelect;
    }
}



