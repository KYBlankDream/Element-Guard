using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 豌豆射手
/// </summary>
public class PeaShooter : AtkWall
{
    public override void Start()
    {
        base.Start();
        InitSkill();
    }

    private void InitSkill()
    {
        //skillBaseList.Add(new TimeAtkSpeedUpSkill(itemInfo.GetSkillInfo(1, false), 0.05f, true, false, 1f, 2, true, 10));
        //skillBaseList.Add(new TimeAtkSpeedUpSkill(itemInfo.GetSkillInfo(2, false), 0.08f, true, false, 1f, 2, true, 10));
        //skillBaseList.Add(new TimeAtkSpeedUpSkill(itemInfo.GetSkillInfo(3, false), 0.12f, true, false, 1f, 2, true, 10));
        //skillBaseList.Add(new TimeAtkSpeedUpSkill(itemInfo.GetSkillInfo(4, false), 0.15f, true, false, 1f, 2, true, 10));
        //skillBaseList.Add(new TimeAtkSpeedUpSkill(itemInfo.GetSkillInfo(5, false), 0.2f, true, false, 1f, 2, true, 10));

        ////skillBaseList.Add(new PermanentAtkSpeedUpSkill(itemInfo.GetSkillInfo(5, false)));//等级5

        //foreach (var item in skillBaseList)
        //{
        //    if (item.skillInfo.skillType == E_SkillType.Initiactive)
        //        initiactiveSkillBaseDic.Add(item.skillInfo.needLv, item);
        //    if (item.skillInfo.skillType == E_SkillType.Passivity)
        //        passivitySkillBaseDic.Add(item.skillInfo.needLv, item);
        //}
    }

    public override void AddElement(E_ElementStats elementStats, bool isChangeModel = true)
    {
        base.AddElement(elementStats, isChangeModel);

        //StartCoroutine(Yield(elementStats));
    }


    //IEnumerator Yield(E_ElementStats elementStats)
    //{
    //    yield return null;

    //    SkillInfo skillInfo = DataMgr.Instance().GetSkillInfo("爆炸");
    //    skillInfo.needElement = elementStats;
    //    //爆炸
    //    skillBaseList.Add(new BlastSkill(skillInfo));

    //    switch (elementStats)
    //    {
    //        case E_ElementStats.火:
    //            BurnSkill burnSkill = new BurnSkill(itemInfo.GetElementSkillInfo(elementStats, 1, false));
    //            skillBaseList.Add(burnSkill);
    //            skillBaseList.Add(new BurnValueUpSkill(itemInfo.GetElementSkillInfo(elementStats, 2, false), burnSkill));
    //            skillBaseList.Add(new BlazingBarrageSkill(itemInfo.GetElementSkillInfo(elementStats, 3, true)));
    //            skillBaseList.Add(new CumulativeDamageSkill(itemInfo.GetElementSkillInfo(elementStats, 4, false)));
    //            skillBaseList.Add(new FireMarkSkill(itemInfo.GetElementSkillInfo(elementStats, 5, true)));
    //            skillBaseList.Add(new PermanentAtkUpSkill(itemInfo.GetElementSkillInfo(elementStats, 5, false)));

    //            break;
    //        case E_ElementStats.水:
    //            skillBaseList.Add(new AddMpPassivitySkill(itemInfo.GetElementSkillInfo(elementStats, 1, false), 1));
    //            skillBaseList.Add(new WaterRushSkill(itemInfo.GetElementSkillInfo(elementStats, 2, false)));
    //            skillBaseList.Add(new AddMpInitivateSkill(itemInfo.GetElementSkillInfo(elementStats, 3, true)));
    //            skillBaseList.Add(new AddAtkSpeedAndMaxMpSkill(itemInfo.GetElementSkillInfo(elementStats, 4, false),1,10));
    //            skillBaseList.Add(new TorrentPenetrationSkill(itemInfo.GetElementSkillInfo(elementStats, 5, true),0.3f,3));
    //            skillBaseList.Add(new AddMpSecondSkill(itemInfo.GetElementSkillInfo(elementStats, 5, false)));
    //            break;
    //        case E_ElementStats.木:
    //            EntangleSkill entangleSkill = new EntangleSkill(itemInfo.GetElementSkillInfo(elementStats, 1, false), 1f);
    //            skillBaseList.Add(entangleSkill);
    //            skillBaseList.Add(new AddEntangleTimeSkill(itemInfo.GetElementSkillInfo(elementStats, 2, false), entangleSkill, 1f));
    //            skillBaseList.Add(new EntangleAreaSkill(itemInfo.GetElementSkillInfo(elementStats, 3, true)));
    //            skillBaseList.Add(new BreatOfDecaySkill(itemInfo.GetElementSkillInfo(elementStats, 4, false)));
    //            break;
    //        case E_ElementStats.金:
    //            StealMoneySkill stealMoneySkill = new StealMoneySkill(itemInfo.GetElementSkillInfo(elementStats, 1, false), 0.2f, 1f);
    //            skillBaseList.Add(stealMoneySkill);
    //            skillBaseList.Add(new StealMoneyProbabilitySkill(itemInfo.GetElementSkillInfo(elementStats, 2, false), stealMoneySkill, 0.2f));
    //            skillBaseList.Add(new MidasTouchSkill(itemInfo.GetElementSkillInfo(elementStats, 3, true), 1));
    //            break;
    //        case E_ElementStats.土:
    //            skillBaseList.Add(new PiercingDefSkill(itemInfo.GetElementSkillInfo(elementStats, 1, false),1, 0.3f));
    //            skillBaseList.Add(new ShieldExtraDamageSkill(itemInfo.GetElementSkillInfo(elementStats, 2, false)));
    //            skillBaseList.Add(new ShatteringStrikeSkill(itemInfo.GetElementSkillInfo(elementStats, 3, true)));

    //            skillBaseList.Add(new PiercingTremorSkill(itemInfo.GetElementSkillInfo(elementStats, 4, false),5,1,2));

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

}
