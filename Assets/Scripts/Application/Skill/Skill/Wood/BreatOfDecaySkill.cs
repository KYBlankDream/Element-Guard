using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 腐化之息,被缠绕的敌人死亡后，会留下持续Num秒的毒雾，每秒对周围敌人造成20点伤害。
/// </summary>
public class BreatOfDecaySkill : SkillBase
{
    public BreatOfDecaySkill(SkillInfo skillInfo) : base(skillInfo)
    {
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        //foreach (var item in targetList)
        //{
        //    BuffHandler buffHandler = item.GetComponent<BuffHandler>();
        //    //如果有缠绕Buff,并且死亡了
        //    if (buffHandler.IsHasSomeBuff(skillInfo.buffIdList) && item.CurrentHp <=0)
        //    {
        //        //那么就在怪物位置释放毒雾
        //        PoolMgr.Instance().OnEnter(Consts.Res_Skill + "毒雾", (o) =>
        //        {
        //            PoisonFog pf = o.GetComponent<PoisonFog>();
        //            if(pf == null)
        //                pf = o.AddComponent<PoisonFog>();

        //            pf.InitInfo(item.transform.position, skillInfo.radius, skillInfo.damageIntervalTime, skillInfo.duration, skillInfo.valueList[0]);
        //        });
        //    }
        //}
    }

    protected override void SkillContent()
    {
        throw new System.NotImplementedException();
    }
}
