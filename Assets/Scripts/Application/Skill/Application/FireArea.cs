using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireArea : MonoBehaviour
{
    float timer;
    float radius;
    float intervalTime;
    float damage;

    List<Monster> monsterList = new List<Monster>();

    private void Update()
    {
        timer -= Time.deltaTime;
    }

    public void InitInfo(float radius,float intervalTime,float duration,float damage)
    {
        this.radius = radius;
        this.damage = damage;
        this.intervalTime = intervalTime;
        StartCoroutine(YieldRemove(duration));
    }

    private void OnTriggerStay(Collider other)
    {
        if(timer <= 0)
        {
            
            Collider[] colls = Physics.OverlapSphere(this.transform.position, radius, 1 << LayerMask.NameToLayer("Monster"));

            foreach(Collider coll in colls)
            {
                Monster monster = coll.GetComponentInParent<Monster>();
                if (monster == null || monsterList.Contains(monster))
                    continue;
                monsterList.Add(monster);
                monster.ChangeHp(-damage, false, false, true);
            }

            timer = intervalTime;
            monsterList.Clear();
        }
    }

    IEnumerator YieldRemove(float duration)
    {
        yield return new WaitForSeconds(duration);

        PoolMgr.Instance().OnDisable(this.gameObject);
    }

    private void OnDisable()
    {
        monsterList.Clear();
    }
}
