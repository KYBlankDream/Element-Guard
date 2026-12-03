using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PotatoMine : Trap,I_Blast
{
    public float unearthedTime;//出土时间
    bool isUnearthed;//是否出土
    float timer;//计时器

    public float BlastRadius { get; set; }

    public void Blast()
    {
        //生成特效
        PoolMgr.Instance().OnEnter(Consts.Res_Effect_Blast, (obj) =>
        {
            //还有没有判断伤害
            Collider[] colliders = Physics.OverlapBox(this.transform.position, Vector3.one * BlastRadius, Quaternion.identity, 1 << LayerMask.NameToLayer("Monster"));

            List<Monster> monsterList = FindMonsterOrAtkWall<Monster>(colliders);
            foreach (Monster monster in monsterList)
            {
                monster.ChangeHp(-CurrentAtk, false, false, true);
            }

            //特效
            Effect effectComp = obj.transform.GetComponent<Effect>();
            if (effectComp == null)
                effectComp = obj.transform.AddComponent<Effect>();

            effectComp.SetSpawnPos(this.transform.position + Vector3.up);

            //播放音效
            MusicMgr.Instance().PlaySound(Consts.Res_Sound_ShootObj + "土豆雷爆炸");

            Destroy(this.gameObject);
        });
    }

    private bool isBlasting;

    private void TryTriggerBlast(Collider other)
    {
        if (!isUnearthed || isBlasting)
            return;

        Monster monster = other.GetComponentInParent<Monster>();
        if (!IsMonsterInTrapCell(monster))
            return;

        isBlasting = true;
        BlastRadius = lvInfo.atkDis;
        animator.SetTrigger("Blast");
    }

    private void OnTriggerEnter(Collider other)
    {
        TryTriggerBlast(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryTriggerBlast(other);
    }

    private void Update()
    {
        if(wall!= null && !isUnearthed)
        {
            timer += Time.deltaTime;
            if(timer >= unearthedTime)
            {
                animator.SetTrigger("Unearthed");
                isUnearthed = true;
                MusicMgr.Instance().PlaySound(Consts.Res_Sound_ShootObj + "土豆雷出土");
            }
        }
    }

}
