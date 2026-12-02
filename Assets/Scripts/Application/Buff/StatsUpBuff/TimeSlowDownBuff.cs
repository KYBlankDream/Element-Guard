using UnityEngine;

/// <summary>
/// 限时减速 Buff，移除时恢复本次实际降低的移动速度。
/// </summary>
public class TimeSlowDownBuff : Buff
{
    private float appliedSpeedReduction;
    private bool isApplied;

    public TimeSlowDownBuff(int id) : base(id)
    {
        if (buffInfo.buffChangeDic != null &&
            buffInfo.buffChangeDic.TryGetValue("CurrentMoveSpeed", out PercentAndValue speedValue))
        {
            percentAndValue = speedValue;
        }
        else
        {
            percentAndValue = new PercentAndValue();
            Debug.LogWarning("减速 Buff 缺少 CurrentMoveSpeed 配置，Buff ID：" + id);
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

        if (percentAndValue.isPercent)
        {
            float ratio = Mathf.Clamp01(percentAndValue.value);
            float referenceSpeed = target.CurrentMoveSpeed;

            appliedSpeedReduction = referenceSpeed * ratio;
            target.ChangeMoveSpeed(ratio, true, percentAndValue.isMaxOrCurrent);
        }
        else
        {
            appliedSpeedReduction = Mathf.Abs(percentAndValue.value);
            target.ChangeMoveSpeed(-appliedSpeedReduction, false, false);
        }

        isApplied = true;
    }

    public override void OnRemove()
    {
        if (!isApplied || target == null)
            return;

        target.ChangeMoveSpeed(appliedSpeedReduction, false, false);
        appliedSpeedReduction = 0;
        isApplied = false;
    }
}