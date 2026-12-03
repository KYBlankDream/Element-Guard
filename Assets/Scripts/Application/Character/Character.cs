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
    private float appliedProgressionAtk;
    private float appliedProgressionAtkSpeed;
    private float appliedProgressionAtkRadius;
    private int appliedStatsLevel;
    private bool hasPendingRuntimeState;
    private float pendingCurrentAtk;
    private float pendingCurrentAtkSpeed;
    private float pendingAtkRadius;
    private float pendingMaxAtk;
    private float pendingMaxAtkSpeed;
    private E_AtkWallAttackType pendingAtkType;
    private Dictionary<string, int> pendingSkillRuntimeStateDic = new Dictionary<string, int>();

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
        {
            UpgradeLv(false);
            RestorePendingRuntimeState();
        }
    }

    

    public void PrepareRuntimeStateTransfer(Character source)
    {
        if (source == null)
            return;

        source.CaptureSkillRuntimeState();
        pendingSkillRuntimeStateDic =
            new Dictionary<string, int>(source.skillRuntimeStateDic);

        pendingCurrentAtk = source.CurrentAtk;
        pendingCurrentAtkSpeed = source.CurrentAtkSpeed;
        pendingAtkRadius = source.AtkRadius;
        pendingMaxAtk = source.MaxAtk;
        pendingMaxAtkSpeed = source.MaxAtkSpeed;
        pendingAtkType = source.AtkType;
        hasPendingRuntimeState = true;

        if (source.buffHandler == null || buffHandler == null)
            return;

        foreach (Buff buff in source.buffHandler.buffList)
        {
            if (buff == null)
                continue;

            if (!buffHandler.buffList.Contains(buff))
                buffHandler.buffList.Add(buff);

            if (buff.create == source)
                buff.create = this;
            if (buff.target == source)
                buff.target = this;
        }

        source.buffHandler.buffList.Clear();
    }

    private void RestorePendingRuntimeState()
    {
        if (!hasPendingRuntimeState)
            return;

        CurrentAtk = pendingCurrentAtk;
        CurrentAtkSpeed = pendingCurrentAtkSpeed;
        AtkRadius = pendingAtkRadius;
        MaxAtk = pendingMaxAtk;
        MaxAtkSpeed = pendingMaxAtkSpeed;
        AtkType = pendingAtkType;

        skillRuntimeStateDic.Clear();
        foreach (KeyValuePair<string, int> skillState in pendingSkillRuntimeStateDic)
            skillRuntimeStateDic[skillState.Key] = skillState.Value;

        RestoreSkillRuntimeState();
        hasPendingRuntimeState = false;
        pendingSkillRuntimeStateDic.Clear();

        CharacterStatsPanel panel =
            UIMgr.Instance().GetPanel<CharacterStatsPanel>("CharacterStatsPanel");
        panel?.InitInfo(this);
    }
    /// <summary>
    /// <summary>升级时累加基础属性，并应用当前元素等级的额外属性。</summary>
    /// </summary>
    public virtual void InitInfo()
    {
        if (itemInfo == null || lvInfo == null)
            return;

        CharacterName = lvInfo.lvShowObjResPath == null
            ? lvInfo.characterName
            : lvInfo.lvShowObjResPath;

        float targetAtk = 0;
        float targetAtkSpeed = 0;
        float targetAtkRadius = 0;
        E_AtkWallAttackType targetAtkType = 0;

        for (int level = 1; level <= currentLv; level++)
        {
            LvInfo baseLevelInfo = itemInfo.GetLvInfo(level);
            AddProgressionStats(
                baseLevelInfo,
                ref targetAtk,
                ref targetAtkSpeed,
                ref targetAtkRadius,
                ref targetAtkType
            );

            LvInfo elementLevelInfo = GetElementProgressionLvInfo(level);
            AddProgressionStats(
                elementLevelInfo,
                ref targetAtk,
                ref targetAtkSpeed,
                ref targetAtkRadius,
                ref targetAtkType
            );
        }

        if (appliedStatsLevel == 0)
        {
            CurrentAtk = targetAtk;
            CurrentAtkSpeed = targetAtkSpeed;
            AtkRadius = targetAtkRadius;
        }
        else
        {
            ChangeAtk(targetAtk - appliedProgressionAtk, false, false);
            ChangeAtkSpeed(targetAtkSpeed - appliedProgressionAtkSpeed, false, false);
            ChangeAtkRadius(targetAtkRadius - appliedProgressionAtkRadius);
        }

        appliedProgressionAtk = targetAtk;
        appliedProgressionAtkSpeed = targetAtkSpeed;
        appliedProgressionAtkRadius = targetAtkRadius;
        appliedStatsLevel = currentLv;
        MaxAtk = targetAtk;
        MaxAtkSpeed = lvInfo.maxAtkSpeed;
        AtkType = targetAtkType;

        if (currentLv != 1)
            SkillMgr.Instance().RefreshSkill(this, currentLv);

        RebuildSkillBaseList();
    }

    private void AddProgressionStats(
        LvInfo levelInfo,
        ref float atk,
        ref float atkSpeed,
        ref float atkRadius,
        ref E_AtkWallAttackType atkType)
    {
        if (levelInfo == null)
            return;

        atk += levelInfo.atk;
        atkSpeed += levelInfo.atkSpeed;
        atkRadius += levelInfo.atkDis;
        atkType |= levelInfo.attackType;
    }

    private LvInfo GetElementProgressionLvInfo(int level)
    {
        if (element == null || element.elementStatsList == null ||
            element.elementStatsList.Count == 0)
            return null;

        return itemInfo.GetElementLvInfo(element.elementStatsList[0], level);
    }
    public virtual void UpgradeLv(bool isOn)
    {
        if (itemInfo == null)
            return;

        LvInfo nextLvInfo = itemInfo.GetLvInfo(currentLv + 1);
        if (nextLvInfo == null)
            return;

        // 升级前保存当前技能已经生效的层数。
        CaptureSkillRuntimeState();
        currentLv++;

        lvInfo = nextLvInfo;

        // 仅在玩家主动升级(isOn == true)时扣费，避免换模后 Start() 触发 UpgradeLv(false) 重复扣钱
        if (isOn && currentLv != 1)
        {
            LevelMgr.Instance().ChangeMoney(-lvInfo.buyMoney);
        }
        InitInfo();
        // 初始化新等级技能后，恢复对应技能的层数。
        RestoreSkillRuntimeState();
        CharacterStatsPanel panel = UIMgr.Instance().GetPanel<CharacterStatsPanel>("CharacterStatsPanel");
        panel?.SetNameText();

        OnlyPassivityRelease();
    }



    /// <summary>
    /// <summary>记录当前等级技能的运行层数。</summary>
    /// </summary>
    private void CaptureSkillRuntimeState()
    {
        skillRuntimeStateDic.Clear();

        foreach (SkillBase skill in GetSkill(currentLv))
        {
            if (skill == null || skill.skillInfo == null ||
                !skill.TryCaptureRuntimeState(out int currentTier, out _) ||
                currentTier <= 0)
                continue;

            skillRuntimeStateDic[GetSkillRuntimeStateKey(skill)] = currentTier;
        }
    }

    /// <summary>
    /// <summary>将已记录的层数恢复到当前等级对应技能。</summary>
    /// </summary>
    private void RestoreSkillRuntimeState()
    {
        if (skillRuntimeStateDic.Count == 0)
            return;

        foreach (SkillBase skill in GetSkill(currentLv))
        {
            if (skill == null || skill.skillInfo == null)
                continue;

            int buffId = skill.GetRuntimeStateBuffId();
            if (buffId == 0)
                continue;

            if (skillRuntimeStateDic.TryGetValue(
                GetSkillRuntimeStateKey(skill), out int currentTier))
            {
                skill.RestoreRuntimeState(this, currentTier, buffId);
            }
        }

        skillRuntimeStateDic.Clear();
    }

    /// <summary>
    /// <summary>根据技能 ID、元素和技能类型生成状态键。</summary>
    /// </summary>
    private string GetSkillRuntimeStateKey(SkillBase skill)
    {
        return string.Concat(skill.skillInfo.id, "_", skill.skillInfo.needElement, "_", skill.GetType().FullName);
    }
    private Outline outline;

    /// <summary>
    /// 显示或隐藏鼠标悬停描边。
    /// </summary>
    public void SetOutline(bool isOn, bool isHasItemInfo = true)
    {
        if (outline == null)
            outline = new Outline();

        if (isHasItemInfo && itemInfo != null)
            outline.SetOutline(gameObject, isOn, itemInfo.tab);
        else
            outline.SetOutline(gameObject, isOn);
    }

    public void AtkRadiusShow( UnityAction<GameObject> callBack = null)
    {
        if(AtkRadius == 0)
            return;

        Vector3 pos = this.transform.position;

        PoolMgr.Instance().OnEnter(Consts.Res_Tip + "\u653B\u51FB\u8303\u56F4", (obj) =>
        {
            obj.name = "\u653B\u51FB\u8303\u56F4";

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
        if (IsHasElement(elementStats))
            return;

        CaptureSkillRuntimeState();

        this.element = this.transform.GetComponent<Element>();
        if(element == null)
            element = this.transform.AddComponent<Element>();
        element.AddElement(elementStats);

        if (itemInfo != null)
        {
            // itemInfo 已就绪时立即刷新元素属性与技能，避免与换模协程竞争导致元素加成丢失
            lvInfo = itemInfo.GetLvInfo(currentLv);
            InitInfo();
            RestoreSkillRuntimeState();
            OnlyPassivityRelease();

            CharacterStatsPanel panel = UIMgr.Instance().GetPanel<CharacterStatsPanel>("CharacterStatsPanel");
            panel?.RefreshCharacterInfo(this);
        }
        else if (this.gameObject.activeSelf)
        {
            StartCoroutine(Yield(elementStats));
        }
    }
    IEnumerator Yield(E_ElementStats elementStats)
    {
        yield return null;

        if (itemInfo != null)
        {
            lvInfo = itemInfo.GetLvInfo(currentLv);
            InitInfo();
            RestoreSkillRuntimeState();
            OnlyPassivityRelease();

            CharacterStatsPanel panel = UIMgr.Instance().GetPanel<CharacterStatsPanel>("CharacterStatsPanel");
            panel?.RefreshCharacterInfo(this);
        }

    }

    public E_ElementStats GetFirstElementStats()
    {
        if (element == null || element.elementStatsList == null || element.elementStatsList.Count == 0)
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

    // 保存当前技能的运行层数，供升级时恢复。
    private Dictionary<string, int> skillRuntimeStateDic = new Dictionary<string, int>();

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

    public void UsePassivitySkill(
        E_SkillTriggerType skillTriggerType = E_SkillTriggerType.Normal,
        List<Monster> targetList = null)
    {
        foreach (var skillGroup in passivitySkillBaseDic)
        {
            if (skillGroup.Value == null)
                continue;

            foreach (SkillBase skill in skillGroup.Value)
            {
                if (skill != null && skill.skillInfo != null &&
                    currentLv == skill.skillInfo.needLv)
                {
                    TryUsePassivitySkill(skill, skillTriggerType, targetList);
                }
            }
        }

        if (Element == null || Element.elementStatsList == null ||
            Element.elementStatsList.Count == 0)
            return;

        E_ElementStats currentElement = Element.elementStatsList[0];
        if (currentElement == E_ElementStats.None)
            return;

        foreach (var skillGroup in passivitySkillBaseElementDic)
        {
            if (skillGroup.Key.Item2 != currentElement || skillGroup.Value == null)
                continue;

            foreach (SkillBase skill in skillGroup.Value)
            {
                if (skill != null && skill.skillInfo != null &&
                    currentLv >= skill.skillInfo.needLv)
                {
                    TryUsePassivitySkill(skill, skillTriggerType, targetList);
                }
            }
        }
    }

    // 仅当技能触发类型与当前事件一致时执行，避免一次攻击重复触发。
    private void TryUsePassivitySkill(
        SkillBase skill,
        E_SkillTriggerType requestedTrigger,
        List<Monster> targetList)
    {
        if (skill.skillInfo.skillTriggerType != requestedTrigger)
            return;

        if (requestedTrigger == E_SkillTriggerType.Conditions)
        {
            skill.UseSkill(this);
            return;
        }

        if (requestedTrigger == E_SkillTriggerType.Only)
        {
            if (skill.skillInfo.isOnlyRelease)
                return;

            if (skill.UseSkill(this, targetList))
                skill.skillInfo.isOnlyRelease = true;

            return;
        }

        skill.UseSkill(this, targetList);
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

        foreach (List<SkillBase> skillList in skillBaseList)
        {
            if (skillList == null)
                continue;

            result.AddRange(skillList.Where(skill =>
                skill != null && skill.skillInfo != null &&
                skill.skillInfo.needLv == level));
        }

        if (element == null || element.elementStatsList == null ||
            element.elementStatsList.Count == 0)
            return result;

        E_ElementStats elementStats = element.elementStatsList[0];
        if (initiactiveSkillBaseElementDic.TryGetValue(
            (level, elementStats), out List<SkillBase> activeSkills))
            result.AddRange(activeSkills);

        if (passivitySkillBaseElementDic.TryGetValue(
            (level, elementStats), out List<SkillBase> passiveSkills))
            result.AddRange(passiveSkills);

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

