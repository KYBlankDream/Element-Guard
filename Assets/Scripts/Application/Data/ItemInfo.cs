using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemInfo
{
    [DisplayName("ID:")]
    public int itemId;//物品ID
    [HideInEditor]
    public string itemName;//物品名称
    [HideInEditor]
    public string itemDescription;//物品描述
    [DisplayName("是否能堆叠")]
    public bool isCanPileUp;//是否能堆叠
    [HideInEditor]
    public int currentNum;//当前堆叠数量
    [DisplayName("最大堆叠数")]
    [ShowIfTrue("isCanPileUp")]
    public int maxPileUpNum;//最大堆叠数
    [DisplayName("是否属于墙")]
    public bool isBelongWall = true;//是否属于墙
    [DisplayName("Tab")]
    public E_UITab tab;//
    [HideInEditor]
    public string atlasPath;//图集路径
    [HideInEditor]
    public string spriteName;//图片名字
    [HideInEditor]
    public string objPath;//实例化物体路径

    [HideInEditor]
    public string[] monsterType;//可对哪类敌人造成伤害

    [DisplayName("攻击模式")]
    [ShowIfEnumValue("tab",E_UITab.AtkWall)]
    public E_AtkWallAttackMode atkWallAttackMode;//攻击模式

    [DisplayName("持续时间")]
    [ShowIfEnumValue("tab",E_UITab.BuyItem)]
    public float trapDuration;//持续时间
    [DisplayName("触发次数")]
    [ShowIfEnumValue("tab",E_UITab.BuyItem)]
    public int trapTriggerNum;//触发次数

    [DisplayName("等级列表")]
    public List<LvInfo> lvInfoList = new List<LvInfo>();

    [HideInEditor]
    public List<ElementInfo> elementInfoList = new List<ElementInfo>();




    public void SetCurrentNum(int id)
    {

        List<ItemInfo> infoList = DataMgr.Instance().GetBackPackData(id);
        if (infoList == null)
            return;
        ItemInfo info = infoList[0];
        if (info == null)
            return;
        currentNum = info.currentNum;
    }

    public void AddNum(int num)
    {
        currentNum = Mathf.Clamp(currentNum + num, 0, maxPileUpNum);

    }

    public int RemoveNum(int num)
    {
        return currentNum = Mathf.Clamp(currentNum - num, 0, maxPileUpNum);
    }

    /// <summary>
    /// 是否还能堆叠
    /// </summary>
    /// <returns></returns>
    public bool isPileUp()
    {
        if (isCanPileUp && currentNum >= maxPileUpNum)
            return false;
        return true;
    }



    /// <summary>
    /// 得到该等级的数据
    /// </summary>
    /// <param name="lv">等级</param>
    /// <returns></returns>
    public LvInfo GetLvInfo(int lv)
    {
        for (int i = 0; i < lvInfoList.Count; i++)
        {
            if (lvInfoList[i].lvId == lv)
                return lvInfoList[i];
        }

        return null;
    }

    /// <summary>
    /// 得到所有技能数据
    /// </summary>
    /// <returns></returns>
    public Dictionary<int, List<LvSkillInfo>> GetAllSkillInfo(bool isInitiactiveOrPassivity)
    {
        Dictionary<int, List<LvSkillInfo>> skillInfoDic = new Dictionary<int, List<LvSkillInfo>>();
        foreach (var lvInfo in lvInfoList)
        {
            skillInfoDic.Add(lvInfo.lvId, lvInfo.GetLvSkillInfoList(isInitiactiveOrPassivity));
        }
        return skillInfoDic;
    }
    /// <summary>
    /// 得到所有元素技能数据
    /// </summary>
    /// <param name="elementStats"></param>
    /// <returns></returns>
    public List<List<LvSkillInfo>> GetAllElementSkillInfo(E_ElementStats elementStats, bool isInitiactiveOrPassivity)
    {
        List<List<LvSkillInfo>> skillInfoList = new List<List<LvSkillInfo>>();

        for (int i = 0; i < elementInfoList.Count; i++)
        {
            if (elementInfoList[i].element == elementStats)
            {
                List<LvInfo> lvInfoList = elementInfoList[i].lvInfoList;
                for (int j = 0; j < lvInfoList.Count; j++)
                {
                    skillInfoList.Add(lvInfoList[j].GetLvSkillInfoList(isInitiactiveOrPassivity));
                }
            }
        }
        return skillInfoList;
    }
    /// <summary>
    /// 得到该等级的所有技能
    /// </summary>
    /// <param name="lv"></param>
    /// <param name="isInitiactiveOrPassivity"></param>
    /// <returns></returns>
    public List<LvSkillInfo> GetSkillInfo(int lv,bool  isInitiactiveOrPassivity)
    {
        for (int i = 0; i < lvInfoList.Count; i++)
        {
            if (lvInfoList[i].lvId == lv)
                return lvInfoList[i].GetLvSkillInfoList(isInitiactiveOrPassivity);
        }
        return null;
    }
    /// <summary>
    /// 得到该元素的该等级的所有技能
    /// </summary>
    /// <param name="elementStats"></param>
    /// <param name="lv"></param>
    /// <param name="isInitiactiveOrPassivity"></param>
    /// <returns></returns>
    public List<LvSkillInfo> GetElementSkillInfo(E_ElementStats elementStats,int lv,bool isInitiactiveOrPassivity)
    {
        for (int i = 0; i < elementInfoList.Count; i++)
        {
            if (elementInfoList[i].element == elementStats)
            {
                List<LvInfo> lvInfoList = elementInfoList[i].lvInfoList;
                for (int j = 0; j < lvInfoList.Count; j++)
                {
                    if (lvInfoList[j].lvId == lv)
                        return lvInfoList[j].GetLvSkillInfoList(isInitiactiveOrPassivity);

                }
            }
        }
        return null;
    }


    public LvInfo GetElementLvInfo(E_ElementStats elementStats,int lv)
    {
        for (int i = 0; i < elementInfoList.Count; i++)
        {
            if (elementInfoList[i].element == elementStats)
            {
                return elementInfoList[i].GetElementLvInfo(lv);
            }
        }
        return null;
    }


    public void SaveLvInfoList(List<LvInfo> lvInfoList)
    {
        this.lvInfoList = lvInfoList;
    }

    public int GetLvListCount()
    {
        return lvInfoList.Count;
    }


    public float GetCreateMoney()
    {
        return GetLvInfo(1).buyMoney;
    }

    public float GetNextLvMoney(int currentLv)
    {
        LvInfo lvInfo = GetLvInfo(currentLv + 1);
        if(lvInfo != null)
            return lvInfo.buyMoney;

        return 0;
    }


}
