using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// ·Ù»¯äöÎÐ
/// </summary>
public class IncinerationVortex : MonoBehaviour
{
    float timer;
    float radius;
    float intervalTime;
    float damage;
    float atkSpeedUp;
    float atkSpeedDown;

    List<float> atkSpeedUpPercentList = new List<float>();
    List<float> atkSpeedDownPercentList = new List<float>();

    List<Monster> monsterList = new List<Monster>();
    List<Character> charList = new List<Character>();

    private void Update()
    {
        timer -= Time.deltaTime;
    }

    private void FixedUpdate()
    {
        FindMonsterOrAtkWall();
    }

    public void InitInfo(float radius, float intervalTime, float duration, float damage,float atkSpeedUp,float atkSpeedDown,float atkSpeedDownDuration)
    {
        this.radius = radius;
        this.intervalTime = intervalTime;
        this.damage = damage;
        this.atkSpeedUp = atkSpeedUp;
        this.atkSpeedDown = atkSpeedDown;
        StartCoroutine(YieldRemove(duration, atkSpeedDownDuration));
    }

    void FindMonsterOrAtkWall()
    {
        if (timer <= 0)
        {

            Collider[] monsterColls = Physics.OverlapSphere(this.transform.position, radius, 1 << LayerMask.NameToLayer("Monster"));
            Collider[] charColls = Physics.OverlapSphere(this.transform.position, radius, 1 << LayerMask.NameToLayer("Wall"));

            foreach (Collider coll in monsterColls)
            {
                Monster monster = coll.GetComponentInParent<Monster>();
                if (monster == null || monsterList.Contains(monster))
                    continue;
                monsterList.Add(monster);
                monster.ChangeHp(-damage, false, false, true);
            }

            foreach (var coll in charColls)
            {
                AtkWall atkWall = coll.GetComponentInParent<AtkWall>();
                if (atkWall == null || charList.Contains(atkWall))
                    continue;
                charList.Add(atkWall);
                atkSpeedUpPercentList.Add(atkWall.CurrentAtkSpeed * atkSpeedUp);
                atkWall.ChangeAtkSpeed(atkSpeedUp, true, false);
            }

            timer = intervalTime;
            monsterList.Clear();
        }
    }

    IEnumerator YieldRemove(float duration,float atkSpeedDownDuration)
    {
        yield return new WaitForSeconds(duration);

        this.transform.position = Vector3.one * 999;

        for (int i = 0; i < charList.Count; i++)
        {
            charList[i].ChangeAtkSpeed(-atkSpeedUpPercentList[i], false, false);
            atkSpeedDownPercentList.Add(charList[i].CurrentAtkSpeed * atkSpeedDown);
            charList[i].ChangeAtkSpeed(-atkSpeedDown, true, false);
            
        }

        yield return new WaitForSeconds(atkSpeedDownDuration);
        for (int i = 0; i < charList.Count; i++)
        {
            charList[i].ChangeAtkSpeed(atkSpeedDownPercentList[i], false, false);
        }
        PoolMgr.Instance().OnDisable(this.gameObject);
    }

    private void OnDisable()
    {
        monsterList.Clear();
        charList.Clear();
    }
}
