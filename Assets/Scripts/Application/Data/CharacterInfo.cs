using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterInfo
{
    [HideInEditor]
    public string characterName;//名字

    [DisplayName("血量")]
    public int hp;//血量

    [DisplayName("攻击力")]
    public float atk;//攻击力

    [DisplayName("初始攻击速度")]
    public float atkSpeed;//攻击速度
    [DisplayName("最大攻击速度")]
    public float maxAtkSpeed;//最大攻速

    [DisplayName("攻击距离")]
    public float atkDis;//攻击距离

    [DisplayName("购买的金钱")]
    public float buyMoney;//购买的金钱

    [DisplayName("出售的金钱")]
    public float sellMoney;//英雄出售的金钱，怪物掉落的金钱

    [HideInEditor]
    public string description;//描述
}
