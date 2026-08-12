using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.U2D;

public class SpriteAtlasUIMgr : Single<SpriteAtlasUIMgr>
{
    Dictionary<E_UITab, List<string>> uiTabList = new Dictionary<E_UITab, List<string>>();

    SpriteAtlas spriteAtlas;
    Sprite sprite;

    //需要添加事件，来对新的方块进行添加

    /// <summary>
    /// 得到图片路径
    /// </summary>
    public Dictionary<E_UITab, List<string>> GetItemSpriteAtlasFile()
    {

        DirectoryInfo directory = new DirectoryInfo(Application.dataPath  + "/Resources/UI/Sprite/Atlas/Items/");
        DirectoryInfo spritesDire = new DirectoryInfo(Application.dataPath + "/ArtRes/UI/Items/Items/");

        DirectoryInfo[] dis = spritesDire.GetDirectories();
        FileInfo[] files = directory.GetFiles();

        //图集地方的文件
        for (int i = 1; i <= files.Length; i++)
        {
            //图集名字
            string name = (files[i - 1].Name.Substring(0,files[i - 1].Name.IndexOf(".")));
            E_UITab tab = (E_UITab)Enum.Parse(typeof(E_UITab), name);
            if (i % 2 == 0)
                continue;

            for (int j = 0; j < dis.Length; j++)
            {
                //如果图片文件名字 == 图集名字
                if (dis[j].Name == name)
                {
                    //图片文件名字下的文件
                    FileInfo[] file = dis[j].GetFiles();

                    for (int k = 0; k < file.Length; k++)
                    {
                        if (k % 2 == 0)
                            continue;
                        string n = file[k].Name.Substring(0, file[k].Name.IndexOf("."));

                        if (uiTabList.ContainsKey(tab))
                            uiTabList[tab].Add(n);
                        else
                            uiTabList[tab] = new List<string>() { n };
                    }
                    

                    break;
                }
            }

        }

        return uiTabList;
    }


    public Sprite GetSpriteAtlas(string AtlasName,string spriteName)
    {
        spriteAtlas = ResMgr.Instance().LoadRes<SpriteAtlas>(Consts.Res_UI_Atlas + AtlasName);

        if (spriteAtlas == null)
            return null;

        sprite = spriteAtlas.GetSprite(spriteName);

        return sprite;
    }



}
