using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface I_AttackType
{
    public void Damage(ShootObj shootObj,Monster monster);
}


public class SingleAttackType : I_AttackType
{
    public void Damage(ShootObj shootObj, Monster mosnter)
    {
        shootObj.SingleDamage(mosnter);
    }
}

public class RadiusAttackType : I_AttackType
{
    public void Damage(ShootObj shootObj, Monster mosnter)
    {
        shootObj.SingleDamage(mosnter);
        shootObj.RadiusDamage();
    }
}



