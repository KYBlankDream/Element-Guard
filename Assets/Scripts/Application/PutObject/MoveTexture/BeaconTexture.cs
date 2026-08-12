using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeaconTexture : MoveTexture
{
    public override void Start()
    {
        base.Start();
        interval = 0.02f;
    }
    public override void OneMaterialMove()
    {
        materials[0].mainTextureOffset += new Vector2(0, -speed);
    }
}
