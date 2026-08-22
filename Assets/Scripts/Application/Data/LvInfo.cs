using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LvInfo : CharacterInfo
{
    [HideInEditor]
    public int lvId;//等级

    [DisplayName("物体显示资源路径")]
    public string lvShowObjResPath;//等级显示的物体资源路径

    [DisplayName("子弹数据")]
    public ShootObjInfo shootObjInfo;//子弹数据

    
    [DisplayName("攻击类型")]
    [EnumMultiSelectOrSingleSelect(true)]
    public E_AtkWallAttackType attackType;

    [DisplayName("范围攻击的攻击范围")]
    [ShowIfEnumValue("attackType",E_AtkWallAttackType.Radius)]
    public float radiusAtkRadius;
    [DisplayName("范围攻击的伤害衰减")]
    [ShowIfEnumValue("attackType", E_AtkWallAttackType.Radius)]
    [Range(0,1)]
    public float radiusAtkDamageCutDown;
    [HideInEditor]
    public float radiusAtkDamageUp;//范围攻击的伤害提升

    [DisplayName("穿透次数")]
    [ShowIfEnumValue("attackType", E_AtkWallAttackType.Penetration)]
    public float penetrationNum;//穿透次数

    [DisplayName("弹射次数")]
    [ShowIfEnumValue("attackType", E_AtkWallAttackType.Catapult)]
    public int catapultNum;//弹射次数
    [DisplayName("弹射范围")]
    [ShowIfEnumValue("attackType", E_AtkWallAttackType.Catapult)]
    public float catapultRadius;//弹射范围

    [DisplayName("连击次数")]
    [ShowIfEnumValue("attackType",E_AtkWallAttackType.Combo)]
    public int comboNum;//连击次数
    [DisplayName("连击间隔时间")]
    [ShowIfEnumValue("attackType", E_AtkWallAttackType.Combo)]
    public float comboIntervalTime;//连击间隔时间

    [HideInEditor]
    public List<LvSkillInfo> initiactiveSkillInfoList = new List<LvSkillInfo>();//主动技能数据
    [HideInEditor]
    public List<LvSkillInfo> passivitySkillInfoList = new List<LvSkillInfo>();//被动技能数据

    [HideInEditor]
    public E_ElementStats element;//元素

    public LvInfo() { }
    public LvInfo(int lvId)
    {
        this.lvId = lvId;
    }

    public List<LvSkillInfo> GetLvSkillInfoList(bool isInitiactiveOrPassivity)
    {
        if (isInitiactiveOrPassivity)
        {
            for (int i = 0; i < initiactiveSkillInfoList.Count; i++)
            {
                if (element != E_ElementStats.None)
                    initiactiveSkillInfoList[i].skillInfo.needElement = element;
                initiactiveSkillInfoList[i].skillInfo.needLv = lvId;
            }

            return initiactiveSkillInfoList;
        }
        else
        {
            for (int i = 0; i < passivitySkillInfoList.Count; i++)
            {
                if (element != E_ElementStats.None)
                    passivitySkillInfoList[i].skillInfo.needElement = element;
                passivitySkillInfoList[i].skillInfo.needLv = lvId;
            }
            
            return passivitySkillInfoList;
        }
    }

    public List<SkillInfo> GetSkillInfoList(bool isInitiactiveOrPassivity)
    {
        List<SkillInfo> skillInfoList = new List<SkillInfo>();
        if (isInitiactiveOrPassivity)
        {
            foreach (var item in initiactiveSkillInfoList)
            {
                skillInfoList.Add(item.skillInfo);
            }
            
        }
        else
        {
            foreach (var item in passivitySkillInfoList)
            {
                skillInfoList.Add(item.skillInfo);
            }
        }
        return skillInfoList;
    }

    
}
