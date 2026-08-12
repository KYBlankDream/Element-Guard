using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreeperTexture : MoveTexture
{
    public float flashSpeed = 2;//闪烁速度
    public float maxIntensity = 5;//最大发光强度

    public Color color = new Color(0.2f, 0.8f, 0.4f);

    float intensity;//自发光强度
    public override void Update()
    {
        base.Update();
        intensity = Mathf.Abs(Mathf.Sin(flashSpeed * Time.time)) * maxIntensity;
        materials[0].SetColor("_EmissionColor", color * intensity);
    }
    public override void OneMaterialMove()
    {
        base.OneMaterialMove();
        
    }
}
