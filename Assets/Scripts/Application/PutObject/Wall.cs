using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Wall : MonoBehaviour
{
    public CellVector pos;
    public float y;
    private float beforeY;

    private Cell cell;//格子
    private AtkWall atkWall;//墙上的英雄


    private int needMoney;

    public WallInfo wallInfo;

    public bool isCanDestroy;//是否能被摧毁
    public bool changeIsCanDestroy;//修改的，主要还是放止Update多次操作，用于在运行中编辑它是否可以被摧毁，并保存数据
    public E_WallFunctionType wallFunctionType = E_WallFunctionType.Null;//墙的功能类型
    public float hp;

    BoxCollider coll;

    public Cell Cell
    {
        get { return cell; }
        set { cell = value; }
    }
    public int NeedMoney
    {
        get { return needMoney; }
    }

    public void InitInfo(Cell cell,Quaternion rotation, WallInfo wallInfo, Transform wallParent)
    {
        this.cell = cell;

        this.wallInfo = wallInfo;

        pos = wallInfo.pos;
        this.transform.rotation = rotation;
        isCanDestroy = wallInfo.isCanDestroy;
        this.y = wallInfo.pos.y;
        wallFunctionType = wallInfo.wallFunctionType;

        this.transform.SetParent(wallParent, false);//设置父对象

        coll = this.transform.AddComponent<BoxCollider>();
        if (isCanDestroy)
            coll.isTrigger = true;

        this.gameObject.layer = LayerMask.NameToLayer("Wall");


    }

    /// <summary>
    /// 墙是否可以放置英雄
    /// </summary>
    /// <returns></returns>
    public bool IsWallPut()
    {
        if (atkWall == null)
            return true;
        return false;
    }



    private void Update()
    {
            
        if (beforeY != y)
        {
            beforeY = y;
            pos.y = y;
            this.transform.position = pos.GetVector3();
        }
    }



    public void SetMovePos(Transform tran,Vector3 localPos)
    { 
        this.transform.SetParent(tran,false);
        this.transform.localPosition = localPos;

        cell.RemoveWall(this.pos, false);
        if (cell.wallList.Count <= 0)
            cell.isBlockedByWall = false;

        coll.isTrigger = true;
    }

    public void ChangeHp(float hp)
    {
        this.hp += hp;
        if (this.hp <= 0)
        {
            cell.RemoveWall(pos);
            cell.isBlockedByWall = false;
        }
    }

}

