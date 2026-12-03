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

    /// <summary>
    /// 判断怪物是否真正进入当前陷阱所在格子（避免大碰撞体怪物从相邻格子路过时误触）
    /// </summary>
    protected bool IsMonsterInTrapCell(Monster monster)
    {
        if (monster == null || monster.CurrentHp <= 0 || wall == null || wall.Cell == null)
            return false;

        CellVector monsterPos = monster.currentCell != null ? monster.currentCell.cellPos : monster.cellPos;
        return monsterPos == wall.Cell.cellPos;
    }

    private void OnTriggerStay(Collider other)
    {
        Monster monster = other.GetComponentInParent<Monster>();
        if (!IsMonsterInTrapCell(monster))
            return;

        if (currentTriggerNum < itemInfo.trapTriggerNum)
        {
            if (currentTriggerIntervalTimer >= lvInfo.atkSpeed)
            {
                currentTriggerIntervalTimer = 0;
                monster.ChangeHp(-lvInfo.atk, false, false, true);
                currentTriggerNum++;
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
