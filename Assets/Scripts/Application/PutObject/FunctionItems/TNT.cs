using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TNT : FunctionItems, I_Blast
{
    bool isInBlast;//是否正在爆炸中

    public float BlastRadius { get; set; }

    /// <summary>
    /// 爆炸
    /// </summary>
    public void Blast()
    {
        //生成特效
        PoolMgr.Instance().OnEnter(Consts.Res_Effect_Blast, (obj) =>
        {
            //还有没有判断伤害
            Collider[] colliders = Physics.OverlapBox(this.transform.position,Vector3.one * BlastRadius, Quaternion.identity, 1 << LayerMask.NameToLayer("Monster"));

            List<Monster> monsterList = FindMonsterOrAtkWall<Monster>(colliders);
            foreach (Monster monster in monsterList)
            {
                monster.ChangeHp(-CurrentAtk, false,false,true);
            }

            //特效
            Effect effectComp = obj.transform.GetComponent<Effect>();
            if (effectComp == null)
                effectComp = obj.transform.AddComponent<Effect>();

            effectComp.SetSpawnPos(this.transform.position + Vector3.up);

            //播放音效
            MusicMgr.Instance().PlaySound("爆炸",4);

            Destroy(this.gameObject);
        });
    }

    private void FixedUpdate()
    {
        if (wall != null && !isInBlast)
        {
            animator.SetTrigger("Blast");
            isInBlast = true;

            MusicMgr.Instance().PlaySound("Cube/TNT即将爆炸");
        }
    }
}
