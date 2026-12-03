using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Xml.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class ShootObj : MonoBehaviour
{
    ShootObjInfo shootObjInfo;

    Monster target;//目标
    List<Monster> singleMonsterList = new List<Monster>();
    Vector3 targetAtkPos;//目标位置

    E_AtkWallAttackMode atkWallAttackMode;//哪种攻击方式

    // 抛物线相关变量
    Vector3 parabolaStartPos;  // 抛物线起点
    Vector3 parabolaEndPos;    // 抛物线终点
    float parabolaHeight;      // 抛物线高度
    float parabolaDuration;    // 飞行总时间
    float parabolaTimer;       // 当前飞行时间


    Vector3 ve;//攻击塔的位置和自身的Y一起的坐标
    Vector3 spawnPos;
    Vector3 moveDirection;//移动方向

    BoxCollider coll;

    AtkWall atkWall;

    List<I_AttackType> attackTypeList = new List<I_AttackType>();
    E_AtkWallAttackType attackType;

    SingleAttackType singleAttackType;
    RadiusAttackType radiusAttackType;


    Vector3 atkRadius;//自动攻击范围

    float atk;//攻击力

    float radiusAtkRadius;//范围攻击的范围
    float radiusAtkDamageCutDown;//伤害衰减
    float radiusAtkDamageUp;//范围攻击的伤害提升
    float radiusDamage;//范围伤害

    float currentPenetrationNum;//当前穿透次数
    float penetrationNum;//穿透次数

    int currentCatapultNum;//当前弹射次数
    int catapultNum;//弹射次数
    float catapultRadius;//弹射范围
    bool isEnterCatapult;//是否进入弹射


    List<Monster> radiusMonsterList = new List<Monster>();//范围的怪物列表获取

    List<Monster> allHitMonsterList = new List<Monster>();

    // 记录已处理的命中数量，避免穿透子弹重复触发旧目标。
    int processedAfterHitCount;//所有受伤怪物

    public UnityAction hitAction;//攻击到目标之后执行的方法

    private void Awake()
    {
        singleAttackType = new SingleAttackType();
        radiusAttackType = new RadiusAttackType();
    }

    private void Start()
    {
        coll = GetComponent<BoxCollider>();
        if (coll == null)
            coll = this.AddComponent<BoxCollider>();
        if (!coll.isTrigger)
            coll.isTrigger = true;
    }

    public void InitInfo(AtkWall atkWall,Vector3 spawnPos,E_AtkWallAttackMode atkWallAttackMode, ShootObjInfo shootObjInfo, E_AtkWallAttackType attackType, Monster target = null)
    {
        this.atkWall = atkWall;
        allHitMonsterList.Clear();
        singleMonsterList.Clear();
        radiusMonsterList.Clear();
        attackTypeList.Clear();
        processedAfterHitCount = 0;
        currentPenetrationNum = 0;
        currentCatapultNum = 0;
        isEnterCatapult = false;
        hitAction = null;
        this.spawnPos = spawnPos;
        this.transform.position = spawnPos;
        this.atkWallAttackMode = atkWallAttackMode;
        this.shootObjInfo = shootObjInfo;
        this.attackType = attackType;
        this.target = target;

        SetAtkType();
        atk = atkWall.CurrentAtk * atkWall.GetAttackDamageMultiplier();
        radiusAtkRadius = atkWall.lvInfo.radiusAtkRadius;
        radiusAtkDamageCutDown = atkWall.lvInfo.radiusAtkDamageCutDown;
        radiusAtkDamageUp = atkWall.lvInfo.radiusAtkDamageUp;

        penetrationNum = atkWall.lvInfo.penetrationNum;

        catapultNum = atkWall.lvInfo.catapultNum;
        catapultRadius = atkWall.lvInfo.catapultRadius;

        switch (atkWallAttackMode)
        {

            case E_AtkWallAttackMode.Parabola:
                //目标攻击位置 = 目标位置+目标自身的一半高度
                targetAtkPos = target.transform.position + Vector3.up * (GetObjHeight(target.transform) / 2);

                parabolaStartPos = this.transform.position;

                // 根据飞行速度和距离计算总时间
                float distance = Vector3.Distance(parabolaStartPos, targetAtkPos);
                float flySpeed = Mathf.Max(shootObjInfo.flySpeed, 0.1f);
                parabolaDuration = Mathf.Max(distance / flySpeed, 0.05f);

                // 轻量提前量预判：目标移动时沿前进方向补偿落点，减少打高速怪落空
                Vector3 leadOffset = Vector3.zero;
                if (target.IsCanMove && target.nextCell != null)
                {
                    Vector3 moveDir = target.nextCell.cellPos.GetVector3() - target.transform.position;
                    moveDir.y = 0f;
                    if (moveDir.sqrMagnitude > 0.01f)
                    {
                        float leadDist = Mathf.Min(parabolaDuration * target.CurrentMoveSpeed * 0.55f, 1.2f);
                        leadOffset = moveDir.normalized * leadDist;
                    }
                }
                parabolaEndPos = targetAtkPos + leadOffset;

                // 设置抛物线高度（可配置或固定值）
                parabolaHeight = this.transform.position.y + 1f; // 根据需求调整
                parabolaTimer = 0f;
                break;
        }


        this.transform.rotation = atkWall.transform.rotation;
        moveDirection = this.transform.forward;

        ve = new Vector3(atkWall.transform.position.x, spawnPos.y, atkWall.transform.position.z);
    }

    /// <summary>
    /// 当前目标死亡或失活时，尝试从发射塔射程内切换最近的存活目标
    /// </summary>
    private Monster FindFallbackTarget()
    {
        if (atkWall == null || atkWall.monsterList == null || atkWall.monsterList.Count == 0)
            return null;

        Monster best = null;
        float bestDist = float.MaxValue;
        for (int i = 0; i < atkWall.monsterList.Count; i++)
        {
            Monster m = atkWall.monsterList[i];
            if (m == null || !m.gameObject.activeSelf || m.CurrentHp <= 0)
                continue;
            if (singleMonsterList.Contains(m))
                continue;

            float d = Vector3.Distance(this.transform.position, m.transform.position);
            if (d < bestDist)
            {
                bestDist = d;
                best = m;
            }
        }
        return best;
    }

    private void Update()
    {
        YieldDestroy();

        bool isParabola = atkWallAttackMode == E_AtkWallAttackMode.Parabola;
        bool isStraightLine = atkWallAttackMode == E_AtkWallAttackMode.StraightLine;

        if (!isParabola && target != null && (!target.gameObject.activeSelf || target.CurrentHp <= 0))
        {
            if (isStraightLine)
            {
                // 直线子弹（如机枪射手连发）原目标死亡后不直接消失：优先切下一个存活目标，没有则沿原方向飞出射程
                target = FindFallbackTarget();
            }
            else
            {
                PoolMgr.Instance().OnDisable(this.gameObject);
                return;
            }
        }

        if (target == null && !isParabola && !isStraightLine)
        {
            if ((attackType & E_AtkWallAttackType.Penetration) != 0)
            { }
            else
            {
                PoolMgr.Instance().OnDisable(this.gameObject);
                return;
            }
        }

        Move();

        // 失去目标后沿原方向继续飞行的直线子弹，飞出射程外再回收
        if (isStraightLine && target == null && atkWall != null)
        {
            if (Vector3.Distance(this.transform.position, ve) >= atkWall.AtkRadius + 1f)
            {
                PoolMgr.Instance().OnDisable(this.gameObject);
            }
        }
    }

    private void YieldDestroy()
    {
        switch (atkWallAttackMode)
        {
            //如果是以自身为单位
            case E_AtkWallAttackMode.SelfUnit:
                radiusOutlineDestroy();
                return;
        }
        //或者是穿透
        if ((attackType & E_AtkWallAttackType.Penetration) != 0)
        {
            radiusOutlineDestroy();
        }
    }
    /// <summary>
    /// 范围外移除自身
    /// </summary>
    void radiusOutlineDestroy()
    {
        if (atkWall == null)
        {
            PoolMgr.Instance().OnDisable(this.gameObject);
            return;
        }
        // 使用到发射塔的径向距离判定，避免高速或非正前方向子弹跳过 0.3f 判定点导致永不回收
        if (Vector3.Distance(this.transform.position, ve) >= atkWall.AtkRadius + 0.5f)
            PoolMgr.Instance().OnDisable(this.gameObject);
    }

    private void Move()
    {
        switch (atkWallAttackMode)
        {
            case E_AtkWallAttackMode.StraightLine:
                if (target == null)
                {
                    if (moveDirection == Vector3.zero)
                        moveDirection = this.transform.forward;
                    break;
                }

                //目标攻击位置 = 目标位置+目标自身的一半高度
                targetAtkPos = target.transform.position + Vector3.up * GetObjHeight(target.transform);

                moveDirection = (targetAtkPos - this.transform.position).normalized;
                break;
            case E_AtkWallAttackMode.SelfUnit:
                moveDirection = this.transform.forward;
                break;
            case E_AtkWallAttackMode.Parabola:
                // 抛物线投掷物即使原目标途中死亡或走开，也落到终点并触发范围结算
                parabolaTimer += Time.deltaTime;

                float t = Mathf.Clamp01(parabolaTimer / parabolaDuration);

                Vector3 currentPos = CalculateParabolaPosition(
                    parabolaStartPos,
                    parabolaEndPos,
                    parabolaHeight,
                    t
                );

                transform.position = currentPos;

                if (t >= 1f)
                {
                    OnParabolaLand();
                    PoolMgr.Instance().OnDisable(this.gameObject);
                }
                return;

        }

        this.transform.Translate(moveDirection * shootObjInfo.flySpeed * Time.deltaTime, Space.World);
    }


    // 抛物线位置计算公式
    private Vector3 CalculateParabolaPosition(Vector3 start, Vector3 end, float height, float t)
    {
        // 水平方向线性插值
        Vector3 horizontalPos = Vector3.Lerp(start, end, t);

        // 垂直方向抛物线插值
        float yOffset = Mathf.Sin(t * Mathf.PI) * height;

        return new Vector3(
            horizontalPos.x,
            horizontalPos.y + yOffset,
            horizontalPos.z
        );
    }



    void SetAtkType()
    {
        if ((attackType & E_AtkWallAttackType.Single) != 0 && !attackTypeList.Contains(singleAttackType))
            attackTypeList.Add(singleAttackType);
        if ((attackType & E_AtkWallAttackType.Radius) != 0 && !attackTypeList.Contains(radiusAttackType))
            attackTypeList.Add(radiusAttackType);
    }

    /// <summary>
    /// 抛物线到达落点但未直接撞到目标时，在落点触发范围溅射结算
    /// </summary>
    private void OnParabolaLand()
    {
        if ((attackType & E_AtkWallAttackType.Radius) == 0 || atkWall == null)
            return;

        SkillDamage(E_SkillTriggerType.OnBeforeHit);

        Collider[] collider = Physics.OverlapSphere(this.transform.position, radiusAtkRadius, 1 << LayerMask.NameToLayer("Monster"));
        radiusMonsterList = atkWall.FindMonsterOrAtkWall<Monster>(collider);

        if (radiusMonsterList.Count > 0)
        {
            WatermelonPitcher wp = atkWall as WatermelonPitcher;
            bool wasPowerfulMelon = wp != null && wp.isPowerfulMelon;
            if (wasPowerfulMelon)
            {
                foreach (var item in radiusMonsterList)
                    item.normalExtraDamage += 4f;
            }

            RadiusDamage();

            if (hitAction != null)
                hitAction.Invoke();

            SkillDamage(E_SkillTriggerType.OnAfterHit);

            if (wasPowerfulMelon)
            {
                wp.isPowerfulMelon = false;
                foreach (var item in radiusMonsterList)
                {
                    item.normalExtraDamage -= 4f;
                    item.ChangeDef(-item.CurrentDef, false, false);
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (atkWall == null)
        {
            PoolMgr.Instance().OnDisable(this.gameObject);
            return;
        }

        Monster monsterComp = other.GetComponentInParent<Monster>();
        if (monsterComp == null || monsterComp.CurrentHp <= 0)
            return;

        SkillDamage(E_SkillTriggerType.OnBeforeHit);

        Collider[] collider = Physics.OverlapSphere(this.transform.position, radiusAtkRadius, 1 << LayerMask.NameToLayer("Monster"));
        radiusMonsterList = atkWall.FindMonsterOrAtkWall<Monster>(collider);

        WatermelonMark watermelonMask = null;
        if (atkWall is WatermelonPitcher)
        {
            WatermelonPitcherBefore(ref watermelonMask, monsterComp);
        }



        for (int i = 0; i < attackTypeList.Count; i++)
        {
            attackTypeList[i].Damage(this, monsterComp);
        }
        if(hitAction != null)
            hitAction.Invoke();

        //技能伤害判断
        SkillDamage(E_SkillTriggerType.OnAfterHit);
        //Debug.Log(this.name +"---"+ target.CharacterName +"---" + target.CurrentHp);

        if (atkWall is WatermelonPitcher)
        {
            WatermelonPitcherAfter(watermelonMask, monsterComp);
        }
    }

    void WatermelonPitcherBefore(ref WatermelonMark watermelonMask, Monster monsterComp)
    {
        WatermelonPitcher wp = (atkWall as WatermelonPitcher);

        //判断西瓜标记
        watermelonMask = monsterComp.GetComponent<WatermelonMark>();
        if (watermelonMask != null)
            monsterComp.normalExtraDamage += 0.5f;

        //判断是否木质化敌人
        if (wp.isLignification)
        {
            monsterComp.ChangeMoveSpeed(-0.2f, true, true);
            wp.lignificationCurrentNum++;
            if (wp.lignificationCurrentNum > wp.lignificationCount)
            {
                wp.isLignification = false;
                wp.lignificationValue = 0;
            }

        }

        //判断是否是强力瓜
        if (wp.isPowerfulMelon)
        {
            foreach (var item in radiusMonsterList)
            {
                if (item != monsterComp)
                    item.normalExtraDamage += 4;
            }
            monsterComp.normalExtraDamage += 4f;
        }
    }
    void WatermelonPitcherAfter(WatermelonMark watermelonMask, Monster monsterComp)
    {
        //判断西瓜标记
        if (watermelonMask != null)
            monsterComp.normalExtraDamage -= 0.5f;

        //判断是否是强力瓜
        if ((atkWall as WatermelonPitcher).isPowerfulMelon)
        {
            (atkWall as WatermelonPitcher).isPowerfulMelon = false;
            foreach (var item in radiusMonsterList)
            {
                if (item != monsterComp)
                {
                    item.normalExtraDamage -= 4;
                    //并且护甲清0
                    item.ChangeDef(-item.CurrentDef, false, false);
                }
            }
            monsterComp.normalExtraDamage -= 4f;
            //并且护甲清0
            monsterComp.ChangeDef(-monsterComp.CurrentDef, false, false);
        }
    }

    public void SingleDamage(Monster monsterComp)
    {
        if (monsterComp == null || monsterComp.CurrentHp <= 0)
            return;

        // 先做已命中去重，防止穿透/弹射在碰撞体内重复扣血
        if (singleMonsterList.Contains(monsterComp))
            return;

        switch (atkWallAttackMode)
        {
            case E_AtkWallAttackMode.SelfUnit:
                target = monsterComp;
                break;
        }

        if ((attackType & E_AtkWallAttackType.Penetration) != 0 ||
            (atkWallAttackMode == E_AtkWallAttackMode.StraightLine && target == null))
            target = monsterComp;

        if (target != monsterComp)
            return;

        singleMonsterList.Add(monsterComp);
        target.ChangeHp(-atk, false, false, true, true, atkWall.defPenetration);
        MusicMgr.Instance().PlaySound(Consts.Res_Sound_ShootObj + shootObjInfo.soundName);

        // 所有受伤怪物列表添加
        allHitMonsterList.Add(monsterComp);

        // 范围伤害去重
        if (radiusMonsterList.Contains(monsterComp))
            radiusMonsterList.Remove(monsterComp);

        bool hasPenetration = (attackType & E_AtkWallAttackType.Penetration) != 0;
        bool hasCatapult = (attackType & E_AtkWallAttackType.Catapult) != 0;

        if (hasCatapult)
        {
            target = null;
            CatapultDamage();
            if (!isEnterCatapult || target == null)
                PoolMgr.Instance().OnDisable(this.gameObject);
        }
        else if (hasPenetration && currentPenetrationNum < penetrationNum)
        {
            currentPenetrationNum++;
            target = null;
        }
        else
        {
            PoolMgr.Instance().OnDisable(this.gameObject);
        }
    }

    /// <summary>
    /// 范围伤害
    /// </summary>
    public void RadiusDamage()
    {
        foreach (Monster monster in radiusMonsterList)
        {
            if (singleMonsterList.Contains(monster))
                continue;
            radiusDamage = atk * (1- radiusAtkDamageCutDown) * (1+radiusAtkDamageUp);
            //这里范围伤害最好用配置
            monster.ChangeHp(-radiusDamage, false,false,true,true, atkWall.defPenetration);//范围伤害
            MusicMgr.Instance().PlaySound(Consts.Res_Sound_ShootObj + shootObjInfo.soundName);
            //所有受伤怪物列表添加
            allHitMonsterList.Add(monster);
        }

    }
    /// <summary>
    /// 弹射
    /// </summary>
    /// <param name="monsterComp"></param>
    public void CatapultDamage()
    {
        if (atkWall == null || catapultNum <= 0 || currentCatapultNum >= catapultNum)
        {
            isEnterCatapult = false;
            target = null;
            return;
        }

        Collider[] coll = Physics.OverlapSphere(this.transform.position, catapultRadius, 1 << LayerMask.NameToLayer("Monster"));
        List<Monster> catapultMonsterList = atkWall.FindMonsterOrAtkWall<Monster>(coll);
        Monster nextTarget = null;
        float bestDist = float.MaxValue;

        for (int j = 0; j < catapultMonsterList.Count; j++)
        {
            Monster candidate = catapultMonsterList[j];
            if (candidate == null || candidate.CurrentHp <= 0 || singleMonsterList.Contains(candidate))
                continue;

            float d = Vector3.Distance(this.transform.position, candidate.transform.position);
            if (d < bestDist)
            {
                bestDist = d;
                nextTarget = candidate;
            }
        }

        if (nextTarget != null)
        {
            isEnterCatapult = true;
            currentCatapultNum++;
            target = nextTarget;
        }
        else
        {
            isEnterCatapult = false;
            target = null;
        }
    }




    /// <summary>
    /// 攻击之后附带的技能内容
    /// </summary>
    void SkillDamage(E_SkillTriggerType skillTriggerType)
    {
        if (atkWall == null)
            return;

        if (skillTriggerType != E_SkillTriggerType.OnAfterHit)
        {
            atkWall.UsePassivitySkill(skillTriggerType, allHitMonsterList);
            return;
        }

        // 每次命中只把本轮新增目标交给技能，防止穿透时重复追加伤害。
        int startIndex = Mathf.Clamp(processedAfterHitCount, 0, allHitMonsterList.Count);
        List<Monster> newlyHitMonsters = allHitMonsterList.GetRange(
            startIndex,
            allHitMonsterList.Count - startIndex
        );
        processedAfterHitCount = allHitMonsterList.Count;
        atkWall.UsePassivitySkill(skillTriggerType, newlyHitMonsters);
    }



    //得到物体高度
    float GetObjHeight(Transform obj)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null)
        {
            Bounds bounds = renderer.bounds;
            return bounds.size.y / 2f;
        }

        // 如果有子物体，递归计算
        float halfHeight = 0f;
        foreach (Transform child in obj)
        {
            halfHeight = Mathf.Max(halfHeight, GetObjHeight(child));
        }
        return halfHeight;
    }



    private void OnDisable()
    {
        singleMonsterList.Clear();
        allHitMonsterList.Clear();
        radiusMonsterList.Clear();
        currentPenetrationNum = 0;
        currentCatapultNum = 0;
        isEnterCatapult = false;
        hitAction = null;
        target = null;
    }
}
