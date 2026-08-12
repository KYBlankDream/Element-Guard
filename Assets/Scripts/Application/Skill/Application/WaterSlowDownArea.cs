using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
/// <summary>
/// 水减速区域
/// </summary>
public class WaterSlowDownArea : MonoBehaviour
{
    float duration;
    float timer;
    float slowDownPenetration;

    TimeSlowDownBuff timeSlowDownBuff;//减速Buff

    List<Monster> monsterList = new List<Monster>();

    private void Update()
    {
        timer -= Time.deltaTime;
    }

    void NewTimeSlowDownBuff(Character create, Character monster)
    {
        timeSlowDownBuff = new TimeSlowDownBuff(5);
        timeSlowDownBuff.SetCreateTarget(create, monster);
        timeSlowDownBuff.SetDuration(duration);
        timeSlowDownBuff.SetPercentAndValue(slowDownPenetration, true, false);
    }

    public void InitInfo(Vector3 pos,Quaternion rotation,float radius, float slowDownPenetration, float duration,float slowDownDuration)
    {
        this.transform.position = new Vector3(pos.x,1.1f,pos.z);
        this.transform.rotation = rotation;
        this.slowDownPenetration = slowDownPenetration;
        this.duration = slowDownDuration;

        StartCoroutine(YieldRemove(duration));
        this.transform.localScale = new Vector3(1, 1, radius);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (timer <= 0)
        {
            Monster monster = other.GetComponentInParent<Monster>();
            if (monster == null || monsterList.Contains(monster))
                return;
            monsterList.Add(monster);
            BuffHandler buffHandler = monster.GetComponent<BuffHandler>();
            foreach (var item in buffHandler.buffList)
            {
                if (item is TimeSlowDownBuff)
                {
                    buffHandler.AddBuff(item);
                    break;
                }
            }
            NewTimeSlowDownBuff(null, monster);
            buffHandler.AddBuff(timeSlowDownBuff);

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
