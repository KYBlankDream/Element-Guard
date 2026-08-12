using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeAtkRadiusUpBuff : Buff
{
    public TimeAtkRadiusUpBuff(float id) : base(id)
    {
        percentAndValue = buffInfo.buffChangeDic["CurrentAtkRadius"];
    }

    public override void OnAdd()
    {
        base.OnAdd();
        create.ChangeAtkRadius(percentAndValue.value);
    }

    public override void OnRemove()
    {
        base.OnRemove();
        create.ChangeAtkRadius(-percentAndValue.value);
    }
}
