using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NullCellInfo : CellInfo
{
    public NullCellInfo(int x,int z) 
    {
        this.x = x;
        this.z = z;
        this.cellPos = new CellVector(x,0,z);
    }
}
