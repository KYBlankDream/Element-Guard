using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Lava : MoveTexture
{



    public override void MoreMaterialMove()
    {

        if (isOne)
        {
            materials[0].mainTextureOffset -= new Vector2(0, speed);
            if (materials[0].mainTextureOffset.y <= 0)
                isOne = false;
        }
        else
        {
            materials[0].mainTextureOffset += new Vector2(0, speed);
            if (materials[0].mainTextureOffset.y >= 0.95)
                isOne = true;
        }

        materials[1].mainTextureOffset += new Vector2(speed, 0);

    }
}
