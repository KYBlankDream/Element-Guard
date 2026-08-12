using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffHandler : MonoBehaviour
{
    public List<Buff> buffList = new List<Buff>();
    int buffListCount;
    private void Update()
    {
        BuffTriggerAndRemove();
    }

    /// <summary>
    /// buff触发和移除
    /// </summary>
    private void BuffTriggerAndRemove()
    {
        //buff进行时间的判断
        //包括
        //buff的触发时间
        //buff的移除时间（消失时间）
        for (int i = 0; i < buffList.Count; i++)
        {
            if (!buffList[i].buffInfo.isPermanent)
            {
                buffList[i].currentTime -= Time.deltaTime;
                buffList[i].currentIntervalTime -= Time.deltaTime;

                if (buffList[i].currentIntervalTime < 0)
                {
                    //触发效果
                    buffList[i].OnUpdate();
                    //重置间隔时间
                    buffList[i].currentIntervalTime = buffList[i].buffInfo.intervalTime;
                }

                if (buffList[i].currentTime <= 0)
                {
                    //buff移除
                    RemoveBuff(buffList[i]);
                    i--;
                }

            }

        }
    }


    public void AddBuff(Buff buff, int tier = 1)
    {
        if (buff == null) 
            return; 
        Buff findBuff = FindBuff(buff.buffInfo.buffId); 
        // 已经存在
        if (findBuff != null)   
        {
            RefreshExistingBuff(findBuff, tier); 
            findBuff.OnAdd(); 
            return; 
        } 
        // 新Buff
        AddNewBuff(buff, tier);
                                                                                  
    }

    /// <summary>
    /// 根据ID添加Buff
    /// </summary>
    /// <param name="id"></param>
    /// <param name="tier"></param>
    public void AddBuff(int id, int tier = 1)
    {
        Buff buff = new Buff(id);
        AddBuff(buff, tier);
    }


    /// <summary> 
    /// 添加新的Buff
    /// </summary> 
    private void AddNewBuff(Buff buff, int tier) 
    {
        buff.currentTime = buff.buffInfo.duration;
        buff.currentIntervalTime = 0; 
        buffList.Add(buff);
        buffList.Sort((a, b) => 
        {
            return a.buffInfo.buffId.CompareTo(b.buffInfo.buffId); 
        }); 
        AddOrRemoveTier(buff, true, tier); 
        buff.OnAdd(); 
    }


    /// <summary> 
    /// 已存在Buff时，按照Buff配置进行处理 
    /// </summary>
    private void RefreshExistingBuff(Buff buff, int tier) 
    {
        if (!buff.buffInfo.isPermanent) 
        {
            switch (buff.buffInfo.buffAddUpdate) 
            {
                case E_BuffAddUpdate.直接添加时间: 
                    buff.currentTime += buff.buffInfo.duration;
                    break;
                case E_BuffAddUpdate.覆盖时间: 
                    buff.currentTime = buff.buffInfo.duration;
                    break;
                case E_BuffAddUpdate.添加层级并且重置时间: 
                    AddOrRemoveTier(buff, true, tier);
                    buff.currentTime = buff.buffInfo.duration; break; 
            } 
        } 
        else 
        {
            AddOrRemoveTier(buff, true, tier); 
        } 
    }
    /// <summary>
    /// 替换同ID的旧Buff
    /// <summary>
    public void ReplaceBuff(Buff newBuff, int tier = 1)
    {
        if (newBuff == null) return; 
        Buff oldBuff = FindBuff(newBuff.buffInfo.buffId); 
        // 没有旧Buff，直接添加
        if (oldBuff == null) 
        {
            AddNewBuff(newBuff, tier); 
            return; 
        } 
        // 先移除旧Buff产生的属性效果
        oldBuff.OnRemove();
        // 从列表删除旧Buff
        buffList.Remove(oldBuff);
        // 添加新的Buff
        AddNewBuff(newBuff, tier);
    }


    /// <summary>
    /// 移除buff
    /// </summary>
    /// <param name="buff">buff</param>
    /// <param name="tier">移除的层数，默认是1</param>
    public void RemoveBuff(Buff buff, int tier = 1)
    {
        if (buff != null)
        {
            buff.OnRemove();
            switch (buff.buffInfo.buffRemoveUpdate)
            {
                //直接清除这个buff
                case E_BuffRemoveUpdate.直接全部清除:
                    buffList.Remove(buff);
                    break;
                //清除一层buff，时间重置
                case E_BuffRemoveUpdate.一层一层减少:
                    AddOrRemoveTier(buff, false, tier);
                    buff.currentTime = buff.buffInfo.duration;
                    break;
            }
        }
    }


    public bool IsHasSomeBuff(int id)
    {
        if (FindBuff(id) != null)
            return true;
        return false;
    }

    /// <summary>
    /// 重置当前Id的Buff时间
    /// </summary>
    /// <param name="id"></param>
    public void ResetCurrentTime(int id)
    {
        if (IsHasSomeBuff(id))
        {
            Buff buff = FindBuff(id);
            buff.currentTime = buff.buffInfo.duration;
        }
    }
    /// <summary>
    /// 重置当前Buff时间
    /// </summary>
    /// <param name="id"></param>
    public void ResetCurrentTime(Buff buff)
    {
        int id = buff.buffInfo.buffId;
        if (IsHasSomeBuff(id))
        {
            Buff findBuff = FindBuff(id);
            findBuff.currentTime = findBuff.buffInfo.duration;
        }
    }

    public void ClearBuff()
    {
        for (int i = 0; i < buffList.Count; i++)
        {
            buffList[i].OnRemove();
        }
        buffList.Clear();
    }

    public Buff FindBuff(int buffId)
    {
        for (int i = 0; i < buffList.Count; i++)
        {
            if (buffList[i].buffInfo.buffId == buffId)
                return buffList[i];
        }
        return null;
    }

    /// <summary>
    /// 剩余执行次数
    /// </summary>
    /// <returns></returns>
    public int GetBuffResidueExecuteFrequency(int buffId)
    {
        Buff buff = FindBuff(buffId);
        float frequency = buff.currentTime / buff.buffInfo.intervalTime;
        return (int)frequency;
    }
    /// <summary>
    /// 剩余执行次数
    /// </summary>
    /// <returns></returns>
    public int GetBuffResidueExecuteFrequency(Buff buff)
    {
        float frequency = buff.currentTime / buff.buffInfo.intervalTime;
        return (int)frequency;
    }

    void AddOrRemoveTier(Buff buff, bool addOrRemove, int tier)
    {
        if (addOrRemove)
        {
            //判断这个buff当前是否小于buff的最大层数
            if (buff.currentTier < buff.buffInfo.maxTier)
                buff.currentTier += tier;
        }
        else
        {
            if (buff.currentTier > 0)
                buff.currentTier -= tier;
        }
    }

}
