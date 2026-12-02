using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PreviewObj : Character
{
    public CellVector cellPos;

    bool isAtkRadius;

    Outline outline = new Outline();
    E_UITab tab;

    GameObject sonObj;

    public void InitInfo(CellVector cellPos,E_UITab item)
    {
        this.cellPos = cellPos;
        this.tab = item;

        this.transform.position = cellPos.GetVector3() + Vector3.up;


        if (sonObj != null )
            sonObj.transform.position = this.transform.position + Vector3.up * 0.1f;
    }
    public void SetAtkRadiusShow(float radius)
    {
        AtkRadius = radius;
        if (!isAtkRadius)
        {
            AtkRadiusShow((obj) =>
            {
                isAtkRadius = true;

                this.sonObj = obj;
            });
        }
    }


    public void RemoveSon()
    {
        if (sonObj != null)
            PoolMgr.Instance().OnDisable(sonObj);
    }


    public override void ChangeHp(float hp, bool isPercentOrValue, bool isMaxOrCurrent, bool isTriggerAnimation, bool isHasSound = true, float defPenetration = 0, float shieldExtraDamage = 0)
    {
        CurrentHp += hp;
    }


    public void SetOutline()
    {
        outline.SetOutline(this.gameObject, true, tab);
    }
}

