using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterInfo : CharacterInfo
{
    [DisplayName("ID:")]
    public int id;

    [DisplayName("移动速度")]
    public float moveSpeed;//移动速度

    [DisplayName("怪物类型")]
    public E_MonsterType monsterType;//怪物类型

    [DisplayName("攻击类型")]
    public int atkType;//攻击类型

    [DisplayName("防御力")]
    public float def;//防御力

    [DisplayName("资源名称")]
    public string resName;//资源路径

    [DisplayName("受伤音效名字")]
    public string damageSoundName;
    [DisplayName("受伤音效数量")]
    public int damageSoundNum;

    [DisplayName("死亡音效名字")]
    public string deathSoundName;
    [DisplayName("死亡音效数量")]
    public int deathSoundNum;

    public MonsterInfo()
    {

    }


}
