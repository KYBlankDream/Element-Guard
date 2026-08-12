using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// ÷È»ó¹½
/// </summary>
public class GlamourMushroom : Trap
{
    Monster monster;

    private void OnTriggerEnter(Collider other)
    {
        monster = other.GetComponentInParent<Monster>();

        monster.GetPath(LevelMgr.Instance().startPosList[monster.entrance - 1]);
        monster.isCharm = true;

        monster.ChangeMaterial(new Color(1, 131f / 255f, 250f / 255f), 999);
        monster.SetLayer(LayerMask.NameToLayer("CharmMonster"));

        MusicMgr.Instance().PlaySound(Consts.Res_Sound_ShootObj + "÷È»ó¹½");

        Destroy(this.gameObject);
    }
    private void OnTriggerStay(Collider other)
    {
        
    }
}
