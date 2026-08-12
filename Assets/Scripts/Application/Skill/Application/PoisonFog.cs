using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
/// <summary>
/// ¶¾Îí
/// </summary>
public class PoisonFog : MonoBehaviour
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

    private void FixedUpdate()
    {
        FindMonsterOrAtkWall();
    }

    public void InitInfo(Vector3 pos,float radius, float intervalTime, float duration, float damage)
    {
        this.transform.position = new Vector3 (pos.x,1.1f,pos.z);
        this.radius = radius;
        this.intervalTime = intervalTime;
        this.damage = damage;
        StartCoroutine(YieldRemove(duration));
    }

    void FindMonsterOrAtkWall()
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
