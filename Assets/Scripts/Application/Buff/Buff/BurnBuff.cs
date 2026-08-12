using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 燃烧Buff
/// </summary>
public class BurnBuff : Buff
{
    public float targetDamage;
    public BurnBuff(float id) : base(id)
    {
        percentAndValue = buffInfo.buffChangeDic["CurrentHp"];
    }

    public void SetHpValue(float value,bool isPercent,bool isMaxOrCurrent)
    {
        percentAndValue.value = value;
        percentAndValue.isPercent = isPercent;
        percentAndValue.isMaxOrCurrent = isMaxOrCurrent;
    }

    public override void OnAdd()
    {
        if (!target.IsHasElement(E_ElementStats.火))
        {
            //触发特效在目标身上
            PoolMgr.Instance().OnEnter(Consts.Res_Effect_Burn, (effectObj) =>
            {
                this.effectObj = effectObj;

                m = effectObj.GetComponent<ParticleSystem>().main;
                if (effectObj != null)
                {
                    effectObj.transform.SetParent(target.transform, false);
                    m.loop = true;
                }
            });
            //给目标添加标签
            target.AddElement(E_ElementStats.火);
        }

    }

    public override void OnRemove()
    {
        if (effectObj != null)
            m.loop = false;

        if (effectObj!= null)
        {
            //移除特效
            PoolMgr.Instance().OnDisable(effectObj);
        }
        //移除标签
        target.RemoveElement(E_ElementStats.火);
    }

    public override void OnUpdate()
    {
        targetDamage = target.MaxHp * percentAndValue.value;
        target.ChangeHp( -percentAndValue.value, percentAndValue.isPercent, percentAndValue.isMaxOrCurrent, false);
    }

}
