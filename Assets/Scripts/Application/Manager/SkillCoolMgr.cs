using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class SkillCoolMgr : SingleMono<SkillCoolMgr>
{
    Dictionary<SkillBase,float> coolDic = new Dictionary<SkillBase,float>();
    List<SkillBase> keys;

    private void Update()
    {
        keys = new List<SkillBase>(coolDic.Keys);
        foreach (var item in keys)
        {
            if (coolDic[item] > 0)
                coolDic[item] -= Time.deltaTime;
            else
            {
                item.isSkillUpdateCool = false;
                coolDic.Remove(item);
            }
        }
    }


    public void StartCool(SkillBase skill, float coolTime)
    {
        if (!coolDic.ContainsKey(skill) || coolDic[skill] <= 0)
        {
            coolDic[skill] = coolTime;
            skill.isSkillUpdateCool = true;
        }
    }

    public float GetRemainingCool(SkillBase skill)
    {
        return coolDic.ContainsKey(skill) ? coolDic[skill] : 0;
    }
}
