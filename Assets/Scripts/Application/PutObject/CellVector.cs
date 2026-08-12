using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CellVector
{
    public float x;
    public float y;
    public float z;

    public CellVector()
    {

    }

    public CellVector(float x, float y, float z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }

    public Vector3 GetVector3()
    {
        
        return new Vector3(x,y,z);
    }
}
