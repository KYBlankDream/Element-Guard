using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;

public class WallCombinationMgr : Single<WallCombinationMgr>
{
    public bool isActive;//是否激活预览放置
    WallCombination comp;//组合脚本
    public List<GameObject> wallPreviewList = new List<GameObject>();//预览的对象列表

    /// <summary>
    /// 从该文件路径中获得随机一个形状返回
    /// </summary>
    /// <param name="folderName">文件夹名字</param>
    /// <returns></returns>
    public void CreatePreview(string resPath,E_WallCombinationType wallCombination,bool isBelongWall)
    {
        Create(resPath, wallCombination, isBelongWall);
    }
    public void CreatePreview(Item item, E_WallCombinationType wallCombination, bool isBelongWall)
    {
        Create(item.itemInfo.objPath, wallCombination, isBelongWall,item);

    }
    public void Create(string resPath, E_WallCombinationType wallCombination, bool isBelongWall,Item item = null)
    {
        isActive = true;

        comp = new GameObject("").AddComponent<WallCombination>();
        comp.SetCombinationType(wallCombination, isBelongWall);

        for (int i = 0; i < comp.ints.Count; i++)
        {
            GameObject wallPreview = SpawnMgr.Instance().SpawnGameObject(resPath);
            wallPreview.transform.name = resPath.Substring(resPath.LastIndexOf("/") + 1);

            if(!wallPreview.GetComponent<SmoothNormals>())
                wallPreview.AddComponent<SmoothNormals>();

            wallPreviewList.Add(wallPreview);//预览对象列表添加

            comp.SetItem(item);

            comp.AddPreviewObj(wallPreview, resPath);

            //边框
            PreviewObj previewObj = wallPreview.GetComponent<PreviewObj>();
            //墙预览设置边框
            previewObj.SetOutline();
        }
    }
    /// <summary>
    /// 确定放置
    /// </summary>
    public bool SurePut()
    {

        wallPreviewList = new List<GameObject>();
        return comp.SurePut();
    }

    /// <summary>
    /// 旋转
    /// </summary>
    public void Rotate()
    {
        comp.Rotate();
    }

    /// <summary>
    /// 取消
    /// </summary>
    public void Cancel()
    {

        wallPreviewList = new List<GameObject>();
        isActive = false;
        comp.Remove();
    }

}
