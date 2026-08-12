using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class Cell : MonoBehaviour
{
    //寻路算法所用
    public int f;
    public int g;
    public int h;

    public Cell cellFather;//格子父物体
    //

    //位置相关
    private int x;
    private int y;
    private int z;
    public CellVector cellPos;

    //Info数据
    CellInfo cellInfo;

    E_CellEffectType cellEffectType = E_CellEffectType.Null;//格子效果类型

    //是否在活动区域
    public bool isUpdateActiveArea;
    //是否能放置
    public bool isCanPut = true;
    //是否能放置攻击塔
    public bool isCanPutAtkWall;

    public List<Wall> wallList = new List<Wall>();//格子的墙
    public bool isBlockedByWall;//格子是否被标记为阻挡

    public List<Monster> monsterList = new List<Monster>();//格子的怪物

    //阻挡物     Resist resist;
    public int X
    {
        get { return x; }
    }
    public int Y
    {
        get { return y; }
    }
    public int Z
    {
        get { return z; }
    }

    public CellInfo CellInfo
    {
        get { return cellInfo; }
        set { cellInfo = value; }
    }
    public E_CellEffectType E_CellEffectType { get { return cellEffectType; } }
    //该格子是否是在预览墙的状态下
    public bool IsPreviewWall{ get; set; }
    public PreviewObj previewWall;

    /// <summary>
    /// 初始化格子位置
    /// </summary>
    /// <param name="parent">格子父物体</param>
    public void InitInfo(CellInfo cellInfo, Transform parent)
    {
        this.cellInfo = cellInfo;
        this.x = cellInfo.x;
        this.y = cellInfo.y;
        this.z = cellInfo.z;
        this.cellPos = cellInfo.cellPos;
        this.isUpdateActiveArea = cellInfo.isUpdateActiveArea;
        //格子名字
        this.gameObject.name = cellPos.x + "," + cellPos.z + "Cell";
        //格子父物体
        this.transform.SetParent(parent, false);
        //格子位置
        this.transform.position = new Vector3(x, y, z);
        //得到碰撞体，如果没有碰撞体，就给它创建一个
        BoxCollider boxColl = this.transform.GetComponent<BoxCollider>();
        if (boxColl == null)
            this.gameObject.AddComponent<BoxCollider>();
        //层级
        this.gameObject.layer = LayerMask.NameToLayer("Cell");
    }
    public void SetStartIsCanPutAtkWall()
    {
        if (wallList.Count == 1 && !wallList[0].isCanDestroy)
            isCanPutAtkWall = true;
        else
            isCanPutAtkWall = false;
    }

    /// <summary>
    /// 寻路消耗
    /// </summary>
    /// <param name="fatherCell">父亲格子，就是上一个格子</param>
    /// <param name="endCell">结束格子</param>
    public void FindPathExpand(Cell fatherCell, Cell endCell)
    {
        this.cellFather = fatherCell;

        //我的g = 我的g（父亲的位置-我的位置） + 父亲的g
        g = Mathf.Abs(fatherCell.X - X) + Mathf.Abs(fatherCell.Z - Z) + fatherCell.g;
        h = Mathf.Abs(endCell.X - X) + Mathf.Abs(endCell.Z - Z);

        f = g + h;
    }

    /// <summary>
    /// 是否可以放置
    /// </summary>
    /// <returns></returns>
    public bool IsCanPut()
    {
        if(!isUpdateActiveArea)
            return false;

        if (isCanPut && monsterList.Count <= 0)
            return true;
        return false;
    }
    /// <summary>
    /// 判断格子是否可以行走
    /// </summary>
    /// <returns></returns>
    public bool IsCanWalk()
    {
        if (!isUpdateActiveArea)
            return false;

        if (wallList.Count <= 0|| (wallList[0].isCanDestroy && wallList[0].hp <=0))
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// 设置格子效果类型
    /// </summary>
    public void SetCellEffectType(E_CellEffectType cellEffectType)
    {
        this.cellEffectType = cellEffectType;
    }

    /// <summary>
    /// 放置墙
    /// </summary>
    /// <param name="obj">建筑物对象</param>
    public bool PutWall(GameObject obj)
    {
        Wall wallComp = obj.GetComponent<Wall>();

        if (!wallComp.isCanDestroy && (wallComp.y == 1 || wallComp.y == 2))
            isCanPut = false;


        for (int i = 0; i < wallList.Count; i++)
        {
            if (wallList[i].y == wallComp.y)
            {
                //如果这个是可以销毁的，就销毁它放置
                if (wallList[i].isCanDestroy)
                {
                    RemoveWall(wallList[i].pos);
                    break;
                }
                Destroy(obj);
                return false;
            }
        }

        //到这里才是放置成功
        wallList.Add(obj.GetComponent<Wall>());
        return true;
    }


    public void RemoveWall(CellVector cellVector,bool isDestroyObj = true)
    {
        for (int i = 0; i < wallList.Count; i++)
        {
            if (wallList[i].pos == cellVector)
            {
                if(isDestroyObj)
                    Destroy(wallList[i].gameObject);

                wallList.RemoveAt(i);
                if (wallList.Count <= 0)
                {
                    isCanPut = true;
                    isCanPutAtkWall = false;
                }
                return;
            }  
        }

    }

    /// <summary>
    /// 移除建筑物
    /// </summary>
    public void RemoveAllWall()
    {
        for (int i = 0; i < wallList.Count; i++)
        {
            Destroy(wallList[i].gameObject);
        }
        wallList.Clear();
        isCanPut = true;
    }

    public void AddMonster(Monster monster)
    {
        if(!monsterList.Contains(monster))
            monsterList.Add(monster);
    }
    public void RemoveMonster(Monster monster)
    {
        if (monsterList.Contains(monster))
            monsterList.Remove(monster);
    }
    //如果格子类型是 怪物走在上面的会受伤的话 那么就创建一个协程 进行多少秒一次的 伤害，然后在Update里判断如果怪物列表中数量大于0 那么就执行这个协程
    //协程中需要对怪物列表中的每一个怪物进行伤害，就是扣血
}
