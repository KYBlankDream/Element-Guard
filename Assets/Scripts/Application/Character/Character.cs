using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Events;

public class Character : MonoBehaviour
{


    public string CharacterName { get; set; }
    public int Id { get; set; }

    private int type;
    [HideInEditor]
    public int Type { get { return type; } }
    [HideInEditor]
    public float AtkRadius { get; set; }//攻击范围
    public E_AtkWallAttackType AtkType { get; set; }//攻击类型

    private Element element;
    public Element Element => element;

    public float defPenetration;//穿甲百分比
    public float shieldExtraDamage;//存在护盾时的额外伤害
    public float normalExtraDamage;//正常情况的额外伤害

    [DisplayName("购买或升级需要的金币")]
    public float BuyMoney { get; set; }
    [DisplayName("出售的金币")]
    public float SellMoney { get; set; }
    [DisplayName("当前血量")]
    public float CurrentHp { get;set; }
    [DisplayName("最大血量")]
    public float MaxHp { get; set; }
    [DisplayName("当前攻击力")]
    public float CurrentAtk { get; set; }
    [DisplayName("最大攻击力")]
    public float MaxAtk { get; set; }
    [DisplayName("当前攻击速度")]
    public float CurrentAtkSpeed { get; set; }
    [DisplayName("最大攻击速度")]
    public float MaxAtkSpeed { get; set; }
    [DisplayName("当前防御力")]
    public float CurrentDef { get; set; }
    [DisplayName("最大防御力")]
    public float MaxDef { get; set; }
    [DisplayName("当前移动速度")]
    public float CurrentMoveSpeed { get; set; }
    [DisplayName("最大移动速度")]
    public float MaxMoveSpeed { get; set; }

    [HideInEditor]
    public bool IsCanMove { get; set; }
    [HideInEditor]
    public bool IsCanAtk { get; set; }

    /// <summary>
    /// 改变血量
    /// </summary>
    /// <param name="hp">生命值</param>
    /// <param name="defPenetration">穿甲百分比</param>
    /// <param name="shieldExtra">护盾额外伤害,默认为1</param>
    /// <param name="isPercentOrValue">百分比还是具体值</param>
    /// <param name="isMaxOrCurrent">最大还是当前</param>
    /// <param name="isTriggerAnimation">是否触发动画</param>
    public virtual void ChangeHp(float hp, bool isPercentOrValue, bool isMaxOrCurrent, bool isTriggerAnimation, bool isHasSound = true, float defPenetration = 0, float shieldExtraDamage = 0)
    {
        
    }

    public virtual void ChangeAtk(float atk, bool isPercentOrValue, bool isMaxOrCurrent)
    {
        if (isPercentOrValue)
        {
            CurrentAtk = CurrentAtk + CurrentAtk*atk ;
        }
        else
        {
            CurrentAtk = CurrentAtk + atk;
        }
    }

    /// <summary>
    /// 增加攻击速度
    /// </summary>
    /// <param name="atkSpeed"></param>
    /// <param name="isPercentOrValue"></param>
    /// <param name="isMaxOrCurrent"></param>
    /// <returns>返回增加的攻击速度</returns>
    public virtual float ChangeAtkSpeed(float atkSpeed, bool isPercentOrValue, bool isMaxOrCurrent)
    {
        float addAtkSpeed= atkSpeed;//增加的攻击速度
        if (isPercentOrValue)
            addAtkSpeed = CurrentAtkSpeed * atkSpeed;

        //CurrentAtkSpeed = Mathf.Clamp(CurrentAtkSpeed + addAtkSpeed,0f, MaxAtkSpeed);
        CurrentAtkSpeed = CurrentAtkSpeed + addAtkSpeed;
        return addAtkSpeed;
    }

    public virtual void ChangeAtkRadius(float radius) 
    { 
        AtkRadius += radius;
    }
    public virtual void ChangeAtkType(E_AtkWallAttackType type,bool isAddOrRemove = true)
    {
        
        if(isAddOrRemove)
        {
            
            if(((AtkType & type) != 0))
            {
                
            }
            //这是没有的情况
            else
            {
                AtkType |= type;
            }
        }
        else if(((AtkType & type) != 0))
            AtkType &= ~type;
    }

    public virtual void ChangeDef(float def, bool isPercentOrValue, bool isMaxOrCurrent)
    {

    }

    public virtual void ChangeMoveSpeed(float moveSpeed, bool isPercentOrValue  , bool isMaxOrCurrent)
    {
        
    }

    public virtual void ChangeMaxHp(float maxHp, bool isPercentOrValue, bool isMaxOrCurrent)
    {

    }

    public virtual void ChangeMaxAtk(float maxAtk, bool isPercentOrValue, bool isMaxOrCurrent)
    {

    }

    public virtual void ChangeMaxAtkSpeed(float maxAtkSpeed, bool isPercentOrValue, bool isMaxOrCurrent)
    {
        
    }

    public virtual void ChangeMaxDef(float maxDef, bool isPercentOrValue, bool isMaxOrCurrent)
    {

    }

    public virtual void ChangeMaxMoveSpeed(float maxMoveSpeed, bool isPercentOrValue, bool isMaxOrCurrent)
    {

    }

    public virtual void ChangeBuyMoney(float buyMoney, bool isPercentOrValue, bool isMaxOrCurrent)
    {

    }

    public virtual void ChangeSellMoney(float sellMoney, bool isPercentOrValue, bool isMaxOrCurrent)
    {

    }


    public virtual List<T> FindMonsterOrAtkWall<T>(Collider[] coll) where T : Character
    {
        List<T> characterList = new List<T>();

        if (coll.Length <= 0)
            return characterList;

        for (int i = 0; i < coll.Length; i++)
        {
            T character = coll[i].GetComponentInParent<T>();

            if (character == null || character.CurrentHp <= 0)
                continue;


            if (!characterList.Contains(character))
                characterList.Add(character);
        }
        return characterList;
    }











    public Animator animator;
    public Renderer[] renderers;
    public BuffHandler buffHandler;
    EffectTrigger effectTrigger;



    public ItemInfo itemInfo;
    public LvInfo lvInfo;

    public int currentLv;//当前等级

    public virtual void Awake()
    {
        AddFetterListener();

        animator = GetComponent<Animator>();
        if(animator == null)
            animator = this.AddComponent<Animator>();

        renderers = this.GetComponentsInChildren<Renderer>();

        buffHandler = GetComponent<BuffHandler>();
        if(buffHandler == null)
            buffHandler = this.AddComponent<BuffHandler>();

        effectTrigger = GetComponent<EffectTrigger>();
        if(effectTrigger == null)
            effectTrigger = this.AddComponent<EffectTrigger>();
    }

    public virtual void Start()
    {
        //数据初始
        CharacterName = this.name;
        itemInfo = DataMgr.Instance().GetItemInfo(CharacterName);
        if(itemInfo != null)
            Id = itemInfo.itemId;

        if (Id != 0)
            itemInfo = DataMgr.Instance().GetItemInfo(Id);

        if(itemInfo != null)
            UpgradeLv(false);
    }

    

    public virtual void InitInfo()
    {
        CharacterName = lvInfo.lvShowObjResPath == null ? lvInfo.characterName : lvInfo.lvShowObjResPath;
        MaxAtk = lvInfo.atk;
        MaxAtkSpeed = lvInfo.maxAtkSpeed;

        if (currentLv == 1)
        {
            CurrentAtk = MaxAtk;
            CurrentAtkSpeed = lvInfo.atkSpeed;

            AtkRadius = lvInfo.atkDis;
            AtkType = lvInfo.attackType;
        }
        else
        {
            ChangeAtk(lvInfo.atk,false,false);
            ChangeAtkSpeed(lvInfo.atkSpeed,false,false);
            ChangeAtkRadius(lvInfo.atkDis);
            ChangeAtkType(lvInfo.attackType);
            SkillMgr.Instance().RefreshSkill(this, currentLv);
        }
    }

    /// <summary>
    /// 升级
    /// </summary>
    public virtual void UpgradeLv(bool isOn)
    {
        currentLv++;

        if(element != null)
        {
            lvInfo = itemInfo.GetElementLvInfo(element.elementStatsList[0], currentLv);
        }
        else
        {
            lvInfo = itemInfo.GetLvInfo(currentLv);

            if (currentLv != 1)
            {
                LevelMgr.Instance().ChangeMoney(-itemInfo.GetLvInfo(currentLv).buyMoney);
            }
        }


        InitInfo();
        CharacterStatsPanel panel = UIMgr.Instance().GetPanel<CharacterStatsPanel>("CharacterStatsPanel");
        panel?.SetNameText();

        OnlyPassivityRelease();
    }



    Outline outline;
    public void SetOutline(bool isOn,bool isHasItemInfo = true)
    {
        if(outline == null)
            outline = new Outline();
        if(isHasItemInfo)
            outline.SetOutline(this.gameObject, isOn, itemInfo.tab);
        else
            outline.SetOutline(this.gameObject, isOn);
    }






    public void AtkRadiusShow( UnityAction<GameObject> callBack = null)
    {
        if(AtkRadius == 0)
            return;

        Vector3 pos = this.transform.position;

        PoolMgr.Instance().OnEnter(Consts.Res_Tip + "攻击范围", (obj) =>
        {
            obj.name = "攻击范围";

            obj.transform.position = pos + new Vector3(0, 0.1f, 0);

            GlowingFragmentController gfc =obj.GetComponent<GlowingFragmentController>();
            gfc.radius = AtkRadius;

            obj.transform.localScale = Vector3.one * AtkRadius;

            callBack?.Invoke(obj);
        });
    }


    #region 元素
    public bool IsHasElement()
    {
        if(element == null)
            return false;

        return element.IsHasElement();
    }
    public bool IsHasElement(E_ElementStats elementStats)
    {
        if(element == null)
            return false;
        return element.IsHasElement(elementStats);
    }

    public virtual void AddElement(E_ElementStats elementStats,bool isChangeModel = true)
    {
        this.element = this.transform.GetComponent<Element>();
        if(element == null)
            element = this.transform.AddComponent<Element>();
        element.AddElement(elementStats);

        if(this.gameObject.activeSelf)
            StartCoroutine(Yield(elementStats));
    }
    IEnumerator Yield(E_ElementStats elementStats)
    {
        yield return null;

        if (itemInfo != null)
        {
            lvInfo = itemInfo.GetElementLvInfo(elementStats, currentLv);
            InitInfo();
        }

    }

    public E_ElementStats GetFirstElementStats()
    {
        if (element == null)
            return E_ElementStats.None;

        return element.elementStatsList[0];
    }

    public List<E_ElementStats> GetElementStats()
    {
        if (element == null)
            return null;

        return element.GetElement();
    }

    public void RemoveElement(E_ElementStats elementStats)
    {
        if (element == null)
            return;

        element.RemoveElement(elementStats);
    }

    public void ClearElement()
    {
        if (element == null)
            return;

        element.ClearElement();
        Destroy(element);
    }
    #endregion


    #region 技能部分

    Dictionary<int, SkillInfo> initiactiveSkillDic = new Dictionary<int, SkillInfo>();
    Dictionary<int, SkillInfo> passivitySkillDic = new Dictionary<int, SkillInfo>();

    public List<SkillBase> skillBaseList = new List<SkillBase>();
    public Dictionary<int, SkillBase> initiactiveSkillBaseDic = new Dictionary<int, SkillBase>();
    public Dictionary<(int,E_ElementStats),SkillBase> initiactiveSkillBaseElementDic = new Dictionary<(int, E_ElementStats), SkillBase>();
    public Dictionary<int, SkillBase> passivitySkillBaseDic = new Dictionary<int, SkillBase>();
    public Dictionary<(int, E_ElementStats), SkillBase> passivitySkillBaseElementDic = new Dictionary<(int, E_ElementStats), SkillBase>();

    public List<SkillInfo> GetAllSkillInfo(bool isInitiactiveOrPassivity)
    {
        List<SkillInfo> allSkillInfoList = new List<SkillInfo>();
        initiactiveSkillDic = itemInfo.GetAllSkillInfo(true);
        passivitySkillDic = itemInfo.GetAllSkillInfo(false);

        initiactiveSkillDic = new Dictionary<int, SkillInfo>(
        initiactiveSkillDic.Where(kv => kv.Value.id != 0)
        );

        passivitySkillDic = new Dictionary<int, SkillInfo>(
            passivitySkillDic.Where(kv => kv.Value.id != 1)
        );


        if (isInitiactiveOrPassivity)
        {
            allSkillInfoList.AddRange(initiactiveSkillDic.Values);
        }
        else
        {
            allSkillInfoList.AddRange(passivitySkillDic.Values);
        }

        if (element != null)
        {
            List<SkillInfo> elementSkillInfoList = itemInfo.GetAllElementSkillInfo(element.elementStatsList[0], isInitiactiveOrPassivity);
            
            for (int i = 0; i < elementSkillInfoList.Count; i++)
            {
                if (elementSkillInfoList[i].id != 0 && elementSkillInfoList[i].id != 1)
                {
                    allSkillInfoList.Add(elementSkillInfoList[i]);
                }
            }
        }

        return allSkillInfoList;
    }

    /// <summary>
    /// 仅一次被动释放
    /// </summary>
    public void OnlyPassivityRelease()
    {
        if (currentLv == 1)
            UsePassivitySkill(E_SkillTriggerType.Only);
    }

    public bool UseInitiactiveSkill(int lv)
    {
        return initiactiveSkillBaseDic[lv].UseSkill(this);
    }
    public bool UseInitiactiveSkill(int lv,E_ElementStats element)
    {
        if(!initiactiveSkillBaseElementDic.ContainsKey((lv, element)))
        {
            return UseInitiactiveSkill(lv);
        }
        return initiactiveSkillBaseElementDic[(lv, element)].UseSkill(this);
    }

    public void UsePassivitySkill( E_SkillTriggerType skillTriggerType = E_SkillTriggerType.Normal,List<Monster> targetList = null)
    {
        int j = 0;
        for (int i = 0; i < passivitySkillBaseDic.Count; i++)
        {
            
            if (passivitySkillBaseDic.ContainsKey(j))
            {
                if (currentLv == passivitySkillBaseDic[j].skillInfo.needLv)
                {
                    skillTriggerType = passivitySkillBaseDic[j].skillInfo.skillTriggerType;
                    switch (skillTriggerType)
                    {
                        case E_SkillTriggerType.OnAtk:
                        case E_SkillTriggerType.OnAfterHit:
                        case E_SkillTriggerType.OnBeforeHit:
                        case E_SkillTriggerType.Normal:
                        case E_SkillTriggerType.OnEnterAtkRange:
                            if (passivitySkillBaseDic[j].skillInfo.skillTriggerType == skillTriggerType)
                            {
                                Debug.Log(
"触发对象:"
+ passivitySkillBaseDic[j].GetHashCode()
+ " value:"
+ (passivitySkillBaseDic[j] as TimeAtkSpeedUpSkill)
.timeAtkSpeedUpBuff.percentAndValue.value
);
                                passivitySkillBaseDic[j].UseSkill(this, targetList);
                            }
                                
                            break;
                        case E_SkillTriggerType.Only:
                            if (passivitySkillBaseDic[j].skillInfo.isOnlyRelease)
                                continue;
                            if (passivitySkillBaseDic[j].skillInfo.skillTriggerType == skillTriggerType)
                            {
                                passivitySkillBaseDic[j].UseSkill(this, targetList);
                                passivitySkillBaseDic[j].skillInfo.isOnlyRelease = true;
                            }
                            break;
                        case E_SkillTriggerType.Conditions:
                            if (passivitySkillBaseDic[j].skillInfo.skillTriggerType == skillTriggerType)
                                passivitySkillBaseDic[j].UseSkill(this);
                            break;
                    }
                }
            }
            else
                i--;

            j++;
        }

        if (Element == null)
            return;
        E_ElementStats element = Element.elementStatsList[0];
        if (element == E_ElementStats.None)
            return;

        int k = 0;
        for (int i = 0; i < passivitySkillBaseElementDic.Count; i++)
        {
            
            if (passivitySkillBaseElementDic.ContainsKey((k, element)))
            {
                if (currentLv >= passivitySkillBaseElementDic[(k, element)].skillInfo.needLv)
                {
                    skillTriggerType = passivitySkillBaseElementDic[(k, element)].skillInfo.skillTriggerType;
                    switch (skillTriggerType)
                    {
                        case E_SkillTriggerType.OnAtk:
                        case E_SkillTriggerType.OnAfterHit:
                        case E_SkillTriggerType.OnBeforeHit:
                        case E_SkillTriggerType.Normal:
                        case E_SkillTriggerType.OnEnterAtkRange:
                            if (passivitySkillBaseElementDic[(k, element)].skillInfo.skillTriggerType == skillTriggerType)
                                passivitySkillBaseElementDic[(k, element)].UseSkill(this, targetList);
                            break;
                        case E_SkillTriggerType.Only:
                            if (passivitySkillBaseElementDic[(k, element)].skillInfo.isOnlyRelease)
                                continue;
                            if (passivitySkillBaseElementDic[(k, element)].skillInfo.skillTriggerType == skillTriggerType)
                            {
                                passivitySkillBaseElementDic[(k, element)].UseSkill(this, targetList);
                                passivitySkillBaseElementDic[(k, element)].skillInfo.isOnlyRelease = true;
                            }
                            break;
                        case E_SkillTriggerType.Conditions:
                            if(passivitySkillBaseElementDic[(k, element)].skillInfo.skillTriggerType == skillTriggerType)
                                passivitySkillBaseElementDic[(k, element)].UseSkill(this);
                            break;
                    }
                }
            }
            else
                i--;

            k++;
        }
    }
    #endregion

    /// <summary>
    /// 得到当前等级的技能列表
    /// </summary>
    /// <param name="level"></param>
    /// <returns></returns>
    public List<SkillBase> GetSkill(int level)
    {
        List<SkillBase> result = new List<SkillBase>();

        foreach (var skill in skillBaseList)
        {
            if (skill.skillInfo.needLv == level)
            {
                result.Add(skill);
            }
            Debug.Log((skill as TimeAtkSpeedUpSkill).timeAtkSpeedUpBuff.percentAndValue.value);
        }

        return result;
    }


    #region 羁绊部分


    /// <summary>
    /// 添加羁绊事件
    /// </summary>
    public void AddFetterListener()
    {
        EventEnterMgr.Instance().AddListener("火羁绊", Fire);
        EventEnterMgr.Instance().AddListener("水羁绊", Water);
        EventEnterMgr.Instance().AddListener("木羁绊", Wood);
        EventEnterMgr.Instance().AddListener("土羁绊", Soil);
        EventEnterMgr.Instance().AddListener("毒羁绊", Poison);
        EventEnterMgr.Instance().AddListener("光羁绊", Light);
        EventEnterMgr.Instance().AddListener("暗羁绊", Dark);
        EventEnterMgr.Instance().AddListener("电羁绊", Electricity);
    }



    /// <summary>
    /// 火
    /// </summary>
    public virtual void Fire()
    {
        Debug.Log("火");
    }
    /// <summary>
    /// 水
    /// </summary>
    public virtual void Water()
    {
        
    }
    /// <summary>
    /// 木
    /// </summary>
    public virtual void Wood()
    {

    }
    /// <summary>
    /// 土
    /// </summary>
    public virtual void Soil()
    {

    }
    /// <summary>
    /// 毒
    /// </summary>
    public virtual void Poison()
    {

    }
    /// <summary>
    /// 光
    /// </summary>
    public virtual void Light()
    {

    }
    /// <summary>
    /// 暗
    /// </summary>
    public virtual void Dark()
    {

    }
    /// <summary>
    /// 电
    /// </summary>
    public virtual void Electricity()
    {

    }

    #endregion




    public virtual void OnDisable()
    {
        if (EventEnterMgr.Instance().IsHasNameEvent("火羁绊", Fire))
        {
            EventEnterMgr.Instance().RemoveListener("火羁绊", Fire);
            EventEnterMgr.Instance().RemoveListener("水羁绊", Water);
            EventEnterMgr.Instance().RemoveListener("木羁绊", Wood);
            EventEnterMgr.Instance().RemoveListener("土羁绊", Soil);
            EventEnterMgr.Instance().RemoveListener("毒羁绊", Poison);
            EventEnterMgr.Instance().RemoveListener("光羁绊", Light);
            EventEnterMgr.Instance().RemoveListener("暗羁绊", Dark);
            EventEnterMgr.Instance().RemoveListener("电羁绊", Electricity);
        }
    }
}
