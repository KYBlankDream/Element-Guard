using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemData 
{
    public List<ItemInfo> itemList = new List<ItemInfo>();


    public void Sort()
    {
        itemList.Sort((a, b) =>
        {
            if (a.itemId < b.itemId) 
                return -1;
            else
                return 1;
        });
    }


    internal ItemInfo GetItemInfo(string name)
    {
        for (int i = 0; i < itemList.Count; i++)
        {
            if (itemList[i].itemName == name)
                return itemList[i];
        }
        return null;
    }
    internal ItemInfo GetItemInfo(int itemId)
    {
        for (int i = 0; i < itemList.Count; i++)
        {
            if (itemList[i].itemId == itemId)
                return itemList[i];
        }
        return null;
    }
    internal int GetItemInfoId(string name)
    {
        for (int i = 0; i < itemList.Count; i++)
        {
            if (itemList[i].itemName == name)
                return i;
        }
        return -1;
    }

    public void SaveItemInfo(ItemInfo itemInfo)
    {
        itemList[ GetItemInfoId(itemInfo.itemName)] = itemInfo;
    }
}
