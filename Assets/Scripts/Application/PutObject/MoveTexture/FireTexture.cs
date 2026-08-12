using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireTexture : MoveTexture
{
    public override void Start()
    {
        base.Start();
        speed = 0.03125f;
    }
    public override void MoreMaterialMove()
    {
        materials[0].mainTextureOffset += new Vector2(0, speed);
        materials[1].mainTextureOffset += new Vector2(0, speed);
    }
}
