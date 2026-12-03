using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 忧郁菇
/// </summary>
public class BlueMushroom : AtkWall
{

    public override void Start()
    {
        base.Start();
    }

    public override void AddElement(E_ElementStats elementStats, bool isChangeModel = true)
    {
        base.AddElement(elementStats, isChangeModel);

        //StartCoroutine(Yield(elementStats));
    }


    //IEnumerator Yield(E_ElementStats elementStats)
    //{
    //    yield return null;

    //    switch (elementStats)
    //    {
    //        case E_ElementStats.火:
    //            BurnSkill burnSkill = new BurnSkill(itemInfo.GetElementSkillInfo(elementStats, 1, false));
    //            burnSkill.SetIsProbabilityTrigger(true);
    //            burnSkill.SetTriggerProbability(0.2f);

    //            skillBaseList.Add(burnSkill);

    //            BurnValueUpSkill burnValueUpSkill = new BurnValueUpSkill(itemInfo.GetElementSkillInfo(elementStats, 2, false), burnSkill);
    //            burnValueUpSkill.SetProbabilityUp(0.4f);
    //            skillBaseList.Add(burnValueUpSkill);

    //            skillBaseList.Add( new IncinerationVortexSkill(itemInfo.GetElementSkillInfo(elementStats, 3, true)));
    //            skillBaseList.Add(new LethalSanctionSkill(itemInfo.GetElementSkillInfo(elementStats, 4, false),0.7f));
    //            skillBaseList.Add(new LavaEruptionSkill(itemInfo.GetElementSkillInfo(elementStats, 5, true)));
                
    //            break;
    //        case E_ElementStats.水:
    //            skillBaseList.Add(new AddMpPassivitySkill(itemInfo.GetElementSkillInfo(elementStats, 1, false), 1));

    //            skillBaseList.Add(new AddMpInitivateSkill(itemInfo.GetElementSkillInfo(elementStats, 3, true)));
    //            skillBaseList.Add(new AddAtkRadiusAndMaxMpSkill(itemInfo.GetElementSkillInfo(elementStats, 4, false), 1, 10));

    //            skillBaseList.Add(new AddMpSecondSkill(itemInfo.GetElementSkillInfo(elementStats, 5, false)));
    //            break;
    //        case E_ElementStats.木:
    //            break;
    //        case E_ElementStats.金:
    //            StealMoneySkill stealMoneySkill = new StealMoneySkill(itemInfo.GetElementSkillInfo(elementStats, 1, false), 0.2f, 1f);
    //            skillBaseList.Add(stealMoneySkill);
    //            skillBaseList.Add(new StealMoneyProbabilitySkill(itemInfo.GetElementSkillInfo(elementStats, 2, false), stealMoneySkill, 0.2f));
    //            skillBaseList.Add(new AddMoneySkill(itemInfo.GetElementSkillInfo(elementStats, 2, false)));
    //            break;
    //        case E_ElementStats.土:
    //            skillBaseList.Add(new PiercingDefSkill(itemInfo.GetElementSkillInfo(elementStats, 1, false), 0.3f, 0.3f));
    //            skillBaseList.Add(new ShieldExtraDamageSkill(itemInfo.GetElementSkillInfo(elementStats, 2, false)));


    //            break;
    //        case E_ElementStats.毒:
    //            break;
    //        case E_ElementStats.电:
    //            break;
    //        case E_ElementStats.风:
    //            break;
    //        case E_ElementStats.光:
    //            break;
    //        case E_ElementStats.暗:
    //            break;
    //    }


    //    foreach (var item in skillBaseList)
    //    {
    //        if (item.skillInfo.needElement == E_ElementStats.None)
    //            continue;
    //        if (item.skillInfo.skillType == E_SkillType.Initiactive)
    //            initiactiveSkillBaseElementDic.Add((item.skillInfo.needLv, item.skillInfo.needElement), item);
    //        if (item.skillInfo.skillType == E_SkillType.Passivity)
    //            passivitySkillBaseElementDic.Add((item.skillInfo.needLv, item.skillInfo.needElement), item);
    //    }

    //    OnlyPassivityRelease();
    //}


    public override void AnimatorShoot()
    {
        if (lvInfo == null) return;

        if ((AtkType & E_AtkWallAttackType.Combo) != 0)
            StartCoroutine(YieldCombo());
        else
            Shoot();

        MusicMgr.Instance().PlaySound(Consts.Res_Sound_ShootObj + "孢子");
        UsePassivitySkill(E_SkillTriggerType.OnAtk, monsterList);
    }

    public override void Shoot(UnityAction<GameObject> action = null)
    {
        int index = 0;
        base.Shoot((obj) =>
        {
            Vector3 outward = obj.transform.position - this.transform.position;
            outward.y = 0f;
            if (outward.sqrMagnitude > 0.001f)
            {
                obj.transform.rotation = Quaternion.LookRotation(outward.normalized, Vector3.up);
            }
            else if (shootObjSpawnPosList.Count > 0)
            {
                Quaternion rotation = this.transform.rotation * Quaternion.AngleAxis(360f / shootObjSpawnPosList.Count * index, Vector3.up);
                obj.transform.rotation = rotation;
            }
            index++;
            action?.Invoke(obj);
        });
    }
}
