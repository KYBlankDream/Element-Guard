using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelInfo
{
    public string levelName;//关卡名字

    public string levelSpriteResName;//关卡图片资源名字

    public int id;//ID

    #region 摄像机位置和旋转
    public float cameraPosX;
    public float cameraPosY;
    public float cameraPosZ;

    public float cameraRotateX;
    public float cameraRotateY;
    public float cameraRotateZ;
    #endregion

    public int gridX;
    public int gridZ;

    public List<CellVector> startPosList = new List<CellVector>();//开始格子
    public CellVector endPos;//结尾格子
    public CellVector playerBeginPos;//玩家初始位置

    public int startHp;//初始血量
    public int startMoney;//初始金钱
    public int startMp;//初始蓝量

    public LevelInfo()
    {

    }

    public LevelInfo(string levelName, string levelSpriteResName, int id, int gridX, int gridZ,int hp, int money, int startMp)
    {
        this.levelName = levelName;
        this.levelSpriteResName = levelSpriteResName;
        this.id = id;
        this.gridX = gridX;
        this.gridZ = gridZ;
        this.startHp = hp;
        this.startMoney = money;
        this.startMp = startMp;
    }
    public void SetCameraPosAndRotate(Transform tran)
    {
        cameraPosX = tran.position.x;
        cameraPosY = tran.position.y;
        cameraPosZ = tran.position.z;

        cameraRotateX = tran.rotation.eulerAngles.x;
        cameraRotateY = tran.rotation.eulerAngles.y;
        cameraRotateZ = tran.rotation.eulerAngles.z;
    }
    public void SetName(string name,string levelSpriteResName)
    {
        this.levelName = name;
        this.levelSpriteResName = levelSpriteResName;
    }
    public void SetStartEndPos(List<Cell> startCellList,Cell endCell)
    {
        if(startCellList == null || endCell == null)
            return;
        List<CellVector> cellList = new List<CellVector>();
        for (int i = 0; i < startCellList.Count; i++)
        {
            cellList.Add(startCellList[i].cellPos);
        }
        this.startPosList = cellList;
        this.endPos = endCell.cellPos;
    }
    public void SetPlayerBeginPos(Cell playerBeginPos)
    {
        if (playerBeginPos == null)
            return;
        this.playerBeginPos = playerBeginPos.cellPos;
    }
    public void SetGridXZ(int gridX,int gridZ)
    {
        this.gridX = gridX;
        this.gridZ = gridZ;
    }

    public void SetHp(int hp)
    {
        this.startHp = hp;
    }
    public void SetMoney(int money)
    {
        this.startMoney = money;
    }
    public void SetMp(int mp) 
    { 
        this.startMp = mp;
    }
}
