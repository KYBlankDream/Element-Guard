using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallInfo
{
    public CellVector pos;//位置
    public string resPath;//资源路径

    public bool isCanDestroy;//是否可以销毁

    public E_WallFunctionType wallFunctionType;//墙的功能类型
    public WallInfo()
    {

    }
    public WallInfo(CellVector pos)
    {
        this.pos = pos;
    }
    public WallInfo(float x, float y, float z)
    {
        pos = new CellVector(x,y,z);
        
    }

    public WallInfo(CellVector pos,E_WallFunctionType wallFunctionType = E_WallFunctionType.Null) : this(pos)
    {
        this.wallFunctionType = wallFunctionType;
    }
    public WallInfo(float x, float y, float z, E_WallFunctionType wallFunctionType = E_WallFunctionType.Null) : this(x, y, z)
    {
        this.wallFunctionType = wallFunctionType;
    }

    public WallInfo(CellVector pos, string resPath, bool isCanDestroy = false, E_WallFunctionType wallFunctionType = E_WallFunctionType.Null) : this(pos,wallFunctionType)
    {
        this.resPath = resPath;
        this.isCanDestroy = isCanDestroy;
    }
    public WallInfo(float x,float y, float z, string resPath, bool isCanDestroy = false, E_WallFunctionType wallFunctionType = E_WallFunctionType.Null) : this(x, y, z, wallFunctionType)
    {
        this.resPath = resPath;
        this.isCanDestroy = isCanDestroy;
    }


}
