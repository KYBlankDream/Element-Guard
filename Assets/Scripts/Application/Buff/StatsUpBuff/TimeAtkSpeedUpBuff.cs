using UnityEngine;

public class TimeAtkSpeedUpBuff : Buff
{
    public int pier;
    public float addValue;

    public TimeAtkSpeedUpBuff(float id) : base(id)
    {
        percentAndValue = buffInfo.buffChangeDic["CurrentAtkSpeed"];
    }

    public void SetPercentAndValue(float value, bool isPercent, bool isMaxOrCurrent)
    {
        percentAndValue.value = value;
        percentAndValue.isPercent = isPercent;
        percentAndValue.isMaxOrCurrent = isMaxOrCurrent;
    }

    public override void OnUpdate()
    {
        if (create == null || pier >= buffInfo.maxTier)
            return;

        float add = create.ChangeAtkSpeed(
            percentAndValue.value,
            percentAndValue.isPercent,
            percentAndValue.isMaxOrCurrent
        );
        addValue += add;
        pier++;
    }

    public override void OnRemove()
    {
        if (create != null && addValue != 0)
            create.ChangeAtkSpeed(-addValue, false, false);

        pier = 0;
        addValue = 0;
    }

    public void RestoreTier(int oldTier)
    {
        if (create == null)
            return;

        int restoreTier = Mathf.Clamp(oldTier, 0, buffInfo.maxTier);

        if (addValue != 0)
            create.ChangeAtkSpeed(-addValue, false, false);

        addValue = 0;
        pier = 0;
        currentTime = buffInfo.duration;
        currentIntervalTime = buffInfo.intervalTime;

        for (int i = 0; i < restoreTier; i++)
        {
            float add = create.ChangeAtkSpeed(
                percentAndValue.value,
                percentAndValue.isPercent,
                percentAndValue.isMaxOrCurrent
            );
            addValue += add;
            pier++;
        }
    }

}
