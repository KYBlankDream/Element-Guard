using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Water : MoveTexture
{
    public override void Start()
    {
        base.Start();
        speed = 0.03125f;
    }
    public override void MoreMaterialMove()
    {

        if (isOne)
        {
            materials[1].mainTextureOffset -= new Vector2(0, speed);
            if (materials[1].mainTextureOffset.y <= 0)
                isOne = false;
        }
        else
        {
            materials[1].mainTextureOffset += new Vector2(0, speed);
            if (materials[1].mainTextureOffset.y >= 0.95)
                isOne = true;
        }
    }
}
