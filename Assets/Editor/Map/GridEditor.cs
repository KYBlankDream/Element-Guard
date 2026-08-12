using Codice.CM.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.TerrainTools;
using UnityEngine;

public class GridEditor : EditorWindow
{
    static GridEditor win;
    Vector2 ve;

    Transform cameraTran;
    Vector3 cameraPos;
    Vector3 cameraRotate;
    bool cameraMove;

    int levelId = 1;//关卡id
    int beforeLevelId;//之前关卡Id
    string levelName;//关卡名字
    string levelSpriteResName;//关卡图片名字
    LevelInfo levelInfo;//关卡数据

    int startHp;//初始血量
    int startMoney;//初始金钱
    int startMp;//初始蓝量

    Transform nullCellParent;//空格子父物体
    Transform cellParent;//格子父物体
    Transform wallParent;//墙父物体

    int startCellNum = 1;//开始格子数量
    public List<Cell> startCellList = new List<Cell>();//开始格子
    public Cell endCell;//结束格子
    public Cell playerBeginCell;//玩家初始格子

    GameObject startObj;//开始格子对象
    GameObject endObj;//结尾格子对象

    GameObject cellObj;
    int cellY;//格子的Y

    public int gridSizeX;
    public int gridSizeZ;

    public bool isStartRemove;//是否开启移除

    bool isOnMouseOrOnMouseClick;//持续还是单击

    public bool isCellActiveCheck;//是否激活格子检测
    public bool isWallActiveCheck;//是否激活墙检测

    public GameObject cellObjField;//要创建的格子对象
    public GameObject wallObjField;//要创建的墙对象


    public Dictionary<string, GameObject> nullCellObjDict = new Dictionary<string, GameObject>();//空格子对象列表，用来存储空格子对象
    public Dictionary<string, GameObject> cellObjDict = new Dictionary<string, GameObject>();//格子对象列表，用来存储格子对象
    public List<GameObject> wallObjList = new List<GameObject>();//墙对象列表，用来存储墙对象

    public List<WallInfo> wallInfoList = new List<WallInfo>();//墙数据列表
    public List<CellInfo> cellInfoList = new List<CellInfo>();//格子数据列表

    E_CellEffectType cellEffectType;//格子效果类型

    NullCell nowMouseNullCell;//当前鼠标下的空格子
    Cell nowMouseCell;//当前鼠标下的格子
    Wall nowMouseWall;//当前鼠标下的墙

    string objFieldResPath;//要放置的格子的资源路径
    bool isUpdateActiveArea;//格子是否在活动区域

    bool isOpenWallY = true;//是否打开自动设置墙Y
    float wallY = 1;//墙的Y
    bool isCanDestroy;//墙是否可以被破坏
    GameObject[] currentSceneActiveObjs;//当前场景中激活的物体

    //用于范围创建墙
    Vector3 radiusPos1;//范围位置1
    Vector3 radiusPos2;//范围位置2

    GameObject previewObj;//预览对象
    bool isHasPreview;//是否有预览


    List<int> listener = new List<int>();//1表示按下，2表示长按，用于控制只添加一次事件监听

    [MenuItem("编辑器拓展/关卡编辑")]
    public static void Create()
    {
        win = EditorWindow.GetWindow<GridEditor>();
        win.Show();
    }

    private void OnEnable()
    {
        Transform objParent;
        if (GameObject.Find("Grid") != null)
        {
            objParent = GameObject.Find("Grid").transform;
            nullCellParent = objParent.Find("AllNullCell").transform;
            cellParent = objParent.Find("AllCell").transform;
            wallParent = objParent.Find("AllWall").transform;
        }
        else
        {
            //父物体的创建
            objParent = new GameObject("Grid").transform;
            nullCellParent = new GameObject("AllNullCell").transform;
            cellParent = new GameObject("AllCell").transform;
            wallParent = new GameObject("AllWall").transform;
        }
        nullCellParent.SetParent(objParent.transform, false);
        cellParent.SetParent(objParent.transform, false);
        wallParent.SetParent(objParent.transform, false);

    }

    private void OnGUI()
    {

        levelId = EditorGUILayout.IntField("当前设置关卡", levelId);
        levelName = EditorGUILayout.TextField("当前关卡名字", levelName);
        levelSpriteResName = EditorGUILayout.TextField("当前关卡的图片名字", levelSpriteResName);
        gridSizeX = EditorGUILayout.IntField("格子X大小", gridSizeX);
        gridSizeZ = EditorGUILayout.IntField("格子Z大小", gridSizeZ);
        startHp = EditorGUILayout.IntField("初始血量", startHp);
        startMoney = EditorGUILayout.IntField("初始金钱", startMoney);
        startMp = EditorGUILayout.IntField("初始蓝量", startMp);

        //关卡的变换
        if (beforeLevelId != levelId)
        {
            beforeLevelId = levelId;

            //重新得到该关卡ID的关卡数据
            levelInfo = DataMgr.Instance().GetLevelInfo(levelId);
            if (levelInfo != null)
            {
                levelName = levelInfo.levelName;
                levelSpriteResName = levelInfo.levelSpriteResName;
                gridSizeX = levelInfo.gridX;
                gridSizeZ = levelInfo.gridZ;
                startHp = levelInfo.startHp;
                startMoney = levelInfo.startMoney;
                startMp = levelInfo.startMp;

                cameraTran = GameObject.Find("Main Camera").transform;
                cameraPos = new Vector3(levelInfo.cameraPosX, levelInfo.cameraPosY, levelInfo.cameraPosZ);
                cameraRotate = new Vector3(levelInfo.cameraRotateX, levelInfo.cameraRotateY, levelInfo.cameraRotateZ);

            }
        }



        if (GUILayout.Button("创建关卡"))
            DataMgr.Instance().CreateLevelData(levelId, levelName, levelSpriteResName, gridSizeX, gridSizeZ, startHp, startMoney,startMp);
        GUILayout.Space(10);

        

        cameraPos = EditorGUILayout.Vector3Field("摄像机位置", cameraPos);
        cameraRotate = EditorGUILayout.Vector3Field("摄像机旋转", cameraRotate);
        cameraTran.position = cameraPos;
        cameraTran.eulerAngles = cameraRotate;

        if (GUILayout.Button("保存摄像机位置"))
        {
            if (EditorUtility.DisplayDialogComplex("", "确定保存摄像机位置？", "确定", "取消", "取消") == 0)
                SaveCameraPos();
        }

        if (GUILayout.Button("恢复默认摄像机位置"))
        {
            cameraPos = new Vector3(levelInfo.cameraPosX,levelInfo.cameraPosY,levelInfo.cameraPosZ);
            cameraRotate = new Vector3(60, 0, 0);
            cameraTran.position = cameraPos;
            cameraTran.eulerAngles = cameraRotate;
        }
        cameraMove = EditorGUILayout.Toggle("是否摄像机自由移动", cameraMove);






        ve = EditorGUILayout.BeginScrollView(ve, false, true, GUILayout.Width(Screen.width));



        GUILayout.Space(10);
        //打开关卡
        if (GUILayout.Button("打开关卡网格"))
            OpenLevel();
        EditorGUILayout.BeginHorizontal();
        //保存关卡更改设置
        if (GUILayout.Button("保存关卡设置"))
        {
            if (EditorUtility.DisplayDialogComplex("", "确定保存该关卡信息？", "确定", "取消", "取消") == 0)
                SaveLevelData();
        }
        if (GUILayout.Button("保存格子数据"))
        {
            if (EditorUtility.DisplayDialogComplex("", "确定保存格子数据？", "确定", "取消", "取消") == 0)
                SaveCellData();
        }
        EditorGUILayout.EndHorizontal();
        //关闭关卡更改设置
        if (GUILayout.Button("关闭关卡网格"))
            CloseLevel();
        GUILayout.Space(10);

        if (GUILayout.Button("覆盖关卡网格"))
            CoverLevelCell();
        GUILayout.Space(10);
        if (GUILayout.Button("删除该关卡"))
        {
            if (EditorUtility.DisplayDialogComplex("", "确定删除该关卡？", "确定", "取消", "取消") == 0)
                RemoveLevel();
        }




        GUILayout.Space(10);
        isStartRemove = EditorGUILayout.Toggle("开启移除", isStartRemove);


        GUILayout.Space(20);
        isOnMouseOrOnMouseClick = EditorGUILayout.Toggle("是否长按还是单击-true长按", isOnMouseOrOnMouseClick);
        if(!isOnMouseOrOnMouseClick)
        {
            //如果事件中心没有这个事件
            if (!listener.Contains(1))
            {
                listener.Add(1);
                listener.Remove(2);
                EventEnterMgr.Instance().AddListener<E_InputName>("键盘某键按下", OnMouseDown);

                EventEnterMgr.Instance().RemoveListener<E_InputName>("键盘某键长按", OnMouseDown);
            }
        }
        else
        {
            //如果事件中心没有这个事件
            if (!listener.Contains(2))
            {
                listener.Add(2);
                listener.Remove(1);
                EventEnterMgr.Instance().AddListener<E_InputName>("键盘某键长按", OnMouseDown);

                EventEnterMgr.Instance().RemoveListener<E_InputName>("键盘某键按下", OnMouseDown);
            }
            
        }

        GUILayout.Space(20);
        isCellActiveCheck = EditorGUILayout.Toggle("打开编辑格子", isCellActiveCheck);
        if (isCellActiveCheck)
            isWallActiveCheck = false;
        cellEffectType = (E_CellEffectType)EditorGUILayout.EnumFlagsField("格子效果类型：", cellEffectType);
        cellY = EditorGUILayout.IntField("格子的Y", cellY);
        //要放置的格子对象物体
        cellObjField = EditorGUILayout.ObjectField("格子对象物体", cellObjField, typeof(object), true) as GameObject;



        //找到当前场景激活的对象
        currentSceneActiveObjs = Selection.gameObjects;
        if (currentSceneActiveObjs != null && currentSceneActiveObjs.Length >0)
        {
            Cell cells = currentSceneActiveObjs[0].GetComponent<Cell>();
            if(cells != null)
            {
                isUpdateActiveArea = EditorGUILayout.Toggle("当前激活格子是否是活动区域的：", cells.CellInfo.isUpdateActiveArea);
                for (int i = 0; i < currentSceneActiveObjs.Length; i++)
                {
                    Cell cell = currentSceneActiveObjs[i].GetComponent<Cell>();
                    if (cell != null)
                    {
                        cell.CellInfo.isUpdateActiveArea = isUpdateActiveArea;
                    }
                }
            }
        }
        foreach (var item in cellObjDict.Values)
        {
            Cell cell = item.GetComponent<Cell>();
            if(cell!= null && cell.isUpdateActiveArea)
            {
                Renderer[] rens = cell.GetComponentsInChildren<Renderer>();
                foreach (var s in rens)
                {
                    foreach (var m in s.materials)
                    {
                        m.color = Color.red;
                    }
                }
            }
        }





        GUILayout.Space(20);
        if (GUILayout.Button("打开墙数据"))
            OpenWall();
        if (GUILayout.Button("保存墙数据"))
        {
            if (EditorUtility.DisplayDialogComplex("", "确定保存该关卡墙数据？", "确定", "取消", "取消") == 0)
                SaveWallData();
        }
        if (GUILayout.Button("关闭墙数据"))
            CloseWall();


        GUILayout.Space(20);
        isWallActiveCheck = EditorGUILayout.Toggle("打开编辑墙", isWallActiveCheck);
        if (isWallActiveCheck)
            isCellActiveCheck = false;

        isOpenWallY = EditorGUILayout.Toggle("是否打开自动设置Y", isOpenWallY);
        wallY = EditorGUILayout.FloatField("墙所在Y值", wallY);

        isCanDestroy = EditorGUILayout.Toggle("墙是否可以被破坏", isCanDestroy);

        wallObjField = EditorGUILayout.ObjectField("墙对象物体", wallObjField, typeof(object), true) as GameObject;


        radiusPos1 = EditorGUILayout.Vector3Field("范围位置1", radiusPos1);
        radiusPos2 = EditorGUILayout.Vector3Field("范围位置2", radiusPos2);
        if (GUILayout.Button("覆盖墙"))
        {
            CreateRadiusWall();
        }

        if (currentSceneActiveObjs != null )
        {
            for (int i = 0; i < currentSceneActiveObjs.Length; i++)
            {
                Wall wall = currentSceneActiveObjs[i].GetComponent<Wall>();
                if (wall != null && wallInfoList.Contains(wall.wallInfo))
                {
                    WallInfo wallInfo = wallInfoList.Find(wallInfo => wallInfo == wall.wallInfo);

                    if (wallInfo != null)
                    {
                        wallInfo.isCanDestroy = EditorGUILayout.Toggle("当前激活墙是否可被摧毁：", wallInfo.isCanDestroy);
                    }
                }
            }

        }







        GUILayout.Space(20);
        //设置格子开始结束位置
        EditorGUILayout.BeginFoldoutHeaderGroup(true, "格子路径的开始结束位置");
        startCellNum = EditorGUILayout.IntField("开始位置的数量", startCellNum);
        //格子开始位置

        AddStartCellList();


        for (int i = 0; i < startCellNum; i++)
        {
            startCellList[i] = EditorGUILayout.ObjectField("格子开始位置", startCellList[i], typeof(Cell), true) as Cell;
        }

        //格子结束位置
        endCell = EditorGUILayout.ObjectField("格子结尾位置", endCell, typeof(Cell), true) as Cell;
        //玩家初始位置
        playerBeginCell = EditorGUILayout.ObjectField("玩家初始格子位置", playerBeginCell, typeof(Cell), true) as Cell;

        EditorGUILayout.EndFoldoutHeaderGroup();

        EditorGUILayout.EndScrollView();



        GUILayout.Space(20);

        if (GUILayout.Button("切换主场景"))
        {
            win.Close();
            SceneMgr.Instance().LoadSceneAsync("MainScene",
                () =>
                {
                    //加载进度条
                },
                () =>
                {
                    //加载完之后再进行怪物的生成倒计时 并展开场景
                    //在场景加载完成之后
                    LevelMgr.Instance().StartLevel(1);

                    GameMgr.Instance().InitInfo();
                });

        }

        GUILayout.Space(20);
    }

    private void Update()
    {
        SpawnPreview();
        if (cameraMove)
        {
            if (Input.GetKey(KeyCode.W))
                cameraPos += cameraTran.transform.forward * 10 * Time.deltaTime;
            if (Input.GetKey(KeyCode.A))
                cameraPos += -cameraTran.transform.right * 10 * Time.deltaTime;
            if (Input.GetKey(KeyCode.S))
                cameraPos += -cameraTran.transform.forward * 10 * Time.deltaTime;
            if (Input.GetKey(KeyCode.D))
                cameraPos += cameraTran.transform.right * 10 * Time.deltaTime;
            if (Input.GetKey(KeyCode.E))
                cameraPos += cameraTran.transform.up * 10 * Time.deltaTime;
            if (Input.GetKey(KeyCode.Q))
                cameraPos += -cameraTran.transform.up * 10 * Time.deltaTime;
            if (Input.GetKey(KeyCode.Mouse1) && Input.GetAxis("Mouse X") != 0)
                cameraRotate += Quaternion.AngleAxis(Input.GetAxis("Mouse X") * 2, Vector3.up).eulerAngles;
            if (Input.GetKey(KeyCode.Mouse1) && Input.GetAxis("Mouse Y") != 0)
                cameraRotate += Quaternion.AngleAxis(-Input.GetAxis("Mouse Y") * 2, Vector3.right).eulerAngles;
            cameraTran.position = cameraPos;
            cameraTran.eulerAngles = cameraRotate;
        }
    }

    void AddStartCellList()
    {
        if (startCellNum > startCellList.Count)
        {
           
            for (int i = 0; i < startCellNum; i++)
            {
                if (startCellList.Count < startCellNum)
                    startCellList.Add(null);
            }
        }
        else if (startCellNum < startCellList.Count)
        {
            int count = startCellList.Count - startCellNum;
            for (int i = 0; i < count; i++)
            {
                startCellList.RemoveAt(startCellList.Count - 1);
            }
        }
    }

    void CreateRadiusWall()
    {
        Cell cell;
        for (float i = radiusPos1.x; i <= radiusPos2.x; i++)
        {
            for (float j = radiusPos1.z; j <= radiusPos2.z; j++)
            {
                for (float k = radiusPos1.y; k <= radiusPos2.y; k++)
                {
                    cell = GetCellByVector(new CellVector(i, k, j));

                    SpawnWall(cell,k);
                }
            }
        }
    }

    public void OnMouseDown(E_InputName inputName)
    {
        nowMouseNullCell = GetNullCellByMousePos();
        nowMouseWall = GetWallByMousePos();
        if (nowMouseWall != null)
            nowMouseCell = GetCellByVector(nowMouseWall.pos);
        else
            nowMouseCell = GetCellByMousePos();

        switch (inputName)
        {
            case E_InputName.MouseLeft:
                //如果当前 鼠标下有空格子 并且 空格子的格子是空的 并且 要放置的对象物体 不是空的 并且 按下左键
                if (nowMouseNullCell != null && !nowMouseNullCell.IsHasCell() && isHasPreview)
                {
                    objFieldResPath = Consts.Res_Plane + cellObjField.name;//要放置的对象的资源设置

                    cellObj = ResMgr.Instance().LoadRes<GameObject>(objFieldResPath);//创建对象
                    SpawnCell(cellObj);//生成格子
                }

                //如果墙激活 并且 当前鼠标格子不是空的
                if (isHasPreview && isWallActiveCheck && (nowMouseWall != null || nowMouseCell != null))
                {
                    SpawnWall(nowMouseCell,wallY);

                }
                break;
            case E_InputName.MouseRight:

                if (isHasPreview)
                    RemovePreview();
                if (!isStartRemove)
                    return;

                //移除墙
                if (nowMouseWall != null && isWallActiveCheck)
                {
                    //这个删除数据不对，序列化里根本还没有该数据
                    //删数据
                    wallInfoList.Remove(nowMouseWall.wallInfo);
                    //删对象
                    nowMouseCell.RemoveWall(nowMouseWall.pos);
                }


                //移除格子
                RemoveCell();
                break;
        }
    }

    private void SpawnWall(Cell cell,float y)
    {
        if (wallObjField == null)
        {
            Debug.LogError("哪个方块作为墙要创建？");
            return;
        }

        //就生成墙
        GameObject wallObj = SpawnMgr.Instance().SpawnWall(cell, new WallInfo(cell.X, y, cell.Z, Consts.Res_Plane + wallObjField.name, isCanDestroy), wallParent);
        if (wallObj != null)
        {
            Wall wallComp = wallObj.GetComponent<Wall>();
            wallObjList.Add(wallObj);
            wallInfoList.Add(wallComp.wallInfo);
        }
    }

    /// <summary>
    /// 生成预览
    /// </summary>
    void SpawnPreview()
    {
        if (isStartRemove)
        {
            if (isHasPreview)
                RemovePreview();
            return;
        }

        //格子生成预览
        nowMouseNullCell = GetNullCellByMousePos();
        if(nowMouseNullCell != null)
            Spawn(isCellActiveCheck, cellObjField, new Vector3( nowMouseNullCell.transform.position.x,cellY,nowMouseNullCell.transform.position.z));

        //墙生成预览
        nowMouseCell = GetCellByMousePos();

        nowMouseWall = GetWallByMousePos();

        
        if (nowMouseWall!= null)
        {
            if(isOpenWallY)
                wallY = nowMouseWall.y +1;
            Spawn(isWallActiveCheck, wallObjField, nowMouseWall.transform.position + Vector3.up);
        }
        else if(nowMouseCell != null)
        {
            if(isOpenWallY)
                wallY = 1;
            Spawn(isWallActiveCheck, wallObjField, nowMouseCell.transform.position + Vector3.up * wallY);
        }

    }
    void Spawn(bool isActiveCheck,GameObject objField,Vector3 pos)
    {
        //如果没有预览 并且 当前鼠标格子不是空 并且墙在激活状态 并且 墙要生成的对象物体不是空的
        if (!isHasPreview && isActiveCheck && objField != null)
        {
            //生成预览
            previewObj = SpawnMgr.Instance().SpawnGameObject(Consts.Res_Plane + objField.name);
            if (previewObj != null)
                isHasPreview = true;
        }
        //如果预览对象不是空 并且 当前鼠标格子不是空
        if (isHasPreview && isActiveCheck)
        {
            //墙对象在当前鼠标位置，并且加上墙的Y
            previewObj.transform.position = pos;
            return;

        }
    }

    public void RemovePreview()
    {
        isHasPreview = false;
        //删除预览
        Destroy(previewObj);
        cellObjField = null;
        wallObjField = null;
        return;
    }


    /// <summary>
    /// 生成初始空格子
    /// </summary>
    public void SpawnNullCell(int gridSizeX, int gridSizeZ)
    {
        for (int x = 1; x <= gridSizeX; x++)
        {
            for (int z = 1; z <= gridSizeZ; z++)
            {
                //创建空格子物体
                GameObject obj = new GameObject();

                obj.name = "NullCell";
                obj.transform.SetParent(nullCellParent, false);
                //给空格子添加空格子脚本，添加碰撞体用于射线检测
                NullCell nullCell = obj.AddComponent<NullCell>();
                BoxCollider boxColl = nullCell.AddComponent<BoxCollider>();
                boxColl.size = new Vector3(boxColl.size.x, 0, boxColl.size.z);
                boxColl.center = new Vector3(0, 1, 0);
                //初始化位置

                nullCell.InitInfo(new NullCellInfo(gridSizeX - x, gridSizeZ - z));
                nullCell.transform.localPosition = new Vector3(gridSizeX - x, 0, gridSizeZ - z);
                //设置层级，并且加到空格子列表中
                obj.layer = LayerMask.NameToLayer("NullCell");

                string xz = nullCell.x.ToString() + "-" + nullCell.z.ToString();
                if (!nullCellObjDict.ContainsKey(xz))
                {
                    nullCellObjDict.Add(xz, obj);
                }
                
            }
        }
    }


    /// <summary>
    /// 移除格子
    /// </summary>
    private void RemoveCell()
    {

        //如果当前 鼠标下的格子不是空的 并且按下右键
        if (nowMouseCell != null && isCellActiveCheck)
        {
            for (int i = 0; i < gridSizeX; i++)
            {
                if(nowMouseCell.cellPos.x == i)
                {
                    for (int j = 0; j < gridSizeZ; j++)
                    {
                        if(nowMouseCell.cellPos.z == j)
                        {
                            if (nowMouseCell.wallList.Count > 0)
                                nowMouseCell.RemoveAllWall();

                            //将空格子的格子对象变成空，不然在这个空格子上 创建不了新的格子
                            nowMouseNullCell.Cell = null;

                            //从格子对象列表中 移除
                            cellObjDict.Remove(nowMouseCell.X.ToString() + "-" + nowMouseCell.Z.ToString());
                            //场景上删除对象
                            DestroyImmediate(nowMouseCell.gameObject);
                            //从格子数据列表中移除
                            cellInfoList.Remove(nowMouseCell.CellInfo);
                        }
                    }
                }
                
            }
        }
    }


    /// <summary>
    /// 生成格子
    /// </summary>
    /// <param name="obj">对象</param>
    public void SpawnCell(GameObject obj)
    {
        Cell cell = SetCellStats(obj,nowMouseNullCell.NullCellInfo, objFieldResPath,true, isUpdateActiveArea);

        SetNullCellCell(nowMouseNullCell,cell);//设置空格子的格子
        //需要设置空格子的位置，初始化里需要CellInfo，这里是空格子，所以没办法获得信息
    }
    public void SpawnCell(GameObject obj, NullCell nullCell)
    {
        Cell cell = SetCellStats(obj, nullCell.NullCellInfo, objFieldResPath,true, isUpdateActiveArea);

        SetNullCellCell(nullCell,cell);
    }

    /// <summary>
    /// 设置格子属性
    /// </summary>
    /// <param name="obj">对象</param>
    /// <param name="cellInfo">格子数据</param>
    /// <returns></returns>
    Cell SetCellStats(GameObject obj,NullCellInfo nullCellInfo,string resPath,bool isAddCellInfo,bool isUpdateActiveArea)
    {
        //添加格子脚本
        Cell cell = obj.AddComponent<Cell>();
        //添加格子信息
        AddCellInfo(obj,cell, nullCellInfo, resPath, isAddCellInfo, isUpdateActiveArea);
        //返回格子
        return cell;
    }
    /// <summary>
    /// 设置格子属性
    /// </summary>
    /// <param name="obj"></param>
    /// <param name="cellInfo"></param>
    /// <returns></returns>
    Cell SetCellStats(GameObject obj, CellInfo cellInfo, bool isAddCellInfo)
    {
        //添加格子脚本
        Cell cell = obj.AddComponent<Cell>();
        //添加格子信息
        AddCellInfo(obj,cell, cellInfo, isAddCellInfo);
        //返回格子
        return cell;
    }

    /// <summary>
    /// 添加格子信息
    /// </summary>
    /// <param name="cell">格子</param>
    void AddCellInfo(GameObject obj, Cell cell, NullCellInfo nullCellInfo,string resPath,bool isAddCellInfo,bool isUpdateActiveArea)
    {
        //设置格子信息
        CellInfo cellInfo = new CellInfo( nullCellInfo.x, cellY, nullCellInfo.z, resPath, isUpdateActiveArea);
        AddCellInfo(obj,cell,cellInfo, isAddCellInfo);
    }
    void AddCellInfo(GameObject obj,Cell cell,  CellInfo cellInfo,bool isAddCellInfo)
    {
        if(isAddCellInfo)
            cellInfoList.Add(cellInfo);//格子信息列表添加

        //初始化
        cell.InitInfo(cellInfo,cellParent);

        //格子对象中添加
        if (!cellObjDict.ContainsKey(cell.X.ToString() + "-" + cell.Z.ToString()))
            cellObjDict.Add(cell.X.ToString() + "-" + cell.Z.ToString(), obj);
    }


    /// <summary>
    /// 设置空格子的格子
    /// </summary>
    void SetNullCellCell(NullCell nullCell,Cell cell)
    {
        nullCell.Cell = cell;
    }


    /// <summary>
    /// 得到格子个数
    /// </summary>
    /// <returns></returns>
    public int GetCellCount()
    {
        return cellObjDict.Count;
    }
    public Cell GetCellByVector(CellVector cellPos)
    {
        for (int i = 0; i < gridSizeX; i++)
        {
            if (i == cellPos.x)
            {
                for (int j = 0; j < gridSizeZ; j++)
                {
                    if (j == cellPos.z)
                        return cellObjDict[i.ToString() + "-" + j.ToString()].GetComponent<Cell>();
                }
            }

        }
        return null;
    }
    /// <summary>
    /// 根据位置得到空格子
    /// </summary>
    /// <param name="cellPos"></param>
    /// <returns></returns>
    public NullCell GetNullCellByVector(CellVector cellPos)
    {
        for (int i = 0; i < gridSizeX; i++)
        {
            if (i == cellPos.x)
            {
                for (int j = 0; j < gridSizeZ; j++)
                {
                    if (j == cellPos.z)
                        return nullCellObjDict[i.ToString() + "-" + j.ToString()].GetComponent<NullCell>();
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
        
        if (Physics.Raycast(mouseRay,out hit, 1000, 1 << LayerMask.NameToLayer("Cell")))
        {
            return hit.collider.GetComponent<Cell>();
        }

        return null;
    }
    /// <summary>
    /// 根据鼠标位置得到对应空格子
    /// </summary>
    /// <returns></returns>
    NullCell GetNullCellByMousePos()
    {
        RaycastHit hit;

        Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(mouseRay, out hit, 1000, 1 << LayerMask.NameToLayer("NullCell")))
        {
            return hit.collider.GetComponent<NullCell>();
        }

        return null;
    }

    public Wall GetWallByMousePos()
    {
        RaycastHit hit;

        Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(mouseRay, out hit, 1000, 1 << LayerMask.NameToLayer("Wall")))
        {
            return hit.collider.GetComponent<Wall>();
        }

        return null;
    }

    /// <summary>
    /// 打开关卡
    /// </summary>
    public void OpenLevel()
    {
        //如果场景中还有别的关卡，那么就关闭那个关卡
        if(nullCellObjDict.Count > 0)
        {
            CloseLevel();
        }

        if (nullCellObjDict.Count <= 0)//如果没有空格子，就创建
        {
            SpawnNullCell(gridSizeX, gridSizeZ);
        }

        cellInfoList = DataMgr.Instance().GetAllCellInfo(levelId);//得到关卡的格子列表

        //如果这个关卡中没有格子的数据，就退出
        if (cellInfoList == null || cellInfoList.Count <= 0)
            return;

        //遍历这个关卡的每个格子
        for (int i = 0; i < cellInfoList.Count; i++)
        {
            //拿到格子数据
            //创建格子对象
            CellInfo cellInfo = cellInfoList[i];
            GameObject cellObj = ResMgr.Instance().LoadRes<GameObject>(cellInfo.resPath);
            if (cellObj == null)
                continue;

            //设置格子属性
            SetCellStats(cellObj, cellInfo,false);

            Cell cellComp = cellObj.GetComponent<Cell>();
            //设置空格子的格子
            SetNullCellCell(GetNullCellByVector(cellInfo.cellPos),cellComp);
        }

        startCellNum = levelInfo.startPosList.Count;
        AddStartCellList();
        for (int i = 0; i < levelInfo.startPosList.Count; i++)
        {
            startCellList[i] = GetCellByVector(levelInfo.startPosList[i]);
        }
            
        if(levelInfo.endPos != null )
            endCell = GetCellByVector( levelInfo.endPos);
    }

    /// <summary>
    /// 关闭关卡
    /// </summary>
    public void CloseLevel()
    {

        CloseWall();

        //遍历空格子对象列表，删除对象，并清空列表
        for (int i = 0; i < gridSizeX; i++)
        {
            for (int j = 0; j < gridSizeZ; j++)
            {
                if(nullCellObjDict.ContainsKey(i.ToString() + "-" + j.ToString()))
                DestroyImmediate(nullCellObjDict[i.ToString() + "-" + j.ToString()]);
            }
        }
        nullCellObjDict.Clear();

        //遍历格子对象列表，删除上方建筑物，删除对象，并清空列表
        RemoveAllCell();

        Destroy(startObj);
        Destroy(endObj);


        //把格子数据对象列表 创建新的引用
        //和之前断开连接
        cellInfoList = new List<CellInfo>();

    }

    void OpenWall()
    {
        if (cellObjDict.Count <= 0)
            return;

        Cell cellComp;
        List<WallInfo> wallInfoList;
        wallInfoList = DataMgr.Instance().GetAllWallInfo(levelId);
        //墙数据不是空
        if (wallInfoList != null && wallInfoList.Count > 0)
        {
            for (int i = 0; i < wallInfoList.Count; i++)
            {
                cellComp = GetCellByVector(wallInfoList[i].pos);
                //生成墙
                GameObject wall = SpawnMgr.Instance().SpawnWall(cellComp, wallInfoList[i], wallParent);
                wallObjList.Add(wall);
                if (wall == null)
                    return;
                Wall wallComp = wall.GetComponent<Wall>();
                if (wallComp != null)
                    this.wallInfoList.Add(wallComp.wallInfo);//给墙数据添加对应的数据;
            }

        }

    }
    public void CloseWall()
    {
        List<WallInfo> wallList = DataMgr.Instance().GetAllWallInfo(levelId);
        for (int i = 0; i < wallList.Count; i++)
        {
            GetCellByVector(wallList[i].pos).RemoveAllWall();
        }

        wallObjList.Clear();
        
        wallInfoList = new List<WallInfo>();
    }


    /// <summary>
    /// 保存墙数据
    /// </summary>
    void SaveWallData()
    {
        DataMgr.Instance().SaveWallData(levelId,wallInfoList);
    }
    /// <summary>
    /// 保存相机位置
    /// </summary>
    public void SaveCameraPos()
    {
        DataMgr.Instance().SaveLevelCameraPos(levelId, cameraTran);
    }
    /// <summary>
    /// 保存格子数据
    /// </summary>
    public void SaveCellData()
    {
        DataMgr.Instance().SaveCellData(levelId, cellInfoList);
    }

    /// <summary>
    /// 保存关卡数据
    /// </summary>
    public void SaveLevelData()
    {
        DataMgr.Instance().SaveLevelData(levelId,levelName, levelSpriteResName, startCellList,endCell,playerBeginCell,gridSizeX,gridSizeZ,startHp,startMoney,startMp);
    }

    /// <summary>
    /// 覆盖关卡格子
    /// </summary>
    public void CoverLevelCell()
    {
        RemoveAllCell();

        //清空格子数据列表
        cellInfoList.Clear();
        //遍历空格子对象列表，覆盖对象，并清空列表
        for (int i = 0; i < gridSizeX; i++)
        {
            for (int j = 0; j < gridSizeZ; j++)
            {
                if (!nullCellObjDict.ContainsKey(i.ToString() + "-" + j.ToString()))
                    return;

                objFieldResPath = Consts.Res_Plane + cellObjField.name;
                GameObject obj = ResMgr.Instance().LoadRes<GameObject>(objFieldResPath);
                SpawnCell(obj, nullCellObjDict[i.ToString() + "-" + j.ToString()].GetComponent<NullCell>());//创建格子
            }
        }

    }

    /// <summary>
    /// 移除所有格子
    /// </summary>
    private void RemoveAllCell()
    {
        if (cellObjDict.Count < 0)
            return;

        //这里本来是移除格子的同时把上面的墙等等都移除
        for (int i = 0; i < gridSizeX; i++)
        {
            for (int j = 0; j < gridSizeZ; j++)
            {
                if (!cellObjDict.ContainsKey(i.ToString() + "-" + j.ToString()))
                    break;
                DestroyImmediate(cellObjDict[i.ToString() + "-" + j.ToString()]);
            }
        }

        //清空格子对象列表
        cellObjDict.Clear();
    }

    /// <summary>
    /// 移除关卡
    /// </summary>
    public void RemoveLevel()
    {
        DataMgr.Instance().RemoveLevelInfo(levelId);
    }

    private void OnDisable()
    {
        EventEnterMgr.Instance().RemoveListener<E_InputName>("键盘某键按下", OnMouseDown);

        EventEnterMgr.Instance().RemoveListener<E_InputName>("键盘某键长按", OnMouseDown);
    }



}
