using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElementInfo
{
    [DisplayName("ÄÄ¸öÔªËØ")]
    public E_ElementStats element;

    [ShowIfEnumValue("element",E_ElementStats.None,true)]
    public List<LvInfo> lvInfoList = new List<LvInfo>();

    public LvInfo GetElementLvInfo(int lv) 
    {
        for (int i = 0; i < lvInfoList.Count; i++)
        {
            if (lvInfoList[i].lvId == lv)
            {
                return lvInfoList[i];
            }
        }
        return null;
    }

}
