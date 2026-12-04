using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class LevelMgr : Single<LevelMgr>
{

    Transform cameraTran;

    public LevelInfo levelInfo;//关卡数据
    public int levelId;//关卡索引

    public Transform levelParent;//关卡父物体
    public Transform cellParent;//格子父物体
    public Transform wallParent;//墙父物体
    public Transform decorationParent;//装饰物父物体
    public Transform heroParent;//英雄父物体

    public Dictionary<string, Cell> cellDict = new Dictionary<string, Cell>();//格子列表
    public List<Wall> wallList = new List<Wall>();//墙列表
    public List<AtkWall> heroList = new List<AtkWall>();//英雄列表

    public List<CellVector> startPosList = new List<CellVector>();//开始位置
    public CellVector endPos;//结尾位置
    public CellVector playerPos;//玩家位置


    List<RectTransform> monsterGeneratorTip = new List<RectTransform>();//怪物生成提示


    public GamePanel gamePanel;

    public bool gameing;//加载完毕开始中

    public List<Cell> monsterPath = new List<Cell>();//怪物最短路径

    private int currentMonsterNum;//怪物当前数量

    private float hp;
    private float money;
    private float mp;
    private float maxMp;
    int gameTime = 1000;//游戏时间

    E_UITab currentTab = E_UITab.AtkWall;//当前页签

    public int CurrentMonsterNum => currentMonsterNum;

    public float Hp => hp;
    public float Money => money;
    public float Mp => mp;
    public int GameTime => gameTime;

    public E_UITab CurrentTab { get { return currentTab; } set { currentTab = value; } }



    //Video过场视频对象
    protected interlude o;


    public void InitInfo()
    {
        cellDict.Clear();
        wallList.Clear();
        heroList.Clear();


        this.hp = 0;
        this.money = 0;
        this.mp = 0;
        this.maxMp = 0;

        startPosList = levelInfo.startPosList;
        endPos = levelInfo.endPos;
        playerPos = levelInfo.playerBeginPos;

        TipObjectMgr.Instance().ClearOutlineMaterial();
        ElementMgr.Instance().Clear();
        FetterMgr.Instance().ResetAllFetters();
    }

    /// <summary>
    /// 开始关卡
    /// </summary>
    /// <param name="levelIndex">哪个关卡</param>
    public void StartLevel(int id)
    {
        this.o = ResMgr.Instance().LoadRes<GameObject>(Consts.Res_UI_Other + "interlude").GetComponent<interlude>();



        levelInfo = DataMgr.Instance().GetLevelInfo(id);
        this.levelId = id;
        InitInfo();

        cameraTran = SceneMgr.Instance().GetActiveScene().GetRootGameObjects().FirstOrDefault(x => x.name == "Main Camera").transform;
        Vector3 pos = new Vector3();
        pos.x = levelInfo.cameraPosX;
        pos.y = levelInfo.cameraPosY;
        pos.z = levelInfo.cameraPosZ;
        cameraTran.position = pos;

        UIMgr.Instance().ShowPanel<GamePanel>("GamePanel", E_CanvasLayer.mid, (panel) =>
        {
            gamePanel = panel;

            ChangeHp(levelInfo.startHp);
            ChangeMoney(levelInfo.startMoney);
            ChangeMaxMp(levelInfo.startMp);
            ChangeMp(levelInfo.startMp);
        });

        ShowSceneContent();
    }

    public void EndLevel()
    {
        PoolMgr.Instance().ClearAll();
        UIMgr.Instance().HidePanel("GamePanel");
        gameing = false;
        MonoMgr.Instance().DestroyObj(MonsterGenerator.Instance().gameObject);

        foreach (var item in monsterGeneratorTip)
        {
            MonoMgr.Instance().DestroyObj(item.gameObject);
        }
        monsterGeneratorTip.Clear();
    }

    public void ChangeHp(float hp)
    {
        this.hp += hp;
        gamePanel.ChangeHp(this.hp);
    }

    public void ChangeMoney(float money)
    {
        this.money += money;
        gamePanel.ChangeMoneyNum(this.money);
    }
    public void ChangeMp(float mp)
    {
        this.mp += mp;
        this.mp = Mathf.Clamp(this.mp, 0, maxMp);
        gamePanel.ChangeMp(this.mp);
    }
    public void ChangeMaxMp(float maxMp)
    {
        this.maxMp += maxMp;
    }

    public void ChangeGameTime(int time)
    {
        gameTime += time;
        //一天时间
        if (gameTime >= 24000)
            gameTime = 0;
    }

    public void ChangeMonsterNum(int addOrRemove)
    {
        this.currentMonsterNum += addOrRemove;
        gamePanel.ChangeMonsterNumShow(this.currentMonsterNum);
    }

    /// <summary>
    /// 显示场景内容
    /// </summary>
    /// <param name="levelInfo">场景数据</param>
    public void ShowSceneContent()
    {
        if (levelParent == null)
            levelParent = new GameObject("LevelParent").transform;
        if (cellParent == null)
        {
            cellParent = new GameObject("CellParent").transform;
            cellParent.transform.SetParent(levelParent);
        }
        if (wallParent == null)
        {
            wallParent = new GameObject("WallParent").transform;
            wallParent.transform.SetParent(levelParent);
        }
        if (heroParent == null)
        {
            heroParent = new GameObject("HeroParent").transform;
            heroParent.transform.SetParent(levelParent);
        }


        //从关卡中得到格子列表
        List<CellInfo> cellInfoList = DataMgr.Instance().GetAllCellInfo(levelId);

        //判断格子列表是否为空并且有没有数据
        if (cellInfoList == null && cellInfoList.Count <= 0)
            Debug.LogError("当前场景并没有格子等数据");



        //遍历每一个格子，进行对象的创建
        for (int i = 0; i < cellInfoList.Count; i++)
        {

            int index = i;//用来处理闭包
            // 加载场景对象
            ResMgr.Instance().LoadResAsync<GameObject>(cellInfoList[i].resPath, (cellObj) =>
            {
                #region 格子对象
                //添加该对象Cell脚本
                Cell cellComp = cellObj.AddComponent<Cell>();
                //进行初始化
                cellComp.InitInfo(cellInfoList[index], cellParent);
                //将脚本添加到列表中
                string xz = cellComp.cellPos.x.ToString() + "-" + cellComp.cellPos.z.ToString();
                if (!cellDict.ContainsKey(xz))
                    cellDict.Add(xz, cellComp);

                #endregion

                if (index >= cellInfoList.Count - 1)
                {
                    SpawnWall();
                    gameing = true;




                    if (o != null)
                        o.Hide();


                    //当gameing才开始生成
                    List<CellVector> spawnPosList = MonsterGenerator.Instance().spawnPosList;
                    for (int i = 0; i < spawnPosList.Count; i++)
                    {
                        int index = i;
                        ResMgr.Instance().LoadResAsync<GameObject>(Consts.Res_UI_Other + "MonsterGeneratorTip", (tip) =>
                        {
                            tip.transform.SetParent(UIMgr.Instance().top, false);
                            monsterGeneratorTip.Add(tip.GetComponent<RectTransform>());
                            MonsterGeneratorTip tipComp = monsterGeneratorTip[index].AddComponent<MonsterGeneratorTip>();

                            tipComp.InitInfo(index +1,spawnPosList.Count);

                        });
                    }
                }
            });
        }



        #region 开始和结尾格子位置对象

        for (int i = 0; i < startPosList.Count; i++)
        {
            int index = i;
            ResMgr.Instance().LoadResAsync<GameObject>(Consts.Res_Plane + "末地传送门", (startCellObj) =>
            {
                Cell cell = GetCellByVector(startPosList[index]);
                cell.gameObject.SetActive(false);
                startCellObj.transform.position = startPosList[index].GetVector3();
                Cell startCell = startCellObj.AddComponent<Cell>();
                startCell.isUpdateActiveArea = cell.isUpdateActiveArea;
                MCAtmosphereMgr.ApplyToHierarchy(startCellObj);
            });
        }

        ResMgr.Instance().LoadResAsync<GameObject>(Consts.Res_Plane + "信标", (endCellObj) =>
        {
            endCellObj.transform.position = new Vector3(endPos.x, 1, endPos.z);
        });

        #endregion




        #region 玩家位置对象
        //if(playerPos!= null)
        //{
        //    ResMgr.Instance().LoadResAsync<GameObject>(Consts.Res_Hero + "史蒂夫", (playerObj) =>
        //    {
        //        playerObj.transform.position = new Vector3(playerPos.x, 1, playerPos.z);
        //        playerObj.AddComponent<Player>();
        //    });
        //}
        #endregion




        //羁绊的
        Rain.Instance();


    }

    void SpawnWall()
    {
        #region 墙对象

        //拿到格子对象的墙
        List<WallInfo> wallInfoList = DataMgr.Instance().GetAllWallInfo(levelId);
        //如果该格子有墙，就生成墙，并且将脚本添加到列表中
        if (wallInfoList != null && wallInfoList.Count > 0)
        {
            for (int j = 0; j < wallInfoList.Count; j++)
            {
                GameObject wall = SpawnMgr.Instance().SpawnWall(GetCellByVector(wallInfoList[j].pos), wallInfoList[j], wallParent);
                Wall wallComp = wall.GetComponent<Wall>();
                if (wallComp != null)
                    wallList.Add(wallComp);

                wallComp.Cell.SetStartIsCanPutAtkWall();
            }
        }
        #endregion
    }

    /// <summary>
    /// 根据位置得到格子
    /// </summary>
    /// <param name="cellPos"></param>
    /// <returns></returns>
    public Cell GetCellByVector(CellVector cellPos)
    {
        for (int i = 0; i < levelInfo.gridX; i++)
        {
            if (i == cellPos.x)
            {
                for (int j = 0; j < levelInfo.gridZ; j++)
                {
                    if (j == cellPos.z)
                    {
                        return cellDict[i.ToString() + "-" + j.ToString()];
                    }

                }
            }

        }
        return null;
    }
    /// <summary>
    /// 根据鼠标位置得到对应格子
    /// </summary>
    /// <returns></returns>
    public Cell GetCellByMousePos()
    {
        RaycastHit hit;

        Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(mouseRay, out hit, 1000, 1 << LayerMask.NameToLayer("Cell")))
        {
            return hit.collider.GetComponent<Cell>();
        }

        return null;
    }

    public Wall GetWallByVector(int x,int y, int z)
    {
        CellVector c = new CellVector(x,y,z);
        for (int i = 0; i < wallList.Count; i++)
        {
            if (wallList[i].pos == c)
            {
                return wallList[i];
            }
        }
        return null;
    }

    public List<Cell> GetAllActiveArea()
    {
        List<Cell> cellList = new List<Cell>();

        for (int i = 0; i < levelInfo.gridX; i++)
        {
            for (int j = 0; j < levelInfo.gridZ; j++)
            {
                Cell cell = cellDict[i.ToString() + "-" + j.ToString()];
                if(cell.isUpdateActiveArea)
                    cellList.Add(cell);
            }
        }
        return cellList;
    }


    /// <summary>
    /// 得到最短路径，同时判断是否有路径
    /// </summary>
    /// <returns></returns>
    public List<List<Cell>> GetShortesPath()
    {
        List< List < Cell >> list = new List<List < Cell >>();
        for (int i = 0; i < startPosList.Count; i++)
        {
            List<Cell> cellList = AStarMgr.Instance().FindShortestPath(GetCellByVector(startPosList[i]), GetCellByVector(endPos));
            if (!list.Contains(cellList))
            {
                list.Add(cellList);
            }
        }
        return list;
    }
    /// <summary>
    /// 得到最短路径，同时判断是否有路径
    /// </summary>
    /// <returns></returns>
    public List<Cell> GetShortesPath(Cell startPosCell)
    {
        return AStarMgr.Instance().FindShortestPath(startPosCell, GetCellByVector(endPos));
    }
    public List<Cell> GetShortesPath(Cell startPosCell,CellVector endPos)
    {
        return AStarMgr.Instance().FindShortestPath(startPosCell, GetCellByVector(endPos));
    }
}