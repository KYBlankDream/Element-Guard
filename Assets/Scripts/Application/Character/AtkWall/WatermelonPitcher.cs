using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 西瓜投手
/// </summary>
public class WatermelonPitcher: AtkWall
{
    public bool isPowerfulMelon;//是否强力瓜
    public bool isLignification;//是否木质化
    public float lignificationValue;//木质化减速值
    public int lignificationCurrentNum;//木质化当前次数
    public float lignificationCount;//木质化次数
    public override void Start()
    {
        base.Start();

        //skillBaseList.Add(new MoveSpeedDownSkill(itemInfo.GetSkillInfo(1, true), 10, true, false));
        //skillBaseList.Add(new MoveSpeedDownSkill(itemInfo.GetSkillInfo(2, true), 20, true, false));
        //skillBaseList.Add(new MoveSpeedDownSkill(itemInfo.GetSkillInfo(3, true), 30, true, false));
        //skillBaseList.Add(new MoveSpeedDownSkill(itemInfo.GetSkillInfo(4, true), 40, true, false));
        //skillBaseList.Add(new MoveSpeedDownSkill(itemInfo.GetSkillInfo(5, true), 50, true, false));
        //skillBaseList.Add(new GiantWatermelonSkill(itemInfo.GetSkillInfo(1,true)));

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

    //    switch (elementStats)
    //    {
    //        case E_ElementStats.火:
    //            BurnSkill burnSkill = new BurnSkill(itemInfo.GetElementSkillInfo(elementStats, 1, false));
    //            skillBaseList.Add(burnSkill);
    //            skillBaseList.Add(new BurnValueUpSkill(itemInfo.GetElementSkillInfo(elementStats, 2, false), burnSkill));
    //            skillBaseList.Add(new SnipeSkill(itemInfo.GetElementSkillInfo(elementStats, 3, true)));
    //            skillBaseList.Add(new GiantWatermelonSkill(itemInfo.GetElementSkillInfo(elementStats, 5, true)));
    //            skillBaseList.Add(new DestructionBlowSkill(itemInfo.GetElementSkillInfo(elementStats, 5, false)));
    //            break;
    //        case E_ElementStats.水:
    //            skillBaseList.Add(new AddMpPassivitySkill(itemInfo.GetElementSkillInfo(elementStats, 1, false), 3));
    //            skillBaseList.Add(new WatermelonMaskSkill(itemInfo.GetElementSkillInfo(elementStats, 2, false)));
    //            skillBaseList.Add(new AddMpInitivateSkill(itemInfo.GetElementSkillInfo(elementStats, 3, true)));
    //            skillBaseList.Add(new AddAtkAndMaxMpSkill(itemInfo.GetElementSkillInfo(elementStats, 4, false),5,10));
    //            skillBaseList.Add(new VortexCageSkill(itemInfo.GetElementSkillInfo(elementStats, 5, true)));
    //            skillBaseList.Add(new AddMpSecondSkill(itemInfo.GetElementSkillInfo(elementStats, 5, false)));
    //            break;
    //        case E_ElementStats.木:
    //            EntangleSkill entangleSkill = new EntangleSkill(itemInfo.GetElementSkillInfo(elementStats, 1, false), 1, true);
    //            skillBaseList.Add(entangleSkill) ;
    //            skillBaseList.Add(new EntangleRadiusSkill(itemInfo.GetElementSkillInfo(elementStats, 2, false), entangleSkill));

    //            skillBaseList.Add(new WrathOfNatureSkill(itemInfo.GetElementSkillInfo(elementStats, 5, true)));
    //            break;
    //        case E_ElementStats.金:
    //            StealMoneySkill stealMoneySkill = new StealMoneySkill(itemInfo.GetElementSkillInfo(elementStats, 1, false), 1, 2f);
    //            skillBaseList.Add(stealMoneySkill);
    //            skillBaseList.Add(new StealMoneyUpSkill(itemInfo.GetElementSkillInfo(elementStats, 2, false), stealMoneySkill,3f));
    //            break;
    //        case E_ElementStats.土:
    //            skillBaseList.Add(new PiercingDefSkill(itemInfo.GetElementSkillInfo(elementStats, 1, false),1, 1f));
    //            skillBaseList.Add(new ShieldExtraDamageSkill(itemInfo.GetElementSkillInfo(elementStats, 2, false)));
    //            skillBaseList.Add(new VibrateComboSkill(itemInfo.GetElementSkillInfo(elementStats, 3, true)));
    //            skillBaseList.Add(new BattleFervorSkill(itemInfo.GetElementSkillInfo(elementStats, 4, false), 0.5f)) ;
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
