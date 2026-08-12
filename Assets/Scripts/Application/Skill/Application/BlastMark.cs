using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// ±¬Õ¨±ê¼Ç
/// </summary>
public class BlastMark :MonoBehaviour, I_Blast
{
    float duration;
    float damage;
    public float BlastRadius { get; set; }

    public void Blast()
    {

    }

    public void InitInfo(float duration,float radius,float damage)
    {
        this.duration = duration;
        this.BlastRadius = radius;
        this.damage = damage;
        StartCoroutine(YieldDestroy());
    }

    IEnumerator YieldDestroy()
    {
        yield return new WaitForSeconds(duration);
        Destroy(this);
    }
}
