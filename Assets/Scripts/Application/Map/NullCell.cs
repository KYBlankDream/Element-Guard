using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NullCell : MonoBehaviour
{
    Cell cell;

    public int x;
    public int z;
    public CellVector cellPos;

    NullCellInfo nullCellInfo;

    public Cell Cell 
    { 
        get { return cell; }
        set { cell = value; }
    }

    public NullCellInfo NullCellInfo
    {
        get { return nullCellInfo; }
    }

    public void InitInfo(NullCellInfo nullCellInfo)
    {
        this.nullCellInfo = nullCellInfo;
        
        this.x = nullCellInfo.x;
        this.z = nullCellInfo.z;
        this.cellPos = nullCellInfo.cellPos;
    }

    public bool IsHasCell()
    {
        return cell != null;
    }

    public bool IsThisNullCell(CellVector cellPos)
    {
        return this.cellPos.x == cellPos.x && this.cellPos.z == cellPos.z ? true : false;
    }
}
