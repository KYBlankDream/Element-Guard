using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackPackMgr : Single<BackPackMgr>
{
    public Dictionary<string, List<ItemInfo>> itemDic;

    public void AddItem(Item item)
    {
        itemDic = DataMgr.Instance().GetAllBackPackData();

        string itemId = item.itemInfo.itemId.ToString();
        if (itemDic.ContainsKey(itemId))
        {
            if (item.isCanPileUp && itemDic[itemId][0].isPileUp())
            {
                itemDic[itemId][0].AddNum(1);
            }
            else
            {
                itemDic[itemId].Add(item.itemInfo);
            }
        }
        else
        {
            itemDic.Add(itemId, new List<ItemInfo>() { item.itemInfo });
            itemDic[itemId][0].AddNum(1);
        }

        SaveBackPackData();
    }

    public void RemoveItem(int id)
    {
        string itemId = id.ToString();
        itemDic = DataMgr.Instance().GetAllBackPackData();

        if(itemDic.ContainsKey(itemId))
        {
            if (itemDic[itemId][0].isCanPileUp)
            {
                if (itemDic[itemId][0].currentNum > 0)
                {
                    //道具数量移除一个
                    //移除最上层的一个
                    int num = itemDic[itemId][0].RemoveNum(1);
                    //如果这个数量小于等于0个，那么就把这个ID的道具删除了
                    if(num <= 0)
                    {
                        itemDic[itemId][0].SetCurrentNum(id);
                        itemDic.Remove(itemId);
                    }
                }
            }
            else
            {
                itemDic[itemId].RemoveAt(0);
            }
            
        }

        SaveBackPackData();
    }

    public void RemoveAllItemInfo()
    {
        itemDic.Clear();
    }

    public ItemInfo GetItemInfo(int id)
    {
        string itemId = id.ToString();  
        itemDic = DataMgr.Instance().GetAllBackPackData();

        if(itemDic.ContainsKey(itemId))
        {
            if (itemDic[itemId][0].isCanPileUp)
            {
                return itemDic[itemId][0];
            }
        }
        return null;
    }

    public List<ItemInfo> GetAllItemInfo()
    {
        itemDic = DataMgr.Instance().GetAllBackPackData();

        List<ItemInfo> list = new List<ItemInfo>();
        foreach (List<ItemInfo> itemList in itemDic.Values)
        {
            for (int i = 0; i < itemList.Count; i++)
            {
                list.Add(itemList[i]);
            }
        }
        return list;
    }

    public bool isHasItem()
    {

        return false;
    }

    public void SaveBackPackData()
    {
        DataMgr.Instance().SaveBackPackData(itemDic);
    }

}
