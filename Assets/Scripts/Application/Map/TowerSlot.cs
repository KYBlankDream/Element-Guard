using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 塔槽
/// </summary>
public class TowerSlot : FunctionItems
{
    Cell cell;
    public override void Start()
    {
        base.Start();
        BoxCollider boxColl = this.GetComponent<BoxCollider>();
        boxColl.isTrigger = true;
    }
    /// <summary>
    /// 给该格子放置塔槽
    /// </summary>
    /// <param name="cell"></param>
    public void Put(Cell cell)
    {
        this.cell = cell;
        this.cell.isCanPutAtkWall = true;
    }
    private void OnDestroy()
    {
        if(cell != null) 
            cell.isCanPutAtkWall = false;
    }
}
