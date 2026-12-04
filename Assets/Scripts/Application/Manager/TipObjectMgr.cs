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
    int redBarrierVersion;

    List<GameObject> selectFrameList = new List<GameObject>();//选择框对象列表

    List<GameObject> bigSelectFrameList = new List<GameObject>();//大选择框对象列表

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
                isRed = true;
                for (int x = 0; x < railObjDic.Count; x++)
                {
                    if (!railObjDic.ContainsKey(x))
                        continue;
                    for (int y = 0; y < railObjDic[x].Count; y++)
                    {
                        railObjDic[x][y].isRed = true;
                        railObjDic[x][y].ChangeMaterial();
                    }
                }
            }
            else
            {
                int entranceIndex = i;
                List<Cell> path = shortesPath[entranceIndex];

                RemovePathLine(entranceIndex);

                for (int j = 0; j < path.Count; j++)
                {
                    Cell prevCell = j > 0 ? path[j - 1] : null;
                    Cell currCell = path[j];
                    Cell nextCell = j < path.Count - 1 ? path[j + 1] : null;
                    Vector3 cellPos = currCell.cellPos.GetVector3();

                    PoolMgr.Instance().OnEnter(Consts.Res_Tip + "铁轨", (obj) =>
                    {
                        obj.transform.position = cellPos + Vector3.up;
                        Rail railComp = obj.GetComponent<Rail>();
                        if (railComp == null)
                            railComp = obj.AddComponent<Rail>();

                        railComp.InitInfo(entranceIndex, prevCell, currCell, nextCell);

                        if (railObjDic.ContainsKey(entranceIndex))
                        {
                            if (!railObjDic[entranceIndex].Contains(railComp))
                                railObjDic[entranceIndex].Add(railComp);
                        }
                        else
                            railObjDic.Add(entranceIndex, new List<Rail> { railComp });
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
        if (previewObj == null)
            return;

        int reqVersion = redBarrierVersion;
        //屏障
        PoolMgr.Instance().OnEnter(Consts.Res_Tip + "屏障", (obj) =>
        {
            if (obj == null)
                return;

            // 若鼠标已移动或已清除旧屏障，立刻回收过期异步回调对象，避免多出多余屏障
            if (reqVersion != redBarrierVersion || previewObj == null)
            {
                PoolMgr.Instance().OnDisable(obj);
                return;
            }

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
        redBarrierVersion++;

        //屏障的隐藏
        for (int i = 0; i < redBarrierList.Count; i++)
        {
            if (redBarrierList[i] != null)
                PoolMgr.Instance().OnDisable(redBarrierList[i]);
        }
        redBarrierList.Clear();

        if (previewObjList == null)
            return;

        //预览对象的显示
        for (int i = 0; i < previewObjList.Count; i++)
        {
            if (previewObjList[i] != null && !previewObjList[i].activeSelf)
                previewObjList[i].SetActive(true);
        }
    }
    #endregion

    /// <summary>
    /// 创建格子为活动区域的描边（整片可放置区域外轮廓）
    /// </summary>
    public void IsShowCellActiveAreaOutline(bool isOn)
    {
        ActiveAreaBorder.SetVisible(isOn);
    }
    /// <summary>
    /// 清空可放置区域外轮廓缓存
    /// </summary>
    public void ClearOutlineMaterial()
    {
        ActiveAreaBorder.Clear();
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
