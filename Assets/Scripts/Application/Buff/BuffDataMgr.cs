using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffDataMgr : Single<BuffDataMgr>
{
    public BuffData buffData;
    public BuffDataMgr()
    {
        buffData = JsonMgr.Instance.LoadJson<BuffData>("BuffData");

        if (buffData == null)
            buffData = new BuffData();

        if (buffData.buffInfoList == null)
            buffData.buffInfoList = new List<BuffInfo>();

        EnsureRuntimeBuff(5, "减速", "CurrentMoveSpeed", 0.2f, false);
        EnsureRuntimeBuff(20002, "护甲降低", "CurrentDef", 0.2f, true);
    }


    // 确保减速和破甲技能的运行时 Buff 存在；已存在的数据不会被覆盖。
    private void EnsureRuntimeBuff(int id, string name, string statKey, float defaultValue, bool isMaxOrCurrent)
    {
        BuffInfo info = GetBuffInfo(id);
        if (info == null)
        {
            info = new BuffInfo(
                id, name, (E_BuffType)0, "", "", 1, 0, 0,
                false, 3, 0, (E_BuffAddUpdate)1, (E_BuffRemoveUpdate)0
            );
            buffData.buffInfoList.Add(info);
        }

        if (info.buffChangeDic == null)
            info.buffChangeDic = new Dictionary<string, PercentAndValue>();

        if (!info.buffChangeDic.ContainsKey(statKey))
            info.buffChangeDic[statKey] = new PercentAndValue(defaultValue, true, isMaxOrCurrent);
    }
    public string AddBuffInfo(int buffId, string buffName, E_BuffType type, string effect, string iconResPath, int maxTier, int priority, int tagList, bool isPermanent, float duration, float intervalTime, E_BuffAddUpdate buffAddUpdate, E_BuffRemoveUpdate buffRemoveUpdate)
    {
        if (IsHasThisId(buffId))
        {
            return "已经存在该Buff ID，无法添加";
        }

        for (int i = 0; i < buffData.buffInfoList.Count; i++)
        {
            if (buffData.buffInfoList[i].buffName == buffName)
                return "你定义的名字存在重复，你需要修改此内容";

        }

        BuffInfo info = new BuffInfo(buffId, buffName, type, effect, iconResPath, maxTier, priority, tagList, isPermanent, duration, intervalTime, buffAddUpdate, buffRemoveUpdate);
        buffData.buffInfoList.Add(info);
        SaveData();

        return "添加成功";
    }


    public string ChangeBuffInfo(int buffId, string buffName, E_BuffType type, string effect, string iconResPath, int maxTier, int priority, int tagList, bool isPermanent, float duration, float intervalTime, E_BuffAddUpdate buffAddUpdate, E_BuffRemoveUpdate buffRemoveUpdate)
    {
        for (int i = 0; i < buffData.buffInfoList.Count; i++)
        {
            BuffInfo buffInfo = buffData.buffInfoList[i];
            if (buffInfo.buffId == buffId)
            {
                buffInfo.ChangeBuffInfo(buffId, buffName, type, effect, iconResPath, maxTier, priority, tagList, isPermanent, duration, intervalTime, buffAddUpdate, buffRemoveUpdate);
                SaveData();
                return "修改完毕";
            }
        }

        return "并没有此ID的Buff，修改失败";
    }

    public bool RemoveBuffInfo(int buffId)
    {
        for (int i = 0; i < buffData.buffInfoList.Count; i++)
        {
            if (buffData.buffInfoList[i].buffId == buffId)
            {
                buffData.buffInfoList.Remove(buffData.buffInfoList[i]);
                SaveData();
                return true;
            }

        }

        return false;
    }

    public void SetBuffChangeDic(int buffId, Dictionary<string, PercentAndValue> dic)
    {
        buffData.SetBuffChangeDic(buffId, dic);
        SaveData() ;
    }

    public bool IsHasThisId(int id)
    {
        for (int i = 0; i < buffData.buffInfoList.Count; i++)
        {
            if (id == buffData.buffInfoList[i].buffId)
                return true;
        }
        return false;
    }

    public BuffInfo GetBuffInfo(int id)
    {
        for (int i = 0; i < buffData.buffInfoList.Count; i++)
        {
            if (buffData.buffInfoList[i].buffId == id)
                return buffData.buffInfoList[i];
        }
        return null;
    }

    public BuffInfo GetBuffInfo(string name)
    {
        for (int i = 0; i < buffData.buffInfoList.Count; i++)
        {
            if (buffData.buffInfoList[i].buffName == name)
                return buffData.buffInfoList[i];
        }
        return null;
    }

    public List<BuffInfo> GetAllBuffInfo()
    {
        return buffData.buffInfoList;
    }


    public void SaveData()
    {
        buffData.Sort();
        JsonMgr.Instance.SaveJson(buffData, "BuffData", Application.persistentDataPath);
    }
}
