using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// 箭头
/// </summary>
public class Arrow : Character
{
    E_ArrowType arrowType;//箭头类型

    Emitter emitter;//哪个发射器发射的
    public GameObject triggerObj;//碰撞到的对象

    float flySpeed = 5;//箭头飞行速度

    bool isShouldFly;//是否应该飞行

    float triggerYieldDestroySecond = 5;//碰撞后延迟销毁秒数
    float startYieldDestroySecond = 10;//开始添加延迟摧毁的秒数

    Monster monster;
    List<GameObject> objList = new List<GameObject>();//已对哪些敌人造成过伤害

    private void OnEnable()
    {
        StartYieldDestroy();

        isShouldFly = true;
    }

    public override void Start()
    {
        base.Start();
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
            rb = this.AddComponent<Rigidbody>();
        rb.useGravity = false;
    }

    public void InitInfo(Vector3 pos,Emitter emitter)
    {
        this.emitter = emitter;

        this.transform.position = pos;
        this.transform.rotation = emitter.transform.rotation;

    }

    private void Update()
    {
        if (isShouldFly)
            this.transform.position += this.transform.forward * flySpeed * Time.deltaTime;
        else
        {
            if(monster != null && monster.CurrentHp <= 0)
            {
                PoolMgr.Instance().OnDisable(this.gameObject);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isShouldFly)
            return;
        triggerObj = other.gameObject;

        monster = triggerObj.GetComponentInParent<Monster>();
        if (monster != null)
        {
            //根据箭头类型来判断伤害和buff的添加
            Damage();
        }


        Wall wall = triggerObj.GetComponent<Wall>();
        if (wall != null)
        {
            if( wall.isCanDestroy || other.isTrigger)
            return;
        }

        if (emitter == null)
            return;

        Arrow otherArrow = triggerObj.GetComponent<Arrow>();
        //如果碰撞到的物体不是发射的发射器 并且也不是 箭头，那么就停止飞行
        if (triggerObj != emitter.gameObject && otherArrow == null)
        {
            this.transform.SetParent(triggerObj.transform);
            StartCoroutine(TriggerYieldDestroy());

            isShouldFly = false;
            EventEnterMgr.Instance().AddListener("怪物到达终点", MonsterReachEnd);
        }
    }

    public void Damage()
    {
        if (objList.Contains(monster.gameObject))
            return;

        BuffHandler buffHandler = monster.GetComponent<BuffHandler>();
        switch (arrowType)
        {
            case E_ArrowType.None:
                monster.ChangeHp(-100, false,false,true);
                Debug.Log(monster.CurrentHp);
                break;
            case E_ArrowType.燃烧箭头:
                //给对象挂燃烧
                Buff buff = new BurnBuff(1);
                buff.create = this;
                buff.target = monster;
                //给对象挂燃烧
                if (buffHandler != null)
                    buffHandler.AddBuff(buff);
                break;
            case E_ArrowType.毒箭头:
                break;
            case E_ArrowType.减速箭头:
                break;
            case E_ArrowType.击退箭头:
                break;
            case E_ArrowType.虚弱箭头:
                break;
            case E_ArrowType.力量箭头:
                break;
        }
        objList.Add(monster.gameObject);
    }

    void MonsterReachEnd()
    {
        if(!triggerObj.activeSelf)
            PoolMgr.Instance().OnDisable(this.gameObject);
    }

    IEnumerator TriggerYieldDestroy()
    {
        yield return new WaitForSeconds(triggerYieldDestroySecond);

        if (this.gameObject.activeSelf)
            PoolMgr.Instance().OnDisable(this.gameObject);
    }

    IEnumerator StartYieldDestroy()
    {
        yield return new WaitForSeconds(startYieldDestroySecond);

        if(this.gameObject.activeSelf)
            PoolMgr.Instance().OnDisable(this.gameObject);
    }

    public override void OnDisable()
    {
        base.OnDisable();

        objList.Clear();

        if (EventEnterMgr.Instance().IsHasNameEvent("怪物到达终点", MonsterReachEnd))
            EventEnterMgr.Instance().RemoveListener("怪物到达终点", MonsterReachEnd);
        StopAllCoroutines();
    }
}
