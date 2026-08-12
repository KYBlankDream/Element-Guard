using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CellInfo
{

    public int x;

    public int y;

    public int z;

    public bool isUpdateActiveArea;

    public CellVector cellPos;

    public string resPath;

    public CellInfo()
    {

    }

    public CellInfo( int x, int y, int z, string resPath, bool isUpdateActiveArea)
    {
        this.x = x;
        this.y = y;
        this.z = z;
        cellPos = new CellVector(x, y, z);
        this.resPath = resPath;
        this.isUpdateActiveArea = isUpdateActiveArea;
    }
}
