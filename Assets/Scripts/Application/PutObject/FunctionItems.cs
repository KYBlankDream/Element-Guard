using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FunctionItems : Character
{
    public Wall wall;
    public E_CheckRadiusSelectMonster selectMonster;

    public override void Awake()
    {
        base.Awake();
        this.enabled = false;
    }
    public void GetWallComp()
    {
        wall = GetComponent<Wall>();
        wall.wallFunctionType = E_WallFunctionType.Function;
    }

}
