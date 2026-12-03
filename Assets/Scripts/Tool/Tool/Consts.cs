using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum E_CellEffectType
{
    Null,//无效果
    Decelerate,//减速效果
    Damage,//伤害效果
}
public enum E_BuildType
{
    Wall,//墙
    Hero,//英雄
    ElementElf,//元素精灵

    Num = 3
}

/// <summary>
/// 墙的功能类型
/// </summary>
public enum E_WallFunctionType
{
    Null,//无
    Atk,//攻击
    Function,//功能
    Trap//陷阱
}
public enum E_MonsterType
{
    None,
    [DisplayName("普通怪物")]
    Walk,
    [DisplayName("飞行怪物")]
    Fly,
    [DisplayName("游泳怪物")]
    Sea,
    [DisplayName("行走+游泳怪物")]
    WalkAndSea
}


/// <summary>
/// 检测范围内选择攻击的怪物
/// </summary>
public enum E_CheckRadiusSelectMonster
{
    Latest,//最近的距离
    LeastHp//最少的血量
    
}

/// <summary>
/// 墙组合类型
/// </summary>
public enum E_WallCombinationType 
{
    O,
    I,
    S,
    Z,
    短J,
    J,
    L,
    T,
    N,
    十字架,
    一个方块
}

/// <summary>
/// 英雄类型
/// </summary>
public enum E_AtkWallType 
{
    [DisplayName("攻击型")]
    Attack,//攻击
    [DisplayName("功能型")]
    GongNeng//功能
}

[Flags]
/// <summary>
/// 攻击墙攻击类型
/// </summary>
public enum E_AtkWallAttackType
{
    [DisplayName("单体")]
    Single = 1 << 0,//单体
    [DisplayName("范围")]
    Radius = 1 << 1,//范围
    [DisplayName("穿透")]
    Penetration = 1 << 2,
    [DisplayName("弹射")]
    Catapult = 1 << 3,
    [DisplayName("连击")]
    Combo = 1 << 4,
    [DisplayName("无")]
    None = 0//无
}

/// <summary>
/// 攻击墙攻击模式
/// </summary>
public enum E_AtkWallAttackMode
{
    [DisplayName("直线攻击")]
    StraightLine,
    [DisplayName("自身单位")]
    SelfUnit,
    [DisplayName("抛物线")]
    Parabola
}


public enum E_UITab
{
    [DisplayName("功能道具")]
    FunctionItem,

    [DisplayName("攻击塔")]
    AtkWall,

    [DisplayName("矿石")]
    Ore,

    [DisplayName("元素")]
    Element,

    [DisplayName("购买道具")]
    BuyItem,

    [HideInEditor]
    BackPack//背包
}

public enum E_GameDayAndNight
{
    Day,//白天
    DayAndNightCycle,//日夜循环
    Night//夜晚
}

public enum E_ElementStats
{
    None,
    火 = 1 << 0,//火
    水 = 1 << 1,//水
    木 = 1 << 2,//木
    金 = 1 << 3,//金
    土 = 1 << 4,//土
    毒 = 1 << 5,//毒
    电 = 1 << 6,//电
    风 = 1 << 7,//风
    光 = 1 << 8,//光
    暗 = 1 << 9//暗
}


public enum E_ArrowType
{
    None,
    燃烧箭头,//燃烧
    毒箭头,//中毒
    减速箭头,//减速
    击退箭头,//击退数格
    虚弱箭头,//破甲
    力量箭头//攻击力比普通的高
}

public enum E_SkillType
{
    [DisplayName("主动技能")]
    Initiactive,

    [DisplayName("被动技能")]
    Passivity
}

/// <summary>
/// 技能释放类型
/// </summary>
public enum E_SkillEffectType
{
    [DisplayName("对选定单体目标释放")]
    Targeted,    // 选定目标释放（如狙击一名敌人）
    [DisplayName("对目标区域释放")]
    Area,        // 选定区域释放（如箭雨、西瓜雨）
    [DisplayName("对自身释放")]
    Self,        // 自己施放（如加速、护盾）
    [DisplayName("指定方向释放")]
    Directional // 指定方向释放（如激光、冲击波）
}

public enum E_SkillTriggerType
{
    [DisplayName("命中后触发")]
    OnAfterHit,      // 命中时触发
    [DisplayName("攻击时触发")]
    OnAtk,      // 攻击时触发
    [DisplayName("进入攻击范围内生效")]
    OnEnterAtkRange,
    [DisplayName("施法时立即生效")]
    Normal,     // 施法时立即生效
    [DisplayName("仅仅添加时释放一次")]
    Only,     // 仅仅释放一次
    [DisplayName("条件触发")]
    Conditions,//条件
    [DisplayName("命中前触发")]
    OnBeforeHit
}







public enum BlendMode
{
    Opaque = 0,
    Cutout = 1,
    Fade = 2,   
    Transparent = 3 
}

public class Consts
{
    //面板名
    //改键面板
    public const string P_CustomKeyPanel = "CustomKeyPanel";
    //测试面板
    public const string P_TestPanel = "TestPanel";

    public const string P_GameSelectPanel = "GameSelectPanel";
    public const string P_2_WallSelect = "WallSelect";
    public const string P_2_HeroSelect = "HeroSelect";






    //
    public const string Res_Combination土地 = "PlaneAndBuild/Combination/土地/砖块";

    public const string Res_PlaneAndBuild = "PlaneAndBuild/";
    public const string Res_AtkWall = "PlaneAndBuild/AtkWall/";
    public const string Res_Plane = "PlaneAndBuild/Plane/";
    public const string Res_ShootObj = "PlaneAndBuild/ShootObj/";
    public const string Res_Wall = "PlaneAndBuild/Wall/";
    public const string Res_Hero = "Hero/";
    public const string Res_Monster = "Monster/";
    public const string Res_Material = "Material/";
    public const string Res_Texture = "Texture/";
    public const string Res_Skill = "PlaneAndBuild/Skill/";
    public const string Res_Tip = "PlaneAndBuild/Tips/";
    public const string Res_Item = "PlaneAndBuild/Item/";
    public const string Res_Environment = "PlaneAndBuild/Environment/";


    public const string Res_UI_Sprite = "UI/Sprite/";
    public const string Res_UI_Atlas = "UI/Sprite/Atlas/";
    public const string Res_UI_Items = "UI/Sprite/Atlas/Items/";
    public const string Res_UI_Other = "UI/Other/";
    public const string Res_UI_Clock = "UI/Sprite/Clock/";
    public const string Res_UI_Paper = "UI/Sprite/Paper/";

    //粒子特效
    public const string Res_Effect_SkillEffect = "Effect/SkillEffect/";//技能特效

    public const string Res_Effect_Blast = "Effect/Blast";//爆炸粒子
    public const string Res_Effect_Death = "Effect/Death";//怪物死亡例子
    public const string Res_Effect_Portal = "Effect/Portal";//末影粒子
    public const string Res_Effect_Burn = "Effect/Burn";//燃烧粒子



    public const string Res_Sound_UI = "UI/";//UI音效
    public const string Res_Sound_ShootObj = "ShootObj/";//子弹音效


}



