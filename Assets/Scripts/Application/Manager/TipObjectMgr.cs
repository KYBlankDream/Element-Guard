using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TipObjectMgr : Single<TipObjectMgr>
{
    List<GameObject> mineCarList = new List<GameObject>();

    List<List<Cell>> shortesPath;

    public bool isRed;
    Dictionary<int, List<Rail>> railObjDic = new Dictionary<int, List<Rail>>();//铁轨对象列表

    List<GameObject> redBarrierList = new List<GameObject>();//屏障对象列表

    List<GameObject> selectFrameList = new List<GameObject>();//选择框对象列表

    List<GameObject> bigSelectFrameList = new List<GameObject>();//大选择框对象列表

    //格子活动区域的描边
    Outline outline = new Outline();

    #region 铁轨线
    /// <summary>
    /// 行进路径画线
    /// </summary>
    public void DrawPathLine()
    {
        shortesPath = LevelMgr.Instance().GetShortesPath();

        isRed = false;
        for (int i = 0; i < shortesPath.Count; i++)
        {
            if (shortesPath[i] == null)
            {
                for (int x = 0; x < railObjDic.Count; x++)
                {
                    for (int y = 0; y < railObjDic[x].Count; y++)
                    {
                        isRed = true;
                        railObjDic[x][y].isRed = true;
                        MonoMgr.Instance().StartCoroutine(railObjDic[x][y].YieldRotateAndMaterial());
                    }
                }
            }
            else
            {
                int entranceIndex = i;

                RemovePathLine(entranceIndex);

                for (int j = 0; j < shortesPath[i].Count; j++)
                {
                    Vector3 cellPos = shortesPath[entranceIndex][j].cellPos.GetVector3();

                    PoolMgr.Instance().OnEnter(Consts.Res_Tip + "铁轨", (obj) =>
                    {
                        obj.transform.position = cellPos + Vector3.up;
                        Rail railComp = obj.GetComponent<Rail>();
                        if (railComp == null)
                            railComp = obj.AddComponent<Rail>();

                        railComp.InitInfo(entranceIndex);
                        MonoMgr.Instance().StartCoroutine(railComp.YieldRotateAndMaterial());

                        if (railObjDic.ContainsKey(entranceIndex))
                        {
                            if (!railObjDic[entranceIndex].Contains(railComp))
                                railObjDic[entranceIndex].Add(railComp);
                        }
                        else
                            railObjDic.Add(entranceIndex,new List<Rail> { railComp});

                    });
                }
            }
        }
    }
    

    /// <summary>
    /// 移除路径的线
    /// </summary>
    public void RemovePathLine()
    {
        for (int i = 0; i < railObjDic.Count; i++)
        {
            for (int j = 0; j < railObjDic[i].Count; j++)
            {
                MonoMgr.Instance().StopCoroutine(railObjDic[i][j].YieldRotateAndMaterial());
                PoolMgr.Instance().OnDisable(railObjDic[i][j].gameObject);
            }
            railObjDic[i].Clear();
        }
    }
    public void RemovePathLine(int entrance)
    {
        if (!railObjDic.ContainsKey(entrance))
            return;
        for (int j = 0; j < railObjDic[entrance].Count; j++)
        {
            MonoMgr.Instance().StopCoroutine(railObjDic[entrance][j].YieldRotateAndMaterial());
            PoolMgr.Instance().OnDisable(railObjDic[entrance][j].gameObject);
        }
        railObjDic[entrance].Clear();
    }
    #endregion

    /// <summary>
    /// 创建矿车
    /// </summary>
    public void CreateMineCarAndSetPath()
    {
        if (isRed)
        {
            RemoveMineCar();
            return;
        }

        for (int i = 0; i < shortesPath.Count; i++)
        {
            if (shortesPath[i] == null)
                return;

            if (mineCarList.Count < shortesPath.Count)
                mineCarList.Add(ResMgr.Instance().LoadRes<GameObject>(Consts.Res_Tip + "矿车"));

            Minecar comp = mineCarList[i].GetComponent<Minecar>();
            if (comp == null)
                comp = mineCarList[i].AddComponent<Minecar>();

            comp.GetPath(shortesPath[i]);
        }
    }

    public void RemoveMineCar()
    {
        for (int i = 0; i < mineCarList.Count; i++)
        {
            GameObject.Destroy(mineCarList[i]);
        }
        mineCarList = new List<GameObject>();
            
    }



    #region 屏障
    /// <summary>
    /// 创建屏障
    /// </summary>
    /// <param name="index"></param>
    public void CreateRedBarrier(GameObject previewObj, UnityAction<GameObject> callBack = null)
    {
        //屏障
        PoolMgr.Instance().OnEnter(Consts.Res_Tip + "屏障", (obj) =>
        {
            obj.transform.position = previewObj.transform.position;
            previewObj.SetActive(false);
            redBarrierList.Add(obj);

            callBack?.Invoke(obj);
        });

    }
    /// <summary>
    /// 移除屏障
    /// </summary>
    public void RemoveRedBarrier(List<GameObject> previewObjList)
    {
        //屏障的隐藏
        for (int i = 0; i < redBarrierList.Count; i++)
        {
            PoolMgr.Instance().OnDisable(redBarrierList[i]);
        }
        redBarrierList.Clear();

        //预览对象的显示
        for (int i = 0; i < previewObjList.Count; i++)
        {
            if (!previewObjList[i].activeSelf)
                previewObjList[i].SetActive(true);
        }
    }
    #endregion

    /// <summary>
    /// 创建格子为活动区域的描边（改为只画整片可放置区域的最外圈大边框）
    /// </summary>
    public void IsShowCellActiveAreaOutline(bool isOn)
    {
        ActiveAreaBorder.SetVisible(isOn);
        // 原逐格顶部描边保留备用：outline.SetTopOutline(isOn);
    }
    /// <summary>
    /// 清空描边材质，避免纹理对不上，出现错误
    /// </summary>
    public void ClearOutlineMaterial()
    {
        ActiveAreaBorder.Clear();
        outline.ClearMaterial();
    }




    #region 选择框
    /// <summary>
    /// 创建选择框
    /// </summary>
    /// <param name="callBack"></param>
    public void CreateSelectFrame(UnityAction<GameObject> callBack = null)
    {
        //创建选择框
        PoolMgr.Instance().OnEnter(Consts.Res_Tip + "选择框", (obj) =>
        {
            selectFrameList.Add(obj);
            callBack?.Invoke(obj);
        });
    }

    /// <summary>
    /// 移除选择框
    /// </summary>
    public void RemoveSelectFrame()
    {

        //如果选择框列表中有，才进行移除选择框
        if (selectFrameList.Count > 0)
        {
            for (int i = 0; i < selectFrameList.Count; i++)
            {
                //移除选择框
                PoolMgr.Instance().OnDisable(selectFrameList[i]);
            }
            selectFrameList.Clear();
        }
    } 
    #endregion

    public void CreateBigSelectFrame(Vector3 pos,UnityAction<GameObject> callBack = null)
    {
        PoolMgr.Instance().OnEnter(Consts.Res_Tip + "大选择框", (obj) =>
        {
            obj.transform.position = pos;
            if(!bigSelectFrameList.Contains(obj))
                bigSelectFrameList.Add(obj);
            callBack?.Invoke(obj);
        });
    }
    public void RemoveBigSelectFrame()
    {
        if(bigSelectFrameList.Count > 0)
        {
            for (int i = 0; i < bigSelectFrameList.Count; i++)
            {
                PoolMgr.Instance().OnDisable(bigSelectFrameList[i]);
            }
            bigSelectFrameList.Clear();
        }

    }
}
