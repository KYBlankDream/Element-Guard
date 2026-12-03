using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmallSheep : Sheep
{
    public void InitInfo(CellVector pos)
    {
        this.transform.position = pos.GetVector3() + Vector3.up;
        isReleasedSkill = true;
        currentCell = LevelMgr.Instance().GetCellByVector(pos);
        GetPath();
    }
}
