using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.TextCore.Text;

public class SpawnMgr : Single<SpawnMgr>
{

    /// <summary>
    /// 生成对象
    /// </summary>
    /// <param name="resPath">路径</param>
    /// <returns></returns>
    public GameObject SpawnGameObject(string resPath)
    {
        return ResMgr.Instance().LoadRes<GameObject>(resPath);
    }


    /// <summary>
    /// 生成墙
    /// </summary>
    /// <param name="cell">格子</param>
    public GameObject SpawnWall(Cell cell, WallInfo wallInfo,Transform wallParent)
    {
        GameObject wallObj = Wall(cell, Quaternion.identity, wallInfo,wallInfo.resPath, wallParent,true);
        return wallObj;
    }
    /// <summary>
    /// 生成墙
    /// </summary>
    /// <param name="cell">格子</param>
    public GameObject UpdateWall(Cell cell, WallInfo wallInfo,string resPath, Transform wallParent,AtkWall atkWall)
    {
        GameObject wallObj = Wall(cell, Quaternion.identity, wallInfo, resPath, wallParent, true);
        AtkWall a = wallObj.GetComponent<AtkWall>();

        a.Id = atkWall.Id;
        a.currentLv = atkWall.currentLv - 1;

        a.CurrentAtk = atkWall.CurrentAtk;
        a.CurrentAtkSpeed = atkWall.CurrentAtkSpeed;
        a.AtkRadius = atkWall.AtkRadius;
        a.AtkType = atkWall.AtkType;
        
        //需要对游戏面板中的当前激活脚本设置成a，才可正确对这个脚本赋值
        UIMgr.Instance().GetPanel<GamePanel>("GamePanel").selectCharactComp = a;
        if (atkWall.IsHasElement())
            a.AddElement(atkWall.GetElementStats()[0],false);
        a.PrepareRuntimeStateTransfer(atkWall);
        return wallObj;
    }
    /// <summary>
    /// 生成墙
    /// </summary>
    /// <param name="cell">格子</param>
    public GameObject SpawnWall(Cell cell, Quaternion rotation, WallInfo wallInfo, Transform wallParent, bool isBelongWall = true)
    {
        GameObject wallObj = Wall(cell, rotation, wallInfo, wallInfo.resPath, wallParent, isBelongWall);

        if (wallObj != null && !wallObj.GetComponent<SmoothNormals>())
            wallObj.AddComponent<SmoothNormals>();

        return wallObj;
    }

    GameObject Wall(Cell cell, Quaternion rotation, WallInfo wallInfo,string resPath, Transform wallParent, bool isBelongWall)
    {
        GameObject wallObj = SpawnGameObject(resPath);
        wallObj.name = resPath.Substring(resPath.LastIndexOf('/') + 1);

        //添加墙脚本
        Wall wallComp = wallObj.AddComponent<Wall>();
        //初始化墙
        wallComp.InitInfo(cell, rotation, wallInfo, wallParent);
        MCAtmosphereMgr.ApplyToHierarchy(wallObj);

        //如果在游戏加载完毕中
        if (LevelMgr.Instance().gameing)
        {
            WallFunction(wallObj, cell);

            WallAtkWall(wallObj);

            WallTrap(wallObj);
        }



        if (isBelongWall)
        {
            
            //往格子放置墙
            if (cell.PutWall(wallObj))
                return wallObj;
            
        }
        return null;

    }

    public void WallFunction(GameObject wallObj,Cell cell)
    {

        FunctionItems funItem = wallObj.GetComponent<FunctionItems>();
        if (funItem != null)
        {
            funItem.enabled = true;
            funItem.GetWallComp();
        }

        if(funItem is TowerSlot)
        {
            TowerSlot towerSlot = funItem as TowerSlot;
            towerSlot.Put(cell);
        }
    }

    public void WallAtkWall(GameObject wallObj)
    {

        AtkWall atkWall = wallObj.GetComponent<AtkWall>();
        if (atkWall != null)
        {
            atkWall.enabled = true;
            atkWall.GetWallComp();
        }
    }

    public void WallTrap(GameObject wallObj)
    {
        Trap trap = wallObj.GetComponent<Trap>();
        if(trap != null)
        {
            trap.enabled = true;
            trap.GetWallComp();
        }
    }
    /// <summary>
    /// 生成怪物
    /// </summary>
    /// <param name="cellPos"></param>
    /// <param name="monsterInfo"></param>
    public void SpawnMonster(int entrance,List<Cell> cellList ,string resPath,UnityAction<GameObject> callBack = null)
    {
        //生成怪物对象
        PoolMgr.Instance().OnEnter(resPath, (monsterObj) =>
        {
            //添加怪物脚本
            Monster monsterComp = monsterObj.GetComponent<Monster>();
            if (monsterComp == null)
                monsterComp = monsterObj.AddComponent<Monster>();

            monsterComp.newCellList = cellList;
            monsterComp.SetEntrance(entrance);
            monsterComp.InitInfo();

            MonsterMgr.Instance().AddMonster(monsterComp);

            //返回该怪物对象
            callBack?.Invoke(monsterObj);
        });

    }

}
