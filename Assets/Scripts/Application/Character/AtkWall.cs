using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class AtkWall : Character
{
    private Wall wall;

    E_CheckRadiusSelectMonster atkSelectMonsterType;//攻击怪物选择方式

    public Monster atkTarget;//攻击的怪物目标

    public List<Monster> monsterList = new List<Monster>();

    /// <summary>
    /// 读取当前等级与元素下生效的攻击倍率技能。
    /// </summary>
    public float GetAttackDamageMultiplier()
    {
        if (Element == null || Element.elementStatsList == null || Element.elementStatsList.Count == 0)
            return 1f;

        E_ElementStats currentElement = Element.elementStatsList[0];
        foreach (var skillGroup in passivitySkillBaseElementDic)
        {
            if (skillGroup.Key.Item2 != currentElement || skillGroup.Value == null)
                continue;

            foreach (SkillBase skill in skillGroup.Value)
            {
                if (currentLv < skill.skillInfo.needLv)
                    continue;

                FlameCriticalSkill criticalSkill = skill as FlameCriticalSkill;
                if (criticalSkill != null)
                    return criticalSkill.DamageMultiplier;
            }
        }

        return 1f;
    }

    List<ShootObj> shootObjList = new List<ShootObj>();//子弹列表
    public List<Transform> shootObjSpawnPosList = new List<Transform>();//发射物体的初始位置

    bool isStartAtkYield;//是否开启攻击协程

    ShootObjInfo shootObjInfo;//子弹数据

    public Wall Wall 
    { 
        get { return wall; } 
        set { wall = value; }
    }

    public override void Awake()
    {
        base.Awake();
        this.enabled = false;
    }

    public override void Start()
    {
        base.Start();

        SetSpawnPos();
    }

    private void SetSpawnPos()
    {
        shootObjSpawnPosList.Clear();
        int index = 1;
        while (true)
        {
            Transform tran = this.transform.FindSon("SpawnPos" + index);

            if (tran == null)
                break;

            shootObjSpawnPosList.Add(tran);

            index++;
        }
        if (shootObjSpawnPosList.Count <= 0)
            Debug.LogError(CharacterName + "并没有设置初始位置");
    }

    public void GetWallComp()
    {
        wall = this.GetComponent<Wall>();
        wall.wallFunctionType = E_WallFunctionType.Atk;
    }

    public virtual void FixedUpdate()
    {
        CheckMonsterAndThisRadius();
    }

    public virtual void Update()
    {
        RadiusCheck();

        UsePassivitySkill(E_SkillTriggerType.Conditions);
        UsePassivitySkill(E_SkillTriggerType.OnEnterAtkRange);
    }


    public override void UpgradeLv(bool isOn)
    {
        base.UpgradeLv(isOn);

        //更改模型
        StartCoroutine(CreateNewModel(isOn));
    }


    public virtual void RadiusCheck()
    {

        Collider[] coll = Physics.OverlapSphere(this.transform.position, AtkRadius, 1<<LayerMask.NameToLayer("Monster"));

        monsterList =  FindMonsterOrAtkWall<Monster>(coll);

        if (monsterList.Count <= 0)
        {
            if (animator != null)
                animator.ResetTrigger("Atk");
            return;
        }

        SetAtkTarget();


        if (!isStartAtkYield)
        {
            //开启协程
            StartCoroutine(YieldAtk());
        }
    }

    /// <summary>
    /// 检测怪物和自己的范围
    /// </summary>
    void CheckMonsterAndThisRadius()
    {
        for (int i = monsterList.Count - 1; i >= 0; i--)
        {
            if (monsterList[i] == null ||
                !monsterList[i].gameObject.activeSelf ||
                Vector3.Distance(this.transform.position, monsterList[i].transform.position) > AtkRadius ||
                monsterList[i].CurrentHp <= 0)
            {
                if (atkTarget == monsterList[i])
                    atkTarget = null;
                monsterList.RemoveAt(i);
            }
        }
    }


    //这个可能需要移动到子集去分别写，如果子弹的数据不是序列化读取的话
    protected virtual IEnumerator YieldAtk()
    {
        isStartAtkYield = true;

        while (true)
        {
            CheckMonsterAndThisRadius();
            if (monsterList.Count <= 0)
                break;

            if (atkTarget == null || !atkTarget.gameObject.activeSelf || atkTarget.CurrentHp <= 0)
                SetAtkTarget();

            //发射塔对应的子弹,并且把攻击对象给它
            animator.speed = CurrentAtkSpeed;
            animator.SetTrigger("Atk");

            yield return null;
            yield return new WaitForSeconds(1f / Mathf.Max(CurrentAtkSpeed, 0.01f));

        }
        animator.speed = 1;
        animator.ResetTrigger("Atk");
        isStartAtkYield = false;

        atkTarget = null;
    }

    public virtual void AnimatorShoot()
    {
        if(lvInfo == null) return;

        if((AtkType & E_AtkWallAttackType.Combo) != 0)
            StartCoroutine(YieldCombo());
        else
            Shoot();

        UsePassivitySkill(E_SkillTriggerType.OnAtk, monsterList);
    }

    public IEnumerator YieldCombo()
    {
        for (int i = 0; i < lvInfo.comboNum; i++)
        {
            Shoot();
            yield return new WaitForSeconds(lvInfo.comboIntervalTime);
        }

        StopCoroutine(YieldCombo());
    }


    /// <summary>
    /// 发射
    /// </summary>
    /// <param name="callBack"></param>
    public virtual void Shoot( UnityAction<GameObject> callBack = null)
    {
        for (int i = 0; i < shootObjSpawnPosList.Count; i++)
        {
            int index = i;

            //发射对象名字 = 等级信息中的发射对象的 资源名字
            string shootObjName = lvInfo.shootObjInfo.resName;

            //发射对象的数据 = 根据等级中的发射对象的资源名字 得到发射对象数据
            shootObjInfo = DataMgr.Instance().GetShootObjInfo(lvInfo.shootObjInfo.resName);


            PoolMgr.Instance().OnEnter(Consts.Res_ShootObj + shootObjName, (shootObj) =>
            {
                if (atkTarget == null || !atkTarget.gameObject.activeSelf || atkTarget.CurrentHp <= 0)
                {
                    CheckMonsterAndThisRadius();
                    if (monsterList.Count > 0)
                        SetAtkTarget();
                }

                if (atkTarget == null)
                {
                    PoolMgr.Instance().OnDisable(shootObj);
                    return;
                }

                if (shootObj == null)
                    Debug.LogError(this.CharacterName + "并没有发射的物体");
                else
                {
                    ShootObj shootObjComp = shootObj.GetComponent<ShootObj>();
                    if (shootObjComp == null)
                        shootObjComp = shootObj.AddComponent<ShootObj>();

                    shootObjList.Add(shootObjComp);
                    
                    Vector3 spawnPos = shootObjSpawnPosList[index].position;
                    shootObjComp.InitInfo(this, spawnPos, itemInfo.atkWallAttackMode, shootObjInfo, AtkType, atkTarget);

                    callBack?.Invoke(shootObj);
                }
            });
        }
    }

    /// <summary>
    /// 设置攻击目标
    /// </summary>
    void SetAtkTarget()
    {
        atkTarget = monsterList[0];
        switch (atkSelectMonsterType)
        {
            case E_CheckRadiusSelectMonster.Latest:

                AtkLatest();
                break;
            case E_CheckRadiusSelectMonster.LeastHp:

                AtkLeastHp();
                break;
        }

        switch (itemInfo.atkWallAttackMode)
        {
            //如果是直线或抛物线
            case E_AtkWallAttackMode.StraightLine:
            case E_AtkWallAttackMode.Parabola:

                //那么就得到攻击方向，然后旋转自身
                Vector3 direction = atkTarget.transform.position - this.transform.position;
                this.transform.rotation = Quaternion.LookRotation(direction + Vector3.up);

                SetSpawnPos();

                break;
        }
    }

    /// <summary>
    /// 最近的目标
    /// </summary>
    void AtkLatest()
    {
        for (int i = 1; i < monsterList.Count; i++)
        {
            float dis = Vector3.Distance(this.transform.position, atkTarget.transform.position);
            float newDis = Vector3.Distance(this.transform.position, monsterList[i].transform.position);

            if(newDis < dis)
            {
                atkTarget = monsterList[i];
            }
        }
    }

    /// <summary>
    /// 血量最少的目标
    /// </summary>
    void AtkLeastHp()
    {
        for (int i = 1; i < monsterList.Count; i++)
        {
            float hp = atkTarget.CurrentHp;
            float newHp = monsterList[i].CurrentHp;

            if (newHp < hp)
            {
                atkTarget = monsterList[i];
            }
        }
    }



    public override void AddElement(E_ElementStats elementStats, bool isChangeModel = true)
    {
        base.AddElement(elementStats,isChangeModel);

        if(isChangeModel)
        {
            //更改模型
            StartCoroutine(CreateNewModel());  
        }
    }

    /// <summary>
    /// 创建新模型
    /// </summary>
    IEnumerator CreateNewModel(bool isOn = true)
    {
        
        if (isOn)
        {
            yield return null;
            if (lvInfo.lvShowObjResPath != null)
            {
                string resPath = Consts.Res_AtkWall + lvInfo.lvShowObjResPath;
                wall.Cell.RemoveWall(wall.pos);
                SpawnMgr.Instance().UpdateWall(wall.Cell, wall.wallInfo, resPath, LevelMgr.Instance().wallParent, this);
            }
        }

    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(this.transform.position, AtkRadius);

        if(atkTarget != null)
            Gizmos.DrawLine(this.transform.position,atkTarget.transform.position);
    }
}
