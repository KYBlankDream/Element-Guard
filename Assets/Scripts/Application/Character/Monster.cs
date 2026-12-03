using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.VFX;

public abstract class Monster : Character
{
    protected MonsterInfo monsterInfo;

    public CellVector cellPos;
    Vector3 addYPos;

    public int currentIndex;//当前格子的索引值
    public Cell currentCell;//当前格子
    public Cell nextCell;//下一个格子
    public List<Cell> newCellList;//新的格子列表

    public int entrance;//哪个入口

    public float Shield { get; set;}//护盾
    Transform shieldObj;
    private ShieldVisualEffect shieldVisual;

    protected bool isMoveing;//是否正在移动
    protected bool isAtking;//正在攻击
    protected bool isDeath;//是否死亡


    public Rigidbody rb;
    public List<Transform> sonTranList;//所有子物体

    protected List<Material[]> oldMaterialsList = new List<Material[]>();


    //受伤音效
    protected string damageSoundName;
    protected int damageSoundNum;
    //死亡音效
    protected string deathSoundName;
    protected int deathSoundNum;


    public bool isEntangle;//是否被缠绕
    public bool isImmobilize;//是否被定身
    public bool isStun;//是否眩晕

    public float hpLossStorage;//血量损失存储值

    protected float finalDamage;


    List<Cell> atkCheckCellList = new List<Cell>();//攻击检测格子列表

    Character monsterTarget;//怪物目标
    Wall blockedTarget;//障碍目标


    public bool isCharm;//是否策反

    private bool hasMoveParam;
    private bool hasAtkParam;

    public override void Start()
    {
        base.Start();

        this.gameObject.SetLayer("Monster");

        sonTranList = this.transform.GetAllChild();


        rb = transform.GetComponent<Rigidbody>();
        if(rb == null)
            rb = transform.AddComponent<Rigidbody>();
        rb.useGravity = false;


        BoxCollider[] colls = transform.GetComponentsInChildren<BoxCollider>();
        for (int i = 0; i < colls.Length; i++)
        {
            colls[i].isTrigger = true;
        }
        if(colls.Length == 0)
            Debug.LogError(this.name + "没有包含碰撞体");


        shieldObj = this.transform.FindSon("护盾");
        if (shieldObj != null)
        {
            shieldVisual = shieldObj.GetComponent<ShieldVisualEffect>();
            if (shieldVisual == null)
                shieldVisual = shieldObj.gameObject.AddComponent<ShieldVisualEffect>();
            shieldVisual.Init();
            shieldObj.gameObject.SetActive(false);
        }

        if (animator != null)
        {
            foreach (var p in animator.parameters)
            {
                if (p.name == "Move" && p.type == AnimatorControllerParameterType.Bool)
                    hasMoveParam = true;
                else if (p.name == "Atk" && p.type == AnimatorControllerParameterType.Bool)
                    hasAtkParam = true;
            }
        }
    }

    public virtual void Update()
    {
        if(!this.gameObject.activeSelf)
            return;

        IsAtk();
        Move();
        SetAnimtor();
    }

    public List<GameObject> CompareSonObjCount(List<Transform> otherTranList,List<Transform> thisTranList)
    {
        
        List<GameObject> objList = new List<GameObject>();
        if(thisTranList.Count != otherTranList.Count)
        {
            int count = otherTranList.Count;

            for (int i = count - 1; i >=0; i--)
            {
                if (!thisTranList.Contains(otherTranList[i]))
                {
                    if (otherTranList[i] == null)
                        break;
                    objList.Add(otherTranList[i].gameObject);
                }
                else
                    break;
            }
        }
        return objList;
    }

    public virtual void Move()
    {

        //中间可能会有阻挡，不移动，进行攻击
        if(!IsCanMove || isAtking || isEntangle || isImmobilize || isStun || CurrentHp <= 0)
        {
            isMoveing = false;
            return;
        }

        
        this.transform.position = Vector3.MoveTowards(this.transform.position, nextCell.cellPos.GetVector3() + addYPos, CurrentMoveSpeed * Time.deltaTime);
        isMoveing = true;
        //如果到达下一个点，就接着得到下一个点
        if (IsInNextCell())
        {
            currentIndex++;

            SetNextVector();
        }
    }
    public void SetEntrance(int entrance)
    {
        this.entrance = entrance;
    }
    /// <summary>
    /// 需要初始化的数据
    /// </summary>
    public override void InitInfo()
    {
        //增加场上怪物数量
        LevelMgr.Instance().ChangeMonsterNum(1);

        IsCanMove = true;

        CharacterName = this.name;
        this.monsterInfo = DataMgr.Instance().GetMonsterInfo(CharacterName);
        //属性
        MaxHp = monsterInfo.hp;
        CurrentHp = MaxHp;

        MaxAtk = monsterInfo.atk;
        CurrentAtk = MaxAtk;

        MaxAtkSpeed = monsterInfo.atkSpeed;
        CurrentAtkSpeed = MaxAtkSpeed;  

        MaxDef = monsterInfo.def;
        CurrentDef = MaxDef;

        MaxMoveSpeed = monsterInfo.moveSpeed;
        CurrentMoveSpeed = MaxMoveSpeed;

        SellMoney = monsterInfo.sellMoney;

        damageSoundName = monsterInfo.damageSoundName;
        damageSoundNum = monsterInfo.damageSoundNum;
        deathSoundName = monsterInfo.deathSoundName;
        deathSoundNum = monsterInfo.deathSoundNum;


        currentCell = null;

        currentIndex = 0;

        //得到最短路径
        GetPath();

        //设置出生位置
        switch (monsterInfo.monsterType)
        {
            case E_MonsterType.Fly:
                addYPos = Vector3.up * 4;
                break;

            default:
                addYPos = Vector3.up;
                break;
            
        }
        this.transform.position = newCellList[0].cellPos.GetVector3() + addYPos;
        currentCell = newCellList[0];
        //设置下一个移动点
        SetNextVector();
    }
    public void GetPath()
    {
        //如果当前格子不是空的
        if (currentCell != null && !isCharm)
        {
            //就需要得到一个新的路径
            newCellList = LevelMgr.Instance().GetShortesPath(currentCell);
            if(newCellList == null)
            {
                Debug.Log("消失");
                Death();
                return;
            }    

            currentIndex = GetNewCurrentCellIndex();

            //然后设置下一个方向
            SetNextVector();
        }    
    }
    public void GetPath(CellVector endPos)
    {
        //如果当前格子不是空的
        if (currentCell != null && !isCharm)
        {
            //就需要得到一个新的路径
            newCellList = LevelMgr.Instance().GetShortesPath(currentCell, endPos);
            if (newCellList == null)
            {
                Debug.Log("消失");
                Death();
                return;
            }

            currentIndex = GetNewCurrentCellIndex();

            //然后设置下一个方向
            SetNextVector();
        }
    }

    /// <summary>
    /// 得到新的当前格子索引
    /// </summary>
    /// <returns></returns>
    int GetNewCurrentCellIndex()
    {
        //从新格子列表中找到 属于当前格子的索引
        for (int i = 0; i < newCellList.Count; i++)
        {
            if (newCellList[i].cellPos == currentCell.cellPos)
                return i;
        }
        return -1;
    }
    public Cell GetNextCell(int index)
    {
        //如果下一个格子超过列表了，就说明到结束点了
        if (index + 1 >= newCellList.Count)
        {
            //到达终点
            ReachEnd();
            EventEnterMgr.Instance().EventTrigger("怪物到达终点");
            return null;
        }
        //返回当前格子列表中的下一个格子
        return newCellList[index +1];
    }
    protected void SetNextVector()
    {
        nextCell = GetNextCell(currentIndex);

        //如果到终点
        if (nextCell == null)
            return;

        if (currentCell.X > nextCell.X)
            this.transform.rotation = Quaternion.AngleAxis(-90, Vector3.up);
        else if (currentCell.X < nextCell.X)
            this.transform.rotation = Quaternion.AngleAxis(90, Vector3.up);


        if (currentCell.Z < nextCell.Z)
            this.transform.rotation = Quaternion.AngleAxis(0, Vector3.up);
        else if (currentCell.Z > nextCell.Z)
            this.transform.rotation = Quaternion.AngleAxis(180, Vector3.up);
    }

    public virtual  bool IsInNextCell()
    {
        RaycastHit hit;
        if ( Physics.Raycast(this.transform.position + Vector3.up, Vector3.down,out hit, 100, 1 << LayerMask.NameToLayer("Cell")))
        {
            //如果检测到的格子不是当前的格子了，就移除格子的怪物
            if (currentCell!= null && hit.transform.GetComponent<Cell>() != currentCell)
                currentCell.RemoveMonster(this);

            //然后设置当前格子为现在检测到的格子
            currentCell = hit.transform.GetComponent<Cell>();
            currentCell.AddMonster(this);
            //格子位置 = 碰撞到物体的格子位置
            cellPos = currentCell.cellPos;

            if (cellPos == nextCell.cellPos && Vector3.Distance(this.transform.position,cellPos.GetVector3()+addYPos) <= 0.05f)
            {
                return true;
            }
        }
        return false;
    }

    public virtual void SetAnimtor()
    {
        if (animator == null)
            return;
        if (hasMoveParam && animator.GetBool("Move") != isMoveing)
            animator.SetBool("Move", isMoveing);
        if (hasAtkParam && animator.GetBool("Atk") != isAtking)
            animator.SetBool("Atk", isAtking);
    }

    /// <summary>
    /// 到达终点
    /// </summary>
    public void ReachEnd()
    {
        LevelMgr.Instance().ChangeHp(-1);
        if (buffHandler != null)
            buffHandler.ClearBuff();
        PoolMgr.Instance().OnDisable(this.gameObject);
    }


    public void ChangeShield(float shield)
    {
        this.Shield = Mathf.Max(0f, this.Shield + shield);
        if (shieldObj != null)
        {
            bool active = Shield > 0;
            shieldObj.gameObject.SetActive(active);
            if (active && shieldVisual != null)
            {
                if (shield > 0)
                    shieldVisual.OnShieldGain();
                else if (shield < 0)
                    shieldVisual.OnShieldHit();
            }
        }
    }
    /// <summary>
    /// 改变血量
    /// </summary>
    /// <param name="hp">生命值</param>
    /// <param name="defPenetration">穿甲百分比</param>
    /// <param name="shieldExtraDamage">护盾额外伤害(倍率)</param>
    /// <param name="isPercentOrValue">百分比还是具体值</param>
    /// <param name="isMaxOrCurrent">最大还是当前</param>
    /// <param name="isTriggerAnimation">是否触发动画</param>
    public override void ChangeHp(float hp, bool isPercentOrValue, bool isMaxOrCurrent, bool isTriggerAnimation,bool isHasSound = true,float defPenetration = 0,float shieldExtraDamage = 0)
    {
        float damage = 0;//原始伤害
        //改变血量
        if (isPercentOrValue)
        {
            if (isMaxOrCurrent)
            {
                damage += MaxHp * hp;
            }
            else
            {
                damage += CurrentHp * hp;
            }

        }
        else
        {
            damage += hp;
        }
        if (damage > 0)
        {
            // 正值：治疗（直接加生命值，不受护甲影响）
            CurrentHp = Mathf.Min(CurrentHp + damage, MaxHp);
            return;
        }

        damage = -damage;

        damage *= (1 + normalExtraDamage);

        // 计算穿甲后的护甲值
        float reducedDef = CurrentDef * (1 - defPenetration);
        //伤害 - 穿甲之后的护甲值  得到的最终值
        finalDamage = Mathf.Max(1, damage -reducedDef);

        //如果被定身，血量损失存储就累计
        if (isImmobilize)
            hpLossStorage += finalDamage;


        //判断是否有护盾
        if (Shield > 0)
        {
            //护盾伤害 = 最后伤害 * 护盾额外伤害
            float shieldDamage = finalDamage * (1 + shieldExtraDamage);

            //如果护盾伤害 >= 护盾值
            if (shieldDamage >= Shield)
            {
                // 护盾被打破，溢出伤害作用到生命值
                float overflowDamage = shieldDamage - Shield;
                
                CurrentHp -= overflowDamage;
            }
            ChangeShield(-shieldDamage);
        }
        else
        {
            //没有护盾，直接扣除血
            CurrentHp -= finalDamage;
        }

        //受伤动画
        if(isTriggerAnimation)
        {
            ChangeMaterial(new Color(1, 120f / 255f, 120f / 255f),0.1f);
        }

        //如果是受伤，才播放受伤音效
        if (isHasSound && hp < 0 && CurrentHp > 0)
        {
            //受伤音效
            //MusicMgr.Instance().PlaySound("Monster/" + damageSoundName, damageSoundNum);
        }


        //如果血量小于等于 0 那么执行怪物死亡事件
        if (CurrentHp <= 0)
            Death();
    }


    public override void ChangeAtk(float atk, bool isPercentOrValue, bool isMaxOrCurrent)
    {

    }

    public override float ChangeAtkSpeed(float atkSpeed, bool isPercentOrValue, bool isMaxOrCurrent)
    {
        Debug.LogError("不能进入这里，虚方法那里要删除");
        return 0;
    }

    public override void ChangeDef(float def, bool isPercentOrValue, bool isMaxOrCurrent)
    {
        float change = isPercentOrValue
            ? (isMaxOrCurrent ? MaxDef : CurrentDef) * def
            : def;

        CurrentDef = Mathf.Clamp(CurrentDef + change, 0, MaxDef);
    }

    public override void ChangeMoveSpeed(float moveSpeed, bool isPercentOrValue, bool isMaxOrCurrent)
    {
        if(isPercentOrValue)
        {
            this.CurrentMoveSpeed = this.CurrentMoveSpeed * (1 - moveSpeed);
        }
        else
            this.CurrentMoveSpeed += moveSpeed;
    }

    public override void ChangeMaxHp(float maxHp, bool isPercentOrValue, bool isMaxOrCurrent)
    {

    }

    public override void ChangeMaxAtk(float maxAtk, bool isPercentOrValue, bool isMaxOrCurrent)
    {

    }

    public override void ChangeMaxAtkSpeed(float maxAtkSpeed, bool isPercentOrValue, bool isMaxOrCurrent)
    {

    }

    public override void ChangeMaxDef(float maxDef, bool isPercentOrValue, bool isMaxOrCurrent)
    {

    }

    public override void ChangeMaxMoveSpeed(float maxMoveSpeed, bool isPercentOrValue, bool isMaxOrCurrent)
    {

    }


    public override void ChangeSellMoney(float sellMoney, bool isPercentOrValue, bool isMaxOrCurrent)
    {

    }


    public void IsAtk()
    {
        if (monsterInfo.atkDis <= 0)
            return;

        atkCheckCellList.Clear();
        for (int i = 1; i <= monsterInfo.atkDis; i++)
        {
            if (newCellList == null || currentIndex + i >= newCellList.Count)
                break;
            atkCheckCellList.Add(newCellList[currentIndex + i]);
        }

        if (isCharm)
        {
            foreach (var item in atkCheckCellList)
            {
                if(item.monsterList.Count > 0)
                {
                    //说明有怪物,并且没有被策反魅惑，那么就要停下攻击
                    foreach (var monster in item.monsterList)
                    {
                        if (!monster.isCharm)
                        {
                            AtkMonster(monster);
                            break;
                        }
                    }
                }
                else
                {
                    isAtking = false;
                }
            }

        }
        else
        {
            //遇到障碍物和怪物都需要停下攻击
            foreach (var item in atkCheckCellList)
            {
                if (item.monsterList.Count > 0)
                {
                    //说明有怪物，并且需要判断是否被策反魅惑,如果被魅惑，那么就要停下攻击怪物
                    foreach (var monster in item.monsterList)
                    {
                        if (monster.isCharm)
                        {
                            AtkMonster(monster);
                        }
                    }
                }
                if (item.isBlockedByWall && item.wallList.Count >0)
                {
                    AtkBlocked(item.wallList[0]);
                }
                else
                {
                    isAtking = false;
                }
            }
        }
    }

    public void AtkMonster(Monster monster)
    {
        if (monster.CurrentHp <= 0)
            return;

        isAtking = true;
        monsterTarget = monster;
    }
    public void AtkBlocked(Wall wall)
    {
        isAtking = true;
        blockedTarget = wall;
    }
    public void AnimatorDamage()
    {
        if (monsterTarget != null)
            monsterTarget.ChangeHp(-this.CurrentAtk, false, false, false, false);
        if (blockedTarget != null)
            blockedTarget.ChangeHp(-this.CurrentAtk);
        isAtking = false;
    }


    public void SetLayer(int layer)
    {
        this.gameObject.layer = layer;
        foreach (var item in this.transform.GetAllChild())
        {
            item.gameObject.layer = layer;
        }
    }

    /// <summary>
    /// 更换材质
    /// </summary>
    public void ChangeMaterial(Color color,float time)
    {
        bool needSaveOriginal = oldMaterialsList.Count == 0;
        //更换材质
        for (int i = 0; i < renderers.Length; i++)
        {
            if (needSaveOriginal)
                oldMaterialsList.Add(renderers[i].materials);

            // 护盾本身有独立的受击闪白效果，不参与本体受击变红材质替换
            if (shieldObj != null && renderers[i].transform.IsChildOf(shieldObj))
                continue;

            Material[] materials = new Material[renderers[i].materials.Length];

            for (int j = 0; j < materials.Length; j++)
            {
                materials[j] = new Material(renderers[i].materials[j]);
                if (materials[j].HasProperty("_Color"))
                {
                    Color orig = renderers[i].materials[j].color;
                    materials[j].color = new Color(color.r, color.g, color.b, orig.a);
                }
            }
            renderers[i].materials = materials;
        }
        //恢复材质
        StartCoroutine(YieldResetMaterial(time));
    }

    /// <summary>
    /// 受伤延迟恢复材质
    /// </summary>
    /// <returns></returns>
    IEnumerator YieldResetMaterial(float time)
    {
        yield return new WaitForSeconds(time);
        ResetMaterial();
    }
    void ResetMaterial()
    {
        if (oldMaterialsList.Count <= 0)
            return;
        for (int i = 0; i < renderers.Length; i++)
        {
            if (shieldObj != null && renderers[i].transform.IsChildOf(shieldObj))
                continue;
            renderers[i].materials = oldMaterialsList[i];
        }
    }

    /// <summary>
    /// 需子集重写死亡
    /// </summary>
    public virtual void Death()
    {
        if (isDeath)
            return;
        isDeath = true;

        IsCanMove = false;
        animator.SetTrigger("Death");

        int ran = Random.Range(0, 2);
        //播放死亡动画
        animator.SetFloat("DeathRandom", ran);

        //死亡音效
        MusicMgr.Instance().PlaySound("Monster/"+deathSoundName, deathSoundNum);

        //系统+钱
        LevelMgr.Instance().ChangeMoney(SellMoney);
        //成就
        //等等

        StartCoroutine(YieldDestroy());
    }

    public override void OnDisable()
    {
        base.OnDisable();
        //需要重置的属性

        //怪物所属的格子移除自己
        if (currentCell != null)
            currentCell.RemoveMonster(this);

        //恢复材质
        ResetMaterial();
        //恢复层级
        SetLayer(LayerMask.NameToLayer("Monster"));

        //动画重置
        if (animator != null)
            animator.Rebind();
        //怪物数量-1
        LevelMgr.Instance().ChangeMonsterNum(-1);

        //播放死亡特效
        DeathEffect();

        //清除元素
        ClearElement();

        MonsterMgr.Instance().RemoveMonster(this);

        // 重置护盾与所有异常状态，防止对象池复用时串台
        Shield = 0;
        if (shieldObj != null)
            shieldObj.gameObject.SetActive(false);
        isCharm = false;
        isStun = false;
        isEntangle = false;
        isImmobilize = false;
        isAtking = false;
        isMoveing = false;
        normalExtraDamage = 0;
        hpLossStorage = 0;
        blockedTarget = null;
        monsterTarget = null;
        isDeath = false;
    }

    protected virtual void DeathEffect()
    {
        PoolMgr.Instance().OnEnter(Consts.Res_Effect_Death, (obj) =>
        {
            if (this == null)
            {
                PoolMgr.Instance().OnDisable(obj);
                return;
            }
            Effect effectComp = obj.transform.GetComponent<Effect>();
            if (effectComp == null)
                effectComp = obj.transform.AddComponent<Effect>();

            effectComp.SetSpawnPos(this.transform.position);
        });
    }

    IEnumerator YieldDestroy()
    {
        yield return new WaitForSeconds(2);

        //先把buff移除，否则Buff在回归对象池时会报错
        buffHandler.ClearBuff();
        //隐藏该怪物
        PoolMgr.Instance().OnDisable(this.gameObject);
    }


    /// <summary>
    /// 移动时前方是否检测到方块
    /// </summary>
    /// <param name="oneCheckDis">第一个方块检测位置</param>
    /// <param name="twoCheckDis">第二个方块检测位置，这个如果检测到就不执行</param>
    /// <param name="tran">就是自己的Transform</param>
    /// <param name="callBack">需要委托的内容</param>
    public virtual void MoveRayCheckCube(float oneCheckDis,float twoCheckDis,Transform tran, UnityAction<Wall> callBack)
    {
        Ray ray;
        RaycastHit hit;
        RaycastHit[] rays;

        ray = new Ray(tran.position + Vector3.up * 0.5f, tran.forward);

        if (Physics.Raycast(ray, out hit, oneCheckDis, 1 << LayerMask.NameToLayer("Wall")))
        {
            Wall wallComp = hit.collider.gameObject.GetComponent<Wall>();
            if (wallComp.isCanDestroy || !wallComp.Cell.isUpdateActiveArea || wallComp.Cell.wallList.Count != 1 || wallComp.hp > 0)
                return;

            rays = Physics.RaycastAll(ray, twoCheckDis, 1 << LayerMask.NameToLayer("Wall"));

            if (rays.Length <= 1)
            {
                callBack?.Invoke(wallComp);
            }
        }
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(this.transform.position + Vector3.up, this.transform.position + Vector3.up + Vector3.down * 100);
    }
}
