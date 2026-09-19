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

        RebuildSkillBaseList();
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

    Dictionary<int, List<LvSkillInfo>> initiactiveSkillDic = new Dictionary<int, List<LvSkillInfo>> ();
    Dictionary<int, List<LvSkillInfo>> passivitySkillDic = new Dictionary<int, List<LvSkillInfo>>();

    public List<List<SkillBase>> skillBaseList = new List<List<SkillBase>>();
    public Dictionary<int, List<SkillBase>> initiactiveSkillBaseDic = new Dictionary<int, List<SkillBase>>();
    public Dictionary<(int,E_ElementStats), List<SkillBase>> initiactiveSkillBaseElementDic = new Dictionary<(int, E_ElementStats), List<SkillBase>>();
    public Dictionary<int, List<SkillBase>> passivitySkillBaseDic = new Dictionary<int, List<SkillBase>>();
    public Dictionary<(int, E_ElementStats), List<SkillBase>> passivitySkillBaseElementDic = new Dictionary<(int, E_ElementStats), List<SkillBase>>();

    public List<LvSkillInfo> GetAllSkillInfo(bool isInitiactiveOrPassivity)
    {
        List<LvSkillInfo> allSkillInfoList = new List<LvSkillInfo>();
        initiactiveSkillDic = itemInfo.GetAllSkillInfo(true);
        passivitySkillDic = itemInfo.GetAllSkillInfo(false);

        initiactiveSkillDic = initiactiveSkillDic.ToDictionary(
            kv => kv.Key,
            kv => kv.Value.Where(skill => skill.skillInfo.id != 0).ToList()
        );

        passivitySkillDic = passivitySkillDic.ToDictionary(
            kv => kv.Key,
            kv => kv.Value.Where(skill => skill.skillInfo.id != 1).ToList()
        );


        if (isInitiactiveOrPassivity)
        {
            allSkillInfoList.AddRange(initiactiveSkillDic.Values.SelectMany(skillList => skillList));
        }
        else
        {
            allSkillInfoList.AddRange(passivitySkillDic.Values.SelectMany(skillList => skillList));
        }

        if (element != null)
        {
            List<List<LvSkillInfo>> elementSkillInfoList = itemInfo.GetAllElementSkillInfo(element.elementStatsList[0], isInitiactiveOrPassivity);
            
            for (int i = 0; i < elementSkillInfoList.Count; i++)
            {
                foreach (LvSkillInfo skillInfo in elementSkillInfoList[i])
                {
                    if (skillInfo.skillInfo.id != 0 && skillInfo.skillInfo.id != 1)
                    {
                        allSkillInfoList.Add(skillInfo);
                    }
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
#warning 这里是有问题存在。因为不能都遍历，而是选中哪个技能才去判断是不是这个按钮的
        foreach (var initiactiveSkillBase in initiactiveSkillBaseDic[lv])
        {
            return initiactiveSkillBase.UseSkill(this);
        };
        return false;
    }
    public bool UseInitiactiveSkill(int lv,E_ElementStats element)
    {
#warning 这里是有问题存在。因为不能都遍历，而是选中哪个技能才去判断是不是这个按钮的
        if (!initiactiveSkillBaseElementDic.ContainsKey((lv, element)))
        {
            return UseInitiactiveSkill(lv);
        }
        foreach (var initiactiveSkillBaseElement in initiactiveSkillBaseElementDic[(lv, element)])
        {
            return initiactiveSkillBaseElement.UseSkill(this);
        }
        return false;
    }

    public void UsePassivitySkill( E_SkillTriggerType skillTriggerType = E_SkillTriggerType.Normal,List<Monster> targetList = null)
    {
        int j = 0;
        for (int i = 0; i < passivitySkillBaseDic.Count; i++)
        {
            
            if (passivitySkillBaseDic.ContainsKey(j))
            {
                foreach (SkillBase passivitySkillBase in passivitySkillBaseDic[j])
                {
                    if (currentLv == passivitySkillBase.skillInfo.needLv)
                    {
                        skillTriggerType = passivitySkillBase.skillInfo.skillTriggerType;
                        switch (skillTriggerType)
                        {
                            case E_SkillTriggerType.OnAtk:
                            case E_SkillTriggerType.OnAfterHit:
                            case E_SkillTriggerType.OnBeforeHit:
                            case E_SkillTriggerType.Normal:
                            case E_SkillTriggerType.OnEnterAtkRange:
                                if (passivitySkillBase.skillInfo.skillTriggerType == skillTriggerType)
                                {
                                    passivitySkillBase.UseSkill(this, targetList);
                                }

                                break;
                            case E_SkillTriggerType.Only:
                                if (passivitySkillBase.skillInfo.isOnlyRelease)
                                    continue;
                                if (passivitySkillBase.skillInfo.skillTriggerType == skillTriggerType)
                                {
                                    passivitySkillBase.UseSkill(this, targetList);
                                    passivitySkillBase.skillInfo.isOnlyRelease = true;
                                }
                                break;
                            case E_SkillTriggerType.Conditions:
                                if (passivitySkillBase.skillInfo.skillTriggerType == skillTriggerType)
                                    passivitySkillBase.UseSkill(this);
                                break;
                        }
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
                foreach (SkillBase item in passivitySkillBaseElementDic[(k, element)])
                {
                    if (currentLv >= item.skillInfo.needLv)
                    {
                        skillTriggerType = item.skillInfo.skillTriggerType;
                        switch (skillTriggerType)
                        {
                            case E_SkillTriggerType.OnAtk:
                            case E_SkillTriggerType.OnAfterHit:
                            case E_SkillTriggerType.OnBeforeHit:
                            case E_SkillTriggerType.Normal:
                            case E_SkillTriggerType.OnEnterAtkRange:
                                if (item.skillInfo.skillTriggerType == skillTriggerType)
                                    item.UseSkill(this, targetList);
                                break;
                            case E_SkillTriggerType.Only:
                                if (item.skillInfo.isOnlyRelease)
                                    continue;
                                if (item.skillInfo.skillTriggerType == skillTriggerType)
                                {
                                    item.UseSkill(this, targetList);
                                    item.skillInfo.isOnlyRelease = true;
                                }
                                break;
                            case E_SkillTriggerType.Conditions:
                                if (item.skillInfo.skillTriggerType == skillTriggerType)
                                    item.UseSkill(this);
                                break;
                        }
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
            foreach (var item in skill)
            {
                if (item.skillInfo.needLv == level)
                {
                    result.Add(item);
                }
            }
        }

        return result;
    }



    //根据普通等级和当前元素等级的 LvSkillInfo 自动创建具体 SkillBase。
    private void RebuildSkillBaseList()
    {
        if (itemInfo == null)
            return;

        if (skillBaseList == null)
            skillBaseList = new List<List<SkillBase>>();

        if (itemInfo.lvInfoList != null &&
            skillBaseList.Count == 0)
        {
            List<SkillBase> createdSkills = new List<SkillBase>();

            for (int i = 0; i < itemInfo.lvInfoList.Count; i++)
            {
                LvInfo currentLvInfo = itemInfo.lvInfoList[i];
                if (currentLvInfo == null)
                    continue;

                List<SkillBase> activeSkills = CreateSkillList(
                    currentLvInfo.initiactiveSkillInfoList,
                    createdSkills
                );
                List<SkillBase> passiveSkills = CreateSkillList(
                    currentLvInfo.passivitySkillInfoList,
                    createdSkills
                );

                List<SkillBase> currentList = new List<SkillBase>();
                currentList.AddRange(activeSkills);
                currentList.AddRange(passiveSkills);
                skillBaseList.Add(currentList);

                initiactiveSkillBaseDic[currentLvInfo.lvId] = activeSkills;
                passivitySkillBaseDic[currentLvInfo.lvId] = passiveSkills;
            }
        }

        if (element == null ||
            element.elementStatsList == null ||
            element.elementStatsList.Count == 0 ||
            itemInfo.elementInfoList == null)
            return;

        E_ElementStats elementStats = element.elementStatsList[0];

        if (initiactiveSkillBaseElementDic.ContainsKey((currentLv, elementStats)) ||
            passivitySkillBaseElementDic.ContainsKey((currentLv, elementStats)))
            return;

        List<SkillBase> createdElementSkills = new List<SkillBase>();

        for (int i = 0; i < itemInfo.elementInfoList.Count; i++)
        {
            ElementInfo elementInfo = itemInfo.elementInfoList[i];
            if (elementInfo == null ||
                elementInfo.element != elementStats ||
                elementInfo.lvInfoList == null)
                continue;

            for (int j = 0; j < elementInfo.lvInfoList.Count; j++)
            {
                LvInfo currentLvInfo = elementInfo.lvInfoList[j];
                if (currentLvInfo == null)
                    continue;

                initiactiveSkillBaseElementDic[
                    (currentLvInfo.lvId, elementStats)
                ] = CreateSkillList(
                    currentLvInfo.initiactiveSkillInfoList,
                    createdElementSkills
                );

                passivitySkillBaseElementDic[
                    (currentLvInfo.lvId, elementStats)
                ] = CreateSkillList(
                    currentLvInfo.passivitySkillInfoList,
                    createdElementSkills
                );
            }
        }
    }

    // [v3修改] 将编辑器配置的 LvSkillInfo 转成真正运行时的 SkillBase。
    private List<SkillBase> CreateSkillList(
        List<LvSkillInfo> lvSkillInfoList,
        List<SkillBase> createdSkills)
    {
        List<SkillBase> result = new List<SkillBase>();

        if (lvSkillInfoList == null)
            return result;

        for (int i = 0; i < lvSkillInfoList.Count; i++)
        {
            List<SkillBase> createdList = SkillRuntimeFactory.CreateAll(
                lvSkillInfoList[i],
                createdSkills
            );

            if (createdList == null || createdList.Count == 0)
                continue;

            result.AddRange(createdList);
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
