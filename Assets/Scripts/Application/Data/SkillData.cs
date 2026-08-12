using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

public class SkillData
{
    public List<SkillInfo> skillInfoList = new List<SkillInfo>();

    List<SkillInfo> initiactiveSkillInfo = new List<SkillInfo>();
    List<SkillInfo> passivitySkillInfo = new List<SkillInfo>();

    public void Sort()
    {
        skillInfoList.Sort((a, b) =>
        {
            if (a.id < b.id)
                return -1;
            else
                return 1;
        });
    }


    public SkillInfo GetSkillInfo(int skillId)
    {
        foreach (var item in skillInfoList)
        {
            if(item.id == skillId)
                return item;
        }
        return null;
    }
    public SkillInfo GetSkillInfo(string skillName)
    {
        foreach (var item in skillInfoList)
        {
            if (item.skillName == skillName)
                return item;
        }
        return null;
    }

    public int GetSkillIndex(string skillName,bool isInitiactiveOrPassivity)
    {
        
        foreach (var item in skillInfoList)
        {
            switch (item.skillType)
            {
                case E_SkillType.Initiactive:
                    if(!initiactiveSkillInfo.Contains(item))
                        initiactiveSkillInfo.Add(item);
                    break;
                case E_SkillType.Passivity:
                    if(!passivitySkillInfo.Contains(item))
                        passivitySkillInfo.Add(item);
                    break;
            }
        }


        if (isInitiactiveOrPassivity)
        {
            for (int i = 0; i < initiactiveSkillInfo.Count; i++)
            {
                if (skillName == initiactiveSkillInfo[i].skillName)
                    return i;
            }
        }
        else
        {
            for (int i = 0; i < passivitySkillInfo.Count; i++)
            {
                if (skillName == passivitySkillInfo[i].skillName)
                    return i;
            }
        }
        return 0;
    }
}
