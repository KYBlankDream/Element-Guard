using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackPackInfo
{
    public Dictionary<string, List<ItemInfo>> items = new Dictionary<string, List<ItemInfo>>();

    public List<ItemInfo> GetItem(int id)
    {
        string key = id.ToString();

        if (items.ContainsKey(key))
        {
            return items[key];
        }

        return null;
    }

    public Dictionary<string, List<ItemInfo>> GetAllItem()
    {
        return items;
    }

}
