using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NetherPortal : MoveTexture
{
    public override void Start()
    {
        base.Start();

        speed = 0.03125f;
    }

    public override void OneMaterialMove()
    {
        materials[0].mainTextureOffset += new Vector2(0, -speed);
    }
}
