using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireMark : MonoBehaviour,I_Blast
{
    public float duration; // 火焰印记持续时间
    public float blastDamage; // 爆炸伤害

    Monster monster;
    public float BlastRadius { get; set; }

    public void Blast()
    {
        
    }

    void Start()
    {
        monster = GetComponent<Monster>();

        if (monster != null)
        {
            StartCoroutine(RemoveMarkAfterTime(duration));
        }
    }

    public void InitInfo(float duration,float blastRadius,float blastDamage)
    {
        this.duration = duration;
        BlastRadius = blastRadius;
        this.blastDamage = blastDamage;
    }

    private IEnumerator RemoveMarkAfterTime(float time)
    {
        yield return new WaitForSeconds(time);
        Destroy(this); // 移除火焰印记组件
    }
}
