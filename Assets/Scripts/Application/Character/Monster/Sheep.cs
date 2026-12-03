using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sheep : Monster
{
    protected bool isReleasedSkill;//是否释放过技能
    public override void ChangeHp(float hp, bool isPercentOrValue, bool isMaxOrCurrent, bool isTriggerAnimation, bool isHasSound = true, float defPenetration = 0, float shieldExtraDamage = 0)
    {
        base.ChangeHp(hp, isPercentOrValue, isMaxOrCurrent, isTriggerAnimation, isHasSound, defPenetration, shieldExtraDamage);

        if( this.CurrentHp <= this.MaxHp * 0.5f && !isReleasedSkill)
        {
            Skill();
        }
    }

    public void Skill()
    {
        animator.SetTrigger("Summon");
        isReleasedSkill = true;
    }

    public void Summon()
    {
        //召唤
        string resPath = Consts.Res_Monster + "小羊";

        SpawnMgr.Instance().SpawnMonster(entrance, this.newCellList, resPath, (obj) =>
        {
            if (!this.gameObject.activeSelf)
            {
                PoolMgr.Instance().OnDisable(obj);
                return;
            }
            SmallSheep smallSheep = obj.GetComponent<SmallSheep>();

            smallSheep.InitInfo(cellPos);
        });
    }

    public override void OnDisable()
    {
        base.OnDisable();
        isReleasedSkill = false;
    }
}
