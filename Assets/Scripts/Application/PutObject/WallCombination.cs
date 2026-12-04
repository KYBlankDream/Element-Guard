using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using static Unity.Burst.Intrinsics.X86.Avx;

public class WallCombination : MonoBehaviour
{
    E_WallCombinationType wallCombinationType;//墙组合类型
    bool isBelongWall;//是否属于墙

    public List<GameObject> previewObjList = new List<GameObject>();//预览的对象列表
    ItemInfo itemInfo;
    E_UITab tab;

    string resPath;

    Vector3 wallPos;//预览的位置

    Cell nowMouseCell;
    Cell beforeMouseCell;


    public List<int> ints;//组合的墙数量
    public List<Cell> cellList;//要放置的格子列表

    bool isCanPut;
    bool isRotate;


    /// <summary>
    /// 设置组合类型
    /// </summary>
    /// <param name="wallCombinationType"></param>
    public void SetCombinationType(E_WallCombinationType wallCombinationType,bool isBelongWall)
    {
        this.wallCombinationType = wallCombinationType;
        this.isBelongWall = isBelongWall;
        ints = GetNineDirection();
    }

    public void AddPreviewObj(GameObject obj,string resPath)
    {
        this.resPath = resPath;

        if(!previewObjList.Contains(obj))
            previewObjList.Add(obj);

        //设置父物体
        obj.transform.SetParent(this.transform, false);

        //添加脚本
        PreviewObj previewObj = obj.AddComponent<PreviewObj>();

        if (itemInfo == null)
            return;
        previewObj.SetAtkRadiusShow(itemInfo.GetLvInfo(1).atkDis);
        previewObj.ChangeHp(itemInfo.lvInfoList[0].hp,false,false,false,false);

    }
    public void SetItem(Item item)
    {
        if (item == null)
            return;

        this.itemInfo = item.itemInfo;
        tab = item.tab;
    }


    /// <summary>
    /// 获得9个方向
    /// </summary>
    /// <returns></returns>
    List<int> GetNineDirection()
    {

        switch (wallCombinationType)
        {
            case E_WallCombinationType.O:
                switch (this.transform.eulerAngles.y)
                {
                    case 0:
                        return new List<int> { 1, 2, 4, 5 };
                    case 90:
                        return new List<int> { 2, 3, 5, 6 };
                    case 180:
                        return new List<int> { 5, 6, 8, 9 };
                    case 270:
                        return new List<int> { 4, 5, 7, 8 };
                }
                break;
            case E_WallCombinationType.I:
                switch (this.transform.eulerAngles.y)
                {
                    case 0:
                    case 180:
                        return new List<int> { 2, 5, 8 };
                    case 90:
                    case 270:
                        return new List<int> { 4, 5, 6 };
                }
                break;
            case E_WallCombinationType.S:
                switch (this.transform.eulerAngles.y)
                {
                    case 0:
                        return new List<int> { 2, 3, 4, 5};
                    case 90:
                        return new List<int> { 2, 5, 6, 9 };
                    case 180:
                        return new List<int> { 5, 6, 7, 8 };
                    case 270:
                        return new List<int> { 1, 4, 5, 8 };
                }
                break;
            case E_WallCombinationType.Z:
                switch (this.transform.eulerAngles.y)
                {
                    case 0:
                        return new List<int> { 1, 2, 5, 6 };
                    case 90:
                        return new List<int> { 3, 5, 6, 8 };
                    case 180:
                        return new List<int> { 4, 5, 8, 9 };
                    case 270:
                        return new List<int> { 2, 4, 5, 7 };
                }
                break;
            case E_WallCombinationType.短J:
                switch (this.transform.eulerAngles.y)
                {
                    case 0:
                        return new List<int> { 6, 8, 9 };
                    case 90:
                        return new List<int> { 4, 7, 8 };
                    case 180:
                        return new List<int> { 1, 2, 4 };
                    case 270:
                        return new List<int> { 2, 3, 6 };
                }
                break;
            case E_WallCombinationType.J:
                switch (this.transform.eulerAngles.y)
                {
                    case 0:
                        return new List<int> { 3, 6, 8, 9 };
                    case 90:
                        return new List<int> { 4, 7, 8, 9 };
                    case 180:
                        return new List<int> { 1, 2, 4, 7 };
                    case 270:
                        return new List<int> { 1, 2, 3, 6 };
                }
                break;
            case E_WallCombinationType.L:
                switch (this.transform.eulerAngles.y)
                {
                    case 0:
                        return new List<int> { 1, 4, 7, 8 };
                    case 90:
                        return new List<int> { 1, 2, 3, 4 };
                    case 180:
                        return new List<int> { 2, 3, 6, 9 };
                    case 270:
                        return new List<int> { 6, 7, 8, 9 };
                }
                break;
            case E_WallCombinationType.T:
                switch (this.transform.eulerAngles.y)
                {
                    case 0:
                        return new List<int> { 1, 2, 3, 5, 8 };
                    case 90:
                        return new List<int> { 3, 4, 5, 6, 9 };
                    case 180:
                        return new List<int> { 2, 5, 7, 8, 9 };
                    case 270:
                        return new List<int> { 1, 4, 5, 6, 7 };
                }
                break;
            case E_WallCombinationType.N:
                switch (this.transform.eulerAngles.y)
                {
                    case 0:
                        return new List<int> { 1, 2, 3, 4, 6, 7, 9 };
                    case 90:
                        return new List<int> { 1, 2, 3, 6, 7, 8, 9 };
                    case 180:
                        return new List<int> { 1, 3, 4, 6, 7, 8, 9 };
                    case 270:
                        return new List<int> { 1, 2, 3, 4, 7, 8, 9 };
                }
                break;
            case E_WallCombinationType.十字架:
                switch (this.transform.eulerAngles.y)
                {
                    case 0:
                    case 90:
                    case 180:
                    case 270:
                        return new List<int> { 2, 4, 5, 6, 8 };
                }
                break;
            case E_WallCombinationType.一个方块:
                switch (this.transform.eulerAngles.y)
                {
                    case 0:
                    case 90:
                    case 180:
                    case 270:
                        return new List<int> {5};
                }
                break;
        }
        return new List<int>();
    }

    public void GetCell(Cell cell,List<int> ints)
    {
        cellList = new List<Cell>();
        for (int i = 0; i < ints.Count; i++)
        {
            if (ints[i] == 1)
                cellList.Add(LevelMgr.Instance().GetCellByVector(new CellVector(cell.cellPos.x - 1, 0, cell.cellPos.z + 1)));//左上
            if (ints[i] == 2)
                cellList.Add(LevelMgr.Instance().GetCellByVector(new CellVector(cell.cellPos.x, 0, cell.cellPos.z + 1)));//上
            if (ints[i] == 3)
                cellList.Add(LevelMgr.Instance().GetCellByVector(new CellVector(cell.cellPos.x + 1, 0, cell.cellPos.z + 1)));//右上
            if (ints[i] == 4)
                cellList.Add(LevelMgr.Instance().GetCellByVector(new CellVector(cell.cellPos.x - 1, 0, cell.cellPos.z)));//左
            if (ints[i] == 5)
                cellList.Add(cell);//中
            if (ints[i] == 6)
                cellList.Add(LevelMgr.Instance().GetCellByVector(new CellVector(cell.cellPos.x + 1, 0, cell.cellPos.z)));//右
            if (ints[i] == 7)
                cellList.Add(LevelMgr.Instance().GetCellByVector(new CellVector(cell.cellPos.x - 1, 0, cell.cellPos.z - 1)));//左下
            if (ints[i] == 8)
                cellList.Add(LevelMgr.Instance().GetCellByVector(new CellVector(cell.cellPos.x, 0, cell.cellPos.z - 1)));//下
            if (ints[i] == 9)
                cellList.Add(LevelMgr.Instance().GetCellByVector(new CellVector(cell.cellPos.x + 1, 0, cell.cellPos.z - 1)));//右下
        }
    }
    private void Update()
    {
        if (!WallCombinationMgr.Instance().isActive || previewObjList.Count <= 0)
            return;

        nowMouseCell = LevelMgr.Instance().GetCellByMousePos();


        //这里主要是僵尸走到该格子内，需要切换屏障出来
        if(cellList != null && isBelongWall )
        {
            for (int i = 0; i < cellList.Count; i++)
            {
                //移除屏障
                if (!cellList[i].isUpdateActiveArea || cellList[i].IsCanPut() && !previewObjList[i].gameObject.activeSelf)
                {
                    TipObjectMgr.Instance().RemoveRedBarrier(previewObjList);
                    if(!TipObjectMgr.Instance().isRed && cellList[i].isUpdateActiveArea)
                        isCanPut = true;
                }
                if(itemInfo == null || (itemInfo!= null && itemInfo.tab != E_UITab.AtkWall))
                {
                    if (cellList[i].isUpdateActiveArea && !cellList[i].IsCanPut() && previewObjList[i].gameObject.activeSelf)
                    {
                        TipObjectMgr.Instance().CreateRedBarrier(previewObjList[i]);
                        isCanPut = false;
                    }
                }
            }
        }



        //如果鼠标当前下的格子不是现在的格子 或者 旋转了
        if (beforeMouseCell != nowMouseCell || isRotate)
        {
             
            //就让他等于
            beforeMouseCell = nowMouseCell;
            isRotate = false;

            if (nowMouseCell != null)
            {
                //然后把组合的中心设置成现在鼠标下的格子位置
                this.transform.position = nowMouseCell.transform.position;
            }



            //每次移动到新格子或旋转时，先清空上一格残留的红色屏障，避免多个屏障叠加显示
            TipObjectMgr.Instance().RemoveRedBarrier(previewObjList);

            //把之前设置的格子是否在预览墙设置为false
            SetPreviewWallIsOn(false);

            //得到格子列表
            GetCell(nowMouseCell, ints);

            if (cellList.Count <= 0)
                return;

            //如果属于墙，格子列表的预览墙设置成True
            if (isBelongWall)
                SetPreviewWallIsOn(true);

            for (int i = 0; i < previewObjList.Count; i++)
            {
                cellList[i].previewWall = previewObjList[i].GetComponent<PreviewObj>();
            }

            if (itemInfo == null || (itemInfo != null && itemInfo.tab != E_UITab.AtkWall))
            {
                //画线
                TipObjectMgr.Instance().DrawPathLine();
                //创建矿车
                TipObjectMgr.Instance().CreateMineCarAndSetPath();

                //if (!nowMouseCell.isUpdateActiveArea)
                //    return;

                //显示格子活动区域描边
                TipObjectMgr.Instance().IsShowCellActiveAreaOutline(true);
            }

            //遍历预览对象列表
            for (int i = 0; i < previewObjList.Count; i++)
            {
                //预览对象的位置
                if (itemInfo!= null && itemInfo.tab == E_UITab.AtkWall)
                {
                    if (cellList[i].wallList.Count > 0)
                        previewObjList[i].GetComponent<PreviewObj>().InitInfo(cellList[i].wallList[0].pos, tab);
                    else
                        previewObjList[i].GetComponent<PreviewObj>().InitInfo(cellList[i].cellPos, tab);

                    //屏障部分
                    if (!cellList[i].isUpdateActiveArea || TipObjectMgr.Instance().isRed || (isBelongWall && !cellList[i].isCanPutAtkWall))
                        isCanPut = false;
                }
                else
                {
                    previewObjList[i].GetComponent<PreviewObj>().InitInfo(cellList[i].cellPos, tab);

                    //屏障部分
                    if (!cellList[i].isUpdateActiveArea || TipObjectMgr.Instance().isRed || (isBelongWall && !cellList[i].isCanPut))
                    {
                        if (!cellList[i].isCanPut)
                            TipObjectMgr.Instance().CreateRedBarrier(previewObjList[i]);
                        isCanPut = false;
                    }
                }
            }
                    
            
            for (int j = 0; j < previewObjList.Count; j++)
            {
                if (itemInfo != null && itemInfo.tab == E_UITab.AtkWall)
                {
                    if (!cellList[j].isUpdateActiveArea || TipObjectMgr.Instance().isRed || (isBelongWall && !cellList[j].isCanPutAtkWall))
                    {
                        return;
                    }
                }
                else if (!cellList[j].isUpdateActiveArea || TipObjectMgr.Instance().isRed || (isBelongWall && !cellList[j].isCanPut))
                {
                    return;
                }
            }
            TipObjectMgr.Instance().RemoveRedBarrier(previewObjList);
            isCanPut = true;
        }
    }



    /// <summary>
    /// 确定放置
    /// </summary>
    public bool SurePut()
    {

        List<GameObject> objList = new List<GameObject>();
        if (isCanPut)
        {
            //创建放置的墙
            for (int i = 0; i < cellList.Count; i++)
            {
                wallPos = cellList[i].cellPos.GetVector3();
                if (itemInfo != null && itemInfo.tab == E_UITab.AtkWall)
                    wallPos.y = 2;
                else
                    wallPos.y = 1;
                WallInfo wallInfo = new WallInfo(wallPos.x,wallPos.y,wallPos.z, resPath);
                objList.Add(SpawnMgr.Instance().SpawnWall(cellList[i],this.transform.rotation, wallInfo, LevelMgr.Instance().wallParent,isBelongWall));

                //更新最短路径
                MonsterGenerator.Instance().SetShortesPath();
            }


            if (itemInfo != null)
            {
                switch (tab)
                {
                    case E_UITab.AtkWall:
                        for (int i = 0; i < cellList.Count; i++)
                        {
                            if (!cellList[i].isCanPutAtkWall)
                            {
                                List<Wall> wallList = cellList[i].wallList;
                                for (int j = 0; j < wallList.Count; j++)
                                {
                                    cellList[i].RemoveWall(wallList[j].pos);
                                }

                            }
                            else
                            {
                                cellList[i].SetStartIsCanPutAtkWall();
                                Remove();
                                LevelMgr.Instance().ChangeMoney(-itemInfo.GetCreateMoney());
                                //隐藏格子活动区域描边
                                TipObjectMgr.Instance().IsShowCellActiveAreaOutline(false);
                                MusicMgr.Instance().PlaySound("草类型方块放置", 4);
                                return true;
                            }
                        }
                        break;
                    case E_UITab.Ore:

                        objList[0].AddComponent<Ore>();
                        Remove();
                        LevelMgr.Instance().ChangeMoney(-itemInfo.GetCreateMoney());
                        //隐藏格子活动区域描边
                        TipObjectMgr.Instance().IsShowCellActiveAreaOutline(false);
                        MusicMgr.Instance().PlaySound("草类型方块放置", 4);
                        return true;

                    case E_UITab.BackPack:

                        if(itemInfo.currentNum > 0)
                        {
                            //移除背包数据中的数据
                            BackPackMgr.Instance().RemoveItem(itemInfo.itemId);
                            //更新一下ItemInfo的数据，保持currentNum的一致
                            itemInfo = BackPackMgr.Instance().GetItemInfo(itemInfo.itemId);

                            if (itemInfo == null || itemInfo.currentNum <= 0)
                            {
                                Remove();
                                //隐藏格子活动区域描边
                                TipObjectMgr.Instance().IsShowCellActiveAreaOutline(false);
                                MusicMgr.Instance().PlaySound("草类型方块放置", 4);
                                return true;
                            }
                        }

                        break;
                    default:
                        Remove();
                        LevelMgr.Instance().ChangeMoney(-itemInfo.GetCreateMoney());
                        //隐藏格子活动区域描边
                        TipObjectMgr.Instance().IsShowCellActiveAreaOutline(false);
                        MusicMgr.Instance().PlaySound("草类型方块放置", 4);
                        return true;
                }

            }
            else
            {
                //并且移除自己，需要看情况进行扣钱，随机俄罗斯方块不需要，另外需要
                Remove();
                //隐藏格子活动区域描边
                TipObjectMgr.Instance().IsShowCellActiveAreaOutline(false);
                MusicMgr.Instance().PlaySound("草类型方块放置", 4);
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// 旋转
    /// </summary>
    public void Rotate()
    {
        isRotate = true;
        //绕着自己转
        this.transform.rotation *= Quaternion.AngleAxis(90, Vector3.up);
        ints = GetNineDirection();

    }

    public void Remove()
    {
        TipObjectMgr.Instance().RemoveRedBarrier(previewObjList);

        //预览墙下的格子恢复状态
        SetPreviewWallIsOn(false);

        //移除铁轨
        TipObjectMgr.Instance().RemovePathLine();
        //移除矿车
        TipObjectMgr.Instance().RemoveMineCar();

        //隐藏格子活动区域描边
        TipObjectMgr.Instance().IsShowCellActiveAreaOutline(false);

        for (int i = 0; i < previewObjList.Count; i++)
        {
            previewObjList[i].GetComponent<PreviewObj>().RemoveSon();
        }

        //删除自己
        Destroy(gameObject);
    }

    /// <summary>
    /// 设置预览墙的格子状态
    /// </summary>
    /// <param name="isOn"></param>
    void SetPreviewWallIsOn(bool isOn)
    {
        if (cellList == null)
            return;

        for (int i = 0; i < cellList.Count; i++)
        {
            cellList[i].IsPreviewWall = isOn;
            if (cellList[i].wallList.Count <= 0)
                cellList[i].isBlockedByWall = false;
        }
    }

}
