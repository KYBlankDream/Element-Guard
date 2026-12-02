using UnityEngine;

/// <summary>
/// 燃烧效果：按配置间隔对目标造成生命值伤害。
/// </summary>
public class BurnBuff : Buff
{
    public float targetDamage;
    private bool addedFireElement;

    public BurnBuff(float id) : base(id)
    {
        if (buffInfo.buffChangeDic != null &&
            buffInfo.buffChangeDic.TryGetValue("CurrentHp", out PercentAndValue hpValue))
        {
            percentAndValue = hpValue;
        }
        else
        {
            percentAndValue = new PercentAndValue();
            Debug.LogWarning("燃烧 Buff 缺少 CurrentHp 配置，当前伤害为 0。Buff ID：" + id);
        }
    }

    public void SetHpValue(float value, bool isPercent, bool isMaxOrCurrent)
    {
        if (percentAndValue == null)
            percentAndValue = new PercentAndValue();

        percentAndValue.value = value;
        percentAndValue.isPercent = isPercent;
        percentAndValue.isMaxOrCurrent = isMaxOrCurrent;
    }

    public override void OnAdd()
    {
        if (target == null || target.IsHasElement(E_ElementStats.火))
            return;

        addedFireElement = true;
        target.AddElement(E_ElementStats.火);
        PoolMgr.Instance().OnEnter(Consts.Res_Effect_Burn, effectObj =>
        {
            if (effectObj == null || target == null)
                return;

            this.effectObj = effectObj;
            effectObj.transform.SetParent(target.transform, false);
            ParticleSystem particle = effectObj.GetComponent<ParticleSystem>();
            if (particle != null)
            {
                m = particle.main;
                m.loop = true;
            }
        });
    }

    public override void OnRemove()
    {
        if (effectObj != null)
        {
            ParticleSystem particle = effectObj.GetComponent<ParticleSystem>();
            if (particle != null)
            {
                ParticleSystem.MainModule main = particle.main;
                main.loop = false;
            }
            PoolMgr.Instance().OnDisable(effectObj);
            effectObj = null;
        }

        if (addedFireElement && target != null)
        {
            target.RemoveElement(E_ElementStats.火);
            addedFireElement = false;
        }
    }

    public override void OnUpdate()
    {
        if (target == null || percentAndValue == null)
            return;

        targetDamage = target.MaxHp * percentAndValue.value;
        target.ChangeHp(
            -percentAndValue.value,
            percentAndValue.isPercent,
            percentAndValue.isMaxOrCurrent,
            false
        );
    }
}