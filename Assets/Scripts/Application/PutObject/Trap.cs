using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 陷阱
/// </summary>
public class Trap : Character
{
    public Wall wall;


    protected int currentTriggerNum;//当前触发次数
    protected float currentTriggerIntervalTimer;//当前触发间隔计时器


    public override void Awake()
    {
        base.Awake();
        this.enabled = false;
    }

    public override void Start()
    {
        base.Start();

        if (lvInfo != null)
        {
            currentTriggerIntervalTimer = lvInfo.atkSpeed;
            wall.hp = lvInfo.hp;
        }
    }

    public virtual void Update()
    {
        currentTriggerIntervalTimer += Time.deltaTime;
    }
    public void GetWallComp()
    {
        wall = GetComponent<Wall>();
        wall.wallFunctionType = E_WallFunctionType.Trap;
        wall.isCanDestroy = true;
    }

    private void OnTriggerStay(Collider other)
    {
        if (currentTriggerNum < itemInfo.trapTriggerNum)
        {
            if (currentTriggerIntervalTimer >= lvInfo.atkSpeed)
            {
                currentTriggerIntervalTimer = 0;

                Monster monster = other.GetComponentInParent<Monster>();
                if (monster != null)
                {
                    monster.ChangeHp(-lvInfo.atk, false, false, true);
                    currentTriggerNum++;
                }
            }
        }
        else
        {
            PoolMgr.Instance().OnEnter(Consts.Res_Effect_Death, (effect) =>
            {
                effect.transform.position = this.transform.position;
                Destroy(this.gameObject);
            });
        }
            
    }
}
