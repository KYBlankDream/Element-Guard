using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 魅惑菇
/// </summary>
public class GlamourMushroom : Trap
{
    Monster monster;

    private bool isTriggered;

    private void TryCharm(Collider other)
    {
        if (isTriggered)
            return;

        monster = other.GetComponentInParent<Monster>();
        if (!IsMonsterInTrapCell(monster))
            return;

        isTriggered = true;
        monster.GetPath(LevelMgr.Instance().startPosList[monster.entrance - 1]);
        monster.isCharm = true;

        monster.ChangeMaterial(new Color(1, 131f / 255f, 250f / 255f), 999);
        monster.SetLayer(LayerMask.NameToLayer("CharmMonster"));

        MusicMgr.Instance().PlaySound(Consts.Res_Sound_ShootObj + "魅惑菇");

        Destroy(this.gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        TryCharm(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryCharm(other);
    }
}
