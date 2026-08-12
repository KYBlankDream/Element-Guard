using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Creeper : Monster,I_Blast
{
    GameObject lightningShell;//闪电壳

    float range;//用于闪电壳是否出现，是否为闪电苦力怕

    float blastHp;//爆炸需要到达的血量值

    bool isSetoutBlast;//是否准备爆炸

    public float BlastRadius { get; set; }

    public override void Awake()
    {
        base.Awake();

        lightningShell = this.transform.FindSon("闪电壳").gameObject;
        lightningShell.SetActive(false);

        //if(range ==  0 )//有羁绊会影响出现的概率
            //float range = Random.Range();//设置出现概率
    }

    public override void InitInfo()
    {
        base.InitInfo();
        blastHp = MaxHp * 0.2f;
    }

    public void Blast()
    {
        if (this.CurrentHp <= 0)
            return;

        //生成特效
        PoolMgr.Instance().OnEnter(Consts.Res_Effect_Blast, (obj) =>
        {
            ////这里应该是找附近的植物使他们无法攻击
            //Collider[] colliders = Physics.OverlapBox(this.transform.position, Vector3.one * BlastRadius, Quaternion.identity, 1 << LayerMask.NameToLayer("Monster"));

            //List<Monster> monsterList = FindMonsterOrAtkWall<Monster>(colliders);
            //foreach (Monster monster in monsterList)
            //{
            //    monster.ChangeHp(-CurrentAtk, false, false, true);
            //}

            //特效
            Effect effectComp = obj.transform.GetComponent<Effect>();
            if (effectComp == null)
                effectComp = obj.transform.AddComponent<Effect>();

            effectComp.SetSpawnPos(this.transform.position + Vector3.up);

            //播放音效
            MusicMgr.Instance().PlaySound("爆炸", 4);

            BlastDeath();
        });

    }

    /// <summary>
    /// 改变爆炸时的材质
    /// </summary>
    /// <param name="transparency">透明度</param>
    public void ChangeBlastMaterial(float transparency)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            Material[] materials = renderers[i].materials;
            for (int j = 0; j < materials.Length; j++)
            {
                Color color = materials[j].color;
                materials[j].color = new Color(color.r, color.g, color.b, transparency);
            }
        }
    }


    private void FixedUpdate()
    {
        //准备爆炸
        if(this.CurrentHp <= blastHp)
        {
            if(!isSetoutBlast)
                MusicMgr.Instance().PlaySound("爆炸前");
            isSetoutBlast = true;
            animator.SetTrigger("Blast");
            IsCanMove = false;
        }
    }

    void BlastDeath()
    {
        //系统+钱
        LevelMgr.Instance().ChangeMoney(SellMoney);

        //先把buff移除，否则Buff在回归对象池时会报错
        buffHandler.ClearBuff();
        //隐藏该怪物
        PoolMgr.Instance().OnDisable(this.gameObject);
    }


    public override void OnDisable()
    {
        base.OnDisable();
        isSetoutBlast =false;
    }
}
