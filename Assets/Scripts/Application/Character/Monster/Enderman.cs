using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class Enderman : Monster
{
    Vector3 cubePos;//搬运方块位置

    List<Transform> newSonTranList;

    bool isInCarryCube;//是否正在搬运方块

    List<GameObject> objList;//多余的子物体列表

    float damageValue;//伤害值如果到这个程度，那么就触发瞬移技能
    float totalDamage ;//累计受伤值
    float totalDamageTime;//累计伤害的时间
    float totalDamageTimer;//累计受伤计时器

    public override void Awake()
    {
        base.Awake();

        cubePos = this.transform.FindSon("方块位置").localPosition;
    }

    public override void InitInfo()
    {
        base.InitInfo();

        damageValue = MaxHp * 0.4f;
        totalDamageTime = 5;
        totalDamage = 0;
        totalDamageTimer = 0;
    }

    public void FixedUpdate()
    {
        if (isInCarryCube)
        {
            if (newSonTranList == null || sonTranList == null)
                return;
            //将拿到的不属于原本的物体删除
            objList = CompareSonObjCount(newSonTranList, sonTranList);

            if (objList.Count <= 0)
            {
                isInCarryCube = false;
                animator.SetBool("CarryCube", false);
            }
        }
    }

    public override void ChangeHp(float hp, bool isPercentOrValue, bool isMaxOrCurrent, bool isTriggerAnimation, bool isHasSound = true, float defPenetration = 0, float shieldExtraDamage = 0)
    {
        base.ChangeHp(hp, isPercentOrValue, isMaxOrCurrent, isTriggerAnimation, isHasSound, defPenetration, shieldExtraDamage);

        totalDamage += finalDamage;
        totalDamageTimer = 0;
    }

    public override void Move()
    {
        base.Move();

        CarryCube();

        if(totalDamage != 0)
            totalDamageTimer += Time.deltaTime;

        if(totalDamage >= damageValue)
        {
            TP();
            totalDamage = 0;
        }
        if(totalDamageTimer >= totalDamageTime)
        {
            totalDamage = 0;
        }
    }

    /// <summary>
    /// 搬运方块
    /// </summary>
    public void CarryCube()
    {
        if (isInCarryCube)
            return;
        MoveRayCheckCube(0.6f, 0.6f, this.transform, (wallComp) =>
        {
            isInCarryCube = true;
            animator.SetBool("CarryCube", true);
            wallComp.SetMovePos(this.transform, cubePos);


            newSonTranList = this.transform.GetAllChild();

            //重新设置怪物路线
            MonsterGenerator.Instance().SetShortesPath();

        });
    }

    /// <summary>
    /// 传送
    /// </summary>
    public void TP()
    {
        if (newCellList == null || newCellList.Count < 2)
            return;

        int targetIndex = Mathf.Min(currentIndex + 3, newCellList.Count - 2);
        if (targetIndex <= currentIndex)
            return;

        animator.SetTrigger("TP");

        currentIndex = targetIndex;
        currentCell = newCellList[currentIndex];
        if (currentCell != null)
        {
            this.transform.position = new Vector3(currentCell.X, this.transform.position.y, currentCell.Z);

            GetPath();

            MusicMgr.Instance().PlaySound("Monster/末影人瞬移");
        }
    }

    /// <summary>
    /// 创建TP粒子
    /// </summary>
    public void CreateTPEffect()
    {
        PoolMgr.Instance().OnEnter(Consts.Res_Effect_Portal, (obj) =>
        {
            obj.transform.position = this.transform.position + Vector3.up * 0.5f;
        });
    }

    public override void Death()
    {
        base.Death();

        RemoveNoNeedSon();
    }


    public override void OnDisable()
    {
        base.OnDisable();

        isInCarryCube = false;
        totalDamage = 0;
        totalDamageTimer = 0;

        RemoveNoNeedSon();

    }

    /// <summary>
    /// 移除不需要的子物体
    /// </summary>
    private void RemoveNoNeedSon()
    {
        if (newSonTranList == null || sonTranList == null)
            return;

        //将拿到的不属于原本的物体删除
        List<GameObject> objList = CompareSonObjCount(newSonTranList, sonTranList);

        if (objList.Count <= 0)
            return;

        foreach (GameObject obj in objList)
        {
            Destroy(obj);
        }
    }
}
