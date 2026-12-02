using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class AStarMgr : Single<AStarMgr>
{
    public int gridX;//X格子数
    public int gridZ;//Z格子数

    public Cell upCell;//上一个格子

    public Cell endCell;//结束格子

    public List<Cell> openList = new List<Cell>();//打开列表（用来存放已经找过的位置）
    public List<Cell> closeList = new List<Cell>();//关闭列表（用来存放最短的路径）

    bool isCheckCanDestroy;//是否检测可摧毁物体

    /// <summary>
    /// 寻找最短路径
    /// </summary>
    /// <param name="startPos"></param>
    /// <param name="endPos"></param>
    /// <returns></returns>
    public List<Cell> FindShortestPath(Cell startCell, Cell endCell)
    {
        isCheckCanDestroy = false;
        //第一轮：正常路径计算,不考虑障碍物
        List<Cell> path = FindPathWithCanDestroy(startCell, endCell);

        // 找到路径则直接返回
        if (path != null) return path;


        isCheckCanDestroy = true;
        //第二轮：考虑障碍物
        path = FindPathWithCanDestroy(startCell, endCell);

        return path;

    }
    private List<Cell> FindPathWithCanDestroy(Cell startCell, Cell endCell)
    {
        openList.Clear();
        closeList.Clear();

        upCell = startCell;
        this.endCell = endCell;

        upCell.cellFather = null;
        upCell.g = 0;
        upCell.h = Mathf.Abs(endCell.X - upCell.X) + Mathf.Abs(endCell.Z - upCell.Z);
        upCell.f = upCell.g + upCell.h;

        gridX = LevelMgr.Instance().levelInfo.gridX;
        gridZ = LevelMgr.Instance().levelInfo.gridZ;

        closeList.Add(upCell);
        do
        {
            //左
            FindLeftUpRightDown(new CellVector(upCell.X - 1, 0, upCell.Z));
            //上
            FindLeftUpRightDown(new CellVector(upCell.X, 0, upCell.Z + 1));
            //右
            FindLeftUpRightDown(new CellVector(upCell.X + 1, 0, upCell.Z));
            //下
            FindLeftUpRightDown(new CellVector(upCell.X, 0, upCell.Z - 1));

            if (openList.Count <= 0)
                return null;

            //打开列表进行排序，找到最小的f的那个点
            openList.Sort(OpenListSort);
            //把最小的点加入关闭列表中
            closeList.Add(openList[0]);

            //上一个格子 = 打开列表中的第一个格子，也就是最小f的那个点
            upCell = openList[0];
            //并且从开始列表中移除
            openList.RemoveAt(0);
        }
        while (upCell.cellPos != endCell.cellPos);

        //创建格子列表，把结束格子放入列表
        List<Cell> cellList = new List<Cell>() { upCell };

        //当上一个格子的父亲不是空
        while (upCell.cellFather != null)
        {
            //列表就添加它的父亲，并且把它设置成它的父亲
            cellList.Add(upCell.cellFather);

            upCell = upCell.cellFather;
        }

        //列表反转
        cellList.Reverse();

        return cellList;
    }


    /// <summary>
    /// 打开列表的自定义规则排序
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    private int OpenListSort(Cell a, Cell b)
    {
        if (a.f != b.f)
            return a.f.CompareTo(b.f);
        return a.h.CompareTo(b.h);
    }

    /// <summary>
    /// 找到上下左右格子，并且设置好寻路消耗
    /// </summary>
    /// <param name="cellPos"></param>
    public void FindLeftUpRightDown(CellVector cellPos)
    {
        if (cellPos.x < 0 || cellPos.x > gridX || cellPos.z < 0 || cellPos.z > gridZ)
            return;

        //根据上下左右位置得到对应格子
        Cell cell = LevelMgr.Instance().GetCellByVector(cellPos);

        if(cell == null)
            return;


        if (closeList.Contains(cell))
            return;

        //判断格子是否可以行走
        if ((!cell.IsCanWalk() || cell.IsPreviewWall) && (cell.X != endCell.X || cell.Z != endCell.Z))
        {
            //检测到有血量的障碍物
            if (isCheckCanDestroy && ((cell.previewWall != null && cell.previewWall.CurrentHp > 0) || (cell.wallList.Count > 0 && cell.wallList[0].hp > 0)))
            {
                // 障碍物格子被标记为阻挡
                cell.isBlockedByWall = true;

                // 如果它没有被加入openList，加入它；否则仅在路径更短时更新
                if (!openList.Contains(cell))
                {
                    openList.Add(cell);
                    cell.FindPathExpand(upCell, endCell);
                }
                else
                {
                    int newg = upCell.g + Mathf.Abs(upCell.X - cell.X) + Mathf.Abs(upCell.Z - cell.Z);
                    if (newg < cell.g)
                    {
                        cell.g = newg;
                        cell.cellFather = upCell;
                        cell.f = cell.g + cell.h;
                    }
                }
            }
            return;
        }

        if (!openList.Contains(cell))
        {
            //打开列表添加上下左右格子，并初始化寻路消耗
            openList.Add(cell);
            cell.FindPathExpand(upCell, endCell);
        }
        else
        {
            // 已在openList中时，仅当新路径g值更短才更新父节点与消耗
            int newg = upCell.g + Mathf.Abs(upCell.X - cell.X) + Mathf.Abs(upCell.Z - cell.Z);
            if (newg < cell.g)
            {
                cell.g = newg;
                cell.cellFather = upCell;
                cell.f = cell.g + cell.h;
            }
        }

    }
}

