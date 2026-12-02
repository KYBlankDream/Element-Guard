using UnityEngine;

/// <summary>
/// 限时破甲 Buff，重复命中只刷新 Buff，不会重复扣除护甲。
/// </summary>
public class BreakDefBuff : Buff
{
    private float appliedDefReduction;
    private bool isApplied;

    public BreakDefBuff(float id) : base(id)
    {
        if (buffInfo.buffChangeDic != null &&
            buffInfo.buffChangeDic.TryGetValue("CurrentDef", out PercentAndValue defValue))
        {
            percentAndValue = defValue;
        }
        else
        {
            percentAndValue = new PercentAndValue();
            Debug.LogWarning("破甲 Buff 缺少 CurrentDef 配置，Buff ID：" + id);
        }
    }

    public void SetPercentAndValue(float value, bool isPercent, bool isMaxOrCurrent)
    {
        if (percentAndValue == null)
            percentAndValue = new PercentAndValue();

        percentAndValue.value = value;
        percentAndValue.isPercent = isPercent;
        percentAndValue.isMaxOrCurrent = isMaxOrCurrent;
    }

    public override void OnAdd()
    {
        if (isApplied || target == null || percentAndValue == null)
            return;

        float reduction = Mathf.Abs(percentAndValue.value);
        if (percentAndValue.isPercent)
        {
            float referenceDef = percentAndValue.isMaxOrCurrent
                ? target.MaxDef
                : target.CurrentDef;
            reduction *= referenceDef;
        }

        appliedDefReduction = Mathf.Min(reduction, target.CurrentDef);
        target.ChangeDef(-appliedDefReduction, false, false);
        isApplied = true;
    }

    public override void OnRemove()
    {
        if (!isApplied || target == null)
            return;

        target.ChangeDef(appliedDefReduction, false, false);
        appliedDefReduction = 0;
        isApplied = false;
    }
}