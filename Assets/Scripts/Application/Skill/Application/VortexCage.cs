using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class VortexCage : MonoBehaviour
{
    float timer;
    float radius;
    float intervalTime;
    float damage;

    float totalDamage;

    List<Monster> monsterList = new List<Monster>();



    private void Update()
    {
        timer -= Time.deltaTime;
    }

    private void FixedUpdate()
    {
        FindMonster();
    }

    public void InitInfo(float radius, float intervalTime, float duration, float damage,float eruptionPercent)
    {
        this.radius = radius;
        this.intervalTime = intervalTime;
        this.damage = damage;
        
        StartCoroutine(YieldRemove(duration, eruptionPercent));
    }
    void FindMonster()
    {
        if (timer <= 0)
        {

            Collider[] monsterColls = Physics.OverlapSphere(this.transform.position, radius, 1 << LayerMask.NameToLayer("Monster"));

            foreach (Collider coll in monsterColls)
            {
                Monster monster = coll.GetComponentInParent<Monster>();
                if (monster == null || monsterList.Contains(monster))
                    continue;
                monsterList.Add(monster);
                monster.ChangeHp(-damage, false, false, true);
                totalDamage += damage;
            }

            timer = intervalTime;
            monsterList.Clear();
        }
    }

    IEnumerator YieldRemove(float duration,float eruptionPercent)
    {
        yield return new WaitForSeconds(duration);

        Collider[] monsterColls = Physics.OverlapSphere(this.transform.position, radius, 1 << LayerMask.NameToLayer("Monster"));

        foreach (Collider coll in monsterColls)
        {
            Monster monster = coll.GetComponentInParent<Monster>();
            if (monster == null || monsterList.Contains(monster))
                continue;
            monsterList.Add(monster);
            monster.ChangeHp(-totalDamage * eruptionPercent, false, false, true);
        }
        PoolMgr.Instance().OnDisable(this.gameObject);
    }

    private void OnDisable()
    {
        monsterList.Clear();
        totalDamage = 0;
    }
}
