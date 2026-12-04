using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Collections;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.U2D;
using UnityEngine.UI;

public class CharacterStatsPanel : UIBasePanel, IPointerEnterHandler, IPointerExitHandler
{
    bool isPanelUp;
    GamePanel gamePanel;

    GameObject atkRadiusObj;//攻击范围对象
    int atkRadiusRequestVersion;

    Character character;

    bool isControl;

    Image iconImage;//Icon图片

    TextMeshProUGUI nameText;//名字
    Image elementImage;//元素图片

    //等级方面
    Button lvUpButton;//等级升级按钮
    GameObject lvUpCount;//等级升级的显示图片和金钱
    TextMeshProUGUI lvUpNeedMoneyText;//等级需要的金币
    TextMeshProUGUI lvText;//等级的显示

    //属性方面
    Dictionary<string, float> statsDic;
    RectTransform statsTran;//属性的根
    List<GameObject> statsList = new List<GameObject>();//创建的属性对象


    //技能方面
    RectTransform initiactiveSkillPanel;//主动技能面板
    RectTransform passivitySkillPanel;//被动技能面板

    List<GameObject> initiactiveSkillObjList = new List<GameObject>();
    List<GameObject> passivitySkillObjList = new List<GameObject>();
    private int skillViewVersion;

    Dictionary<int,List<Button>> initiactiveSkillButtonDic = new Dictionary<int, List<Button>>();//主动技能释放按钮字典
    Dictionary<int,List<Image>> initiactiveSkillLockImageDic = new Dictionary<int, List<Image>>();//主动技能锁字典

    Dictionary<int, Image> initiactiveSkillCoolImageDic = new Dictionary<int, Image>();
    Dictionary<(int,E_ElementStats), Image> initiactiveSkillElementCoolImageDic = new Dictionary<(int, E_ElementStats), Image>();

    Dictionary<int, List<SkillBase>> initiactiveSkillBaseDic = new Dictionary<int, List<SkillBase>>();
    Dictionary<(int,E_ElementStats), List<SkillBase>> initiactiveSkillElementBaseDic = new Dictionary<(int, E_ElementStats), List<SkillBase>>();


    public override void Show()
    {
        base.Show();
        gamePanel = UIMgr.Instance().GetPanel<GamePanel>("GamePanel");
        EventEnterMgr.Instance().AddListener<E_InputName>("键盘某键按下", InputDown);
    }

    void GetControl()
    {
        iconImage = GetControl<Image>("Icon");

        nameText = GetControl<TextMeshProUGUI>("Name");
        elementImage = GetControl<Image>("Element");

        lvUpButton = GetControl<Button>("LvUp");
        lvUpCount = this.transform.FindSon("LvUpCount").gameObject;
        lvUpNeedMoneyText = GetControl<TextMeshProUGUI>("LvUpNeedMoney");
        lvText = GetControl<TextMeshProUGUI>("Lv");


        statsTran = this.transform.FindSon("StatsGroup").GetComponent<RectTransform>();


        initiactiveSkillPanel = this.transform.FindSon("Initiactive").GetComponent<RectTransform>();
        passivitySkillPanel = this.transform.FindSon("Passivity").GetComponent<RectTransform>();

        passivitySkillPanel.gameObject.SetActive(false);



        isControl = true;
    }

    public void InitInfo(Character character)
    {
        
        //如果单击的是之前的物体，就不需要在初始化
        if (character == this.character)
            return;

        //得到组件
        if (!isControl)
            GetControl();


        this.character = character;

        ClearAtkRadius();

        //图标
        SetIcon();
        //名字
        nameText.text = character.CharacterName;

        //元素图标
        ElementIcon();

        //等级
        LvShow();

        //描述
        Stats();

        Skill();

        //攻击范围
        SetAtkRadius();


        initiactiveSkillBaseDic = character.initiactiveSkillBaseDic;
        initiactiveSkillElementBaseDic = character.initiactiveSkillBaseElementDic;
    }


    public override void OnClick(string objName)
    {
        switch (objName)
        {
            case "SellButton":
                
                break;
            case "LvUp":
                character = gamePanel.selectCharactComp;

                character.UpgradeLv(true);

                character = gamePanel.selectCharactComp;

                break;

            case "InitiactiveSkillButton":
                initiactiveSkillPanel.gameObject.SetActive(true);
                passivitySkillPanel.gameObject.SetActive(false);
                break;
            case "PassivitySkillButton":
                passivitySkillPanel.gameObject.SetActive(true);
                initiactiveSkillPanel.gameObject.SetActive(false);
                break;


            case "SkillButton1":
                SkillButton(1,false);
                break;
            case "SkillButton2":
                SkillButton(2, false);
                break;
            case "SkillButton3":
                SkillButton(3, false);
                break;
            case "SkillButton4":
                SkillButton(4, false);
                break;
            case "SkillButton5":
                SkillButton(5, false);
                break;
            case "SkillButtonElement1":
                SkillButton(1, true);
                break;
            case "SkillButtonElement2":
                SkillButton(2, true);
                break;
            case "SkillButtonElement3":
                SkillButton(3, true);
                break;
            case "SkillButtonElement4":
                SkillButton(4, true);
                break;
            case "SkillButtonElement5":
                SkillButton(5, true);
                break;

        }
    }
    /// <summary>
    /// 延迟一帧显示的内容
    /// </summary>
    /// <returns></returns>
    void SkillButton(int lv,bool isHasElement)
    {
        bool isHidePanel;

        if (!isHasElement)
            isHidePanel = character.UseInitiactiveSkill(lv);
        else
            isHidePanel = character.UseInitiactiveSkill(lv, character.Element.elementStatsList[0]);

        if(isHidePanel)
            SetAtkRadiusAndPanelHide();
    }

    public void InputDown(E_InputName inputName)
    {
        switch (inputName)
        {
            case E_InputName.Esc:
                break;
            case E_InputName.MouseLeft:
                if (!isPanelUp && !gamePanel.isOutlineArea)
                {
                    SetAtkRadiusAndPanelHide();
                }
                break;
            case E_InputName.MouseMiddle:
                break;
            case E_InputName.MouseRight:
                break;
        }
    }


    void SetIcon()
    {
        //Icon图片
        Sprite sprite = ResMgr.Instance().LoadRes<SpriteAtlas>(character.itemInfo.atlasPath).GetSprite(this.character.itemInfo.spriteName);
        iconImage.sprite = sprite;
    }

    void ElementIcon()
    {
        if (character.IsHasElement())
        {
            elementImage.color = new Color(255, 255, 255, 255);
            Sprite elementSprite = ElementMgr.Instance().GetElementSprite(character.GetFirstElementStats());
            elementImage.sprite = elementSprite;
        }
        else
        {
            elementImage.color = new Color(0, 0, 0, 0);
        }
    }


    void LvShow()
    {
        
        lvText.text = "<size=60>Lv:</size>" + character.currentLv + "/" + character.itemInfo.GetLvListCount();

        if (!lvUpCount.gameObject.activeSelf)
        {
            lvUpCount.gameObject.SetActive(true);
            lvUpButton.gameObject.SetActive(true);
        }

        //当前等级等于最大等级后，就不显示金钱所需和升级按钮
        if (character.currentLv >= character.itemInfo.GetLvListCount())
        {
            lvUpCount.gameObject.SetActive(false);
            lvUpButton.gameObject.SetActive(false); ;
            return;
        }

        lvUpNeedMoneyText.text = character.itemInfo.GetNextLvMoney(character.currentLv).ToString();

        
    }

    public void SetNameText()
    {
        RefreshCharacterInfo(character);
    }

    public void RefreshCharacterInfo(Character target)
    {
        if (target == null || target != character || !isControl)
            return;

        nameText.text = target.CharacterName;
        ElementIcon();
        LvShow();
        Stats();
        Skill();
        SetAtkRadius();

        initiactiveSkillBaseDic = target.initiactiveSkillBaseDic;
        initiactiveSkillElementBaseDic = target.initiactiveSkillBaseElementDic;
    }
    void Stats()
    {
        //清除之前创建的属性对象
        for (int i = 0; i < statsList.Count; i++)
        {
            Destroy(statsList[i]);
        }
        statsList.Clear();


        statsDic = new Dictionary<string, float>();

        switch (character.itemInfo.tab)
        {
            case E_UITab.Ore:
                statsDic.Add("生产数量", character.CurrentAtk);
                statsDic.Add("生产速度", character.CurrentAtkSpeed);

                break;
            default:
                statsDic.Add("攻击力", character.CurrentAtk);
                statsDic.Add("攻击速度", character.CurrentAtkSpeed);
                statsDic.Add("攻击范围", character.AtkRadius);
                break;
        }

        SetStats(statsDic);
    }
    public void SetStats(Dictionary<string, float> stats)
    {
        string[] keys = stats.GetKeys();

        for (int i = 0; i < stats.Count; i++)
        {
            //从stats中的值，从资源中拿到stats
            GameObject obj = ResMgr.Instance().LoadRes<GameObject>(Consts.Res_UI_Other + "Stats");
            obj.transform.SetParent(statsTran, false);
            //设置子物体的两个值
            TextMeshProUGUI label = obj.transform.FindSon("Label").GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI value = obj.transform.FindSon("Value").GetComponent<TextMeshProUGUI>();

            label.text = keys[i];
            value.text = stats[keys[i]].ToString("F2");

            statsList.Add(obj);
        }
        
    }



    void Skill()
    {
        skillViewVersion++;
        int viewVersion = skillViewVersion;

        foreach (GameObject item in initiactiveSkillObjList)
            Destroy(item);
        initiactiveSkillObjList.Clear();

        foreach (GameObject item in passivitySkillObjList)
            Destroy(item);
        passivitySkillObjList.Clear();

        initiactiveSkillButtonDic.Clear();
        initiactiveSkillLockImageDic.Clear();
        initiactiveSkillCoolImageDic.Clear();
        initiactiveSkillElementCoolImageDic.Clear();

        List<LvSkillInfo> initiactiveSkillInfoList = character.GetAllSkillInfo(true);
        List<LvSkillInfo> passivitySkillInfoList = character.GetAllSkillInfo(false);

        for (int i = 0; i < initiactiveSkillInfoList.Count; i++)
            InitiactiveSkill(initiactiveSkillInfoList, i, viewVersion);

        for (int i = 0; i < passivitySkillInfoList.Count; i++)
            PassivitySkill(passivitySkillInfoList, i, viewVersion);
    }
    T FindComp<T>(Transform tran, string name,int current,bool isHasElement = false)
    {
        Transform skillButton = tran.FindSon(name);
        if (isHasElement)
            skillButton.name += "Element" + current;
        else
            skillButton.name += current;
        return skillButton.GetComponent<T>();
    }


    void InitiactiveSkill(List<LvSkillInfo> initiactiveSkillInfoList, int index, int viewVersion)
    {
        ResMgr.Instance().LoadResAsync<GameObject>(Consts.Res_UI_Other + "InitiactiveSkill", (initiactiveSkill) =>
        {
            if (viewVersion != skillViewVersion)
            {
                Destroy(initiactiveSkill);
                return;
            }

            initiactiveSkillObjList.Add(initiactiveSkill);
            initiactiveSkill.transform.SetParent(initiactiveSkillPanel, false);

            int lv = initiactiveSkillInfoList[index].skillInfo.needLv;
            E_ElementStats element = initiactiveSkillInfoList[index].skillInfo.needElement;

            //按钮释放技能的图片
            Image initiactiveSkillButtonImage;
            if (element != E_ElementStats.None)
                initiactiveSkillButtonImage = FindComp<Image>(initiactiveSkill.transform, "SkillButton", lv,true);
            else
                initiactiveSkillButtonImage = FindComp<Image>(initiactiveSkill.transform, "SkillButton", lv);
            initiactiveSkillButtonImage.sprite = SpriteAtlasUIMgr.Instance().GetSpriteAtlas("InitiactiveSkill", initiactiveSkillInfoList[index].skillInfo.iconName);
            Button skillButton = initiactiveSkillButtonImage.GetComponent<Button>();

            Image im = initiactiveSkillButtonImage.transform.FindSon("CountDownImage").GetComponent<Image>();
            if(element != E_ElementStats.None)
                initiactiveSkillElementCoolImageDic.Add((lv, element), im);
            else initiactiveSkillCoolImageDic.Add(lv, im);

            //按钮存到字典中
            if (initiactiveSkillButtonDic.ContainsKey(lv))
            {
                if (!initiactiveSkillButtonDic[lv].Contains(skillButton))
                    initiactiveSkillButtonDic[lv].Add(skillButton);
            }
            else
                initiactiveSkillButtonDic.Add(lv, new List<Button>() { skillButton });


            //所需的等级
            TextMeshProUGUI initiactiveSkillNeedLv = FindComp<TextMeshProUGUI>(initiactiveSkill.transform, "NeedLv", lv);
            initiactiveSkillNeedLv.text = "Lv" + initiactiveSkillInfoList[index].skillInfo.needLv;
            //是否手动的开关
            Toggle initiactiveSkillmanualToggle = FindComp<Toggle>(initiactiveSkill.transform, "ManualToggle", lv);
            initiactiveSkillmanualToggle.isOn = !initiactiveSkillInfoList[index].skillInfo.isAuto;
            //是否自动的开关
            Toggle initiactiveSkillautoToggle = FindComp<Toggle>(initiactiveSkill.transform, "AutoToggle", lv);
            initiactiveSkillautoToggle.isOn = initiactiveSkillInfoList[index].skillInfo.isAuto;
            //冷却时间
            TextMeshProUGUI initiactiveSkillCoolTime = FindComp<TextMeshProUGUI>(initiactiveSkill.transform, "CoolTimeText", lv);
            initiactiveSkillCoolTime.text = initiactiveSkillInfoList[index].skillInfo.coolTime.ToString();
            //蓝量
            TextMeshProUGUI initiactiveSkillMp = FindComp<TextMeshProUGUI>(initiactiveSkill.transform, "MpText", lv);
            initiactiveSkillMp.text = initiactiveSkillInfoList[index].skillInfo.mp.ToString();
            //需要的元素
            Image initiactiveSkillElementImage = FindComp<Image>(initiactiveSkill.transform, "NeedElement", lv);
            if (element != E_ElementStats.None)
            {
                initiactiveSkillElementImage.gameObject.SetActive(true);
                initiactiveSkillElementImage.sprite = elementImage.sprite;
            }
            else
                initiactiveSkillElementImage.gameObject.SetActive(false);
            //描述
            TextMeshProUGUI initiactiveDescription = FindComp<TextMeshProUGUI>(initiactiveSkill.transform, "DescriptionText", lv);
            initiactiveDescription.text = initiactiveSkillInfoList[index].skillInfo.description.ToString();

            //技能锁
            Image initiactiveSkillLockImage = FindComp<Image>(initiactiveSkill.transform, "SkillLock", lv);
            if (character.currentLv < lv)
            {
                initiactiveSkillLockImage.gameObject.SetActive(true);
                skillButton.enabled = false;
            }
            else
                SetSkillLockHide(initiactiveSkillLockImage, skillButton);
            //技能锁存到字典中
            if (initiactiveSkillLockImageDic.ContainsKey(lv))
            {
                if (!initiactiveSkillLockImageDic[lv].Contains(initiactiveSkillLockImage))
                    initiactiveSkillLockImageDic[lv].Add(initiactiveSkillLockImage);
            }
            else
                initiactiveSkillLockImageDic.Add(lv, new List<Image>() { initiactiveSkillLockImage });

            FindControlComp<Button>();
            FindControlComp<Toggle>();
        });
    }

    void PassivitySkill(List<LvSkillInfo> passivitySkillInfoList, int index, int viewVersion)
    {
        if (passivitySkillInfoList[index].skillInfo.needLv == 0)
            return;
        ResMgr.Instance().LoadResAsync<GameObject>(Consts.Res_UI_Other + "PassivitySkill", (passivitySkill) =>
        {
            if (viewVersion != skillViewVersion)
            {
                Destroy(passivitySkill);
                return;
            }

            passivitySkillObjList.Add(passivitySkill);
            int lv = passivitySkillInfoList[index].skillInfo.needLv;
            E_ElementStats element = passivitySkillInfoList[index].skillInfo.needElement;
            passivitySkill.transform.SetParent(passivitySkillPanel, false);

            TextMeshProUGUI passivityDescription = FindComp<TextMeshProUGUI>(passivitySkill.transform, "SkillText", lv);
            passivityDescription.text = passivitySkillInfoList[index].skillInfo.description;

            TextMeshProUGUI passivitySkillNeedLv = FindComp<TextMeshProUGUI>(passivitySkill.transform, "NeedLv", lv);
            passivitySkillNeedLv.text = "Lv" + passivitySkillInfoList[index].skillInfo.needLv;

            Image passivitySkillNeedElement = FindComp<Image>(passivitySkill.transform, "NeedElement", lv);
            if (element != E_ElementStats.None)
            {
                passivitySkillNeedElement.gameObject.SetActive(true);
                passivitySkillNeedElement.sprite = elementImage.sprite;
            }
            else
                passivitySkillNeedElement.gameObject.SetActive(false);
        });
        
    }
    /// <summary>
    /// 设置技能锁隐藏
    /// </summary>
    void SetSkillLockHide(Image initiactiveSkillLockImage,Button initiactiveSkillButtonImage)
    {
        initiactiveSkillLockImage.gameObject.SetActive(false);
        initiactiveSkillButtonImage.enabled = true;
    }
    /// <summary>
    /// 设置技能锁隐藏
    /// </summary>
    void SetSkillLockHide(int lv)
    {
        if (!initiactiveSkillLockImageDic.ContainsKey(lv) || !initiactiveSkillButtonDic.ContainsKey(lv))
            return;

        for (int i = 0; i < initiactiveSkillLockImageDic[lv].Count; i++)
        {
            initiactiveSkillLockImageDic[lv][i].gameObject.SetActive(false);
        }
        for (int i = 0; i < initiactiveSkillButtonDic[lv].Count; i++)
        {
            initiactiveSkillButtonDic[lv][i].enabled = true;
        }

    }



    void ClearAtkRadius()
    {
        atkRadiusRequestVersion++;
        if (atkRadiusObj != null)
        {
            PoolMgr.Instance().OnDisable(atkRadiusObj);
            atkRadiusObj = null;
        }
    }

    void SetAtkRadius()
    {
        ClearAtkRadius();
        if (character == null)
            return;

        int reqVersion = atkRadiusRequestVersion;
        character.AtkRadiusShow((obj) =>
        {
            if (obj == null)
                return;

            if (reqVersion != atkRadiusRequestVersion || !this.gameObject.activeInHierarchy || character == null)
            {
                PoolMgr.Instance().OnDisable(obj);
                return;
            }

            if (atkRadiusObj != null && atkRadiusObj != obj)
                PoolMgr.Instance().OnDisable(atkRadiusObj);
            atkRadiusObj = obj;
        });
    }

    private void SetAtkRadiusAndPanelHide()
    {
        ClearAtkRadius();
        gamePanel.isUpdateCharacterStatsPanel = false;
        UIMgr.Instance().HidePanel("CharacterStatsPanel");
    }




    public override void Update()
    {
        base.Update();

        if (character == null || character.itemInfo == null)
            return;

        Stats();
        ImageCool();

        if (character.currentLv >= character.itemInfo.GetLvListCount())
            return;

        if (LevelMgr.Instance().Money >= character.itemInfo.GetNextLvMoney(character.currentLv) && !lvUpButton.enabled)
            lvUpButton.enabled = true;
        else if (LevelMgr.Instance().Money < character.itemInfo.GetNextLvMoney(character.currentLv) && lvUpButton.enabled)
            lvUpButton.enabled = false;
    }

    private void ImageCool()
    {
        if (initiactiveSkillBaseDic.Count > 0 || initiactiveSkillElementBaseDic.Count > 0)
        {
            foreach (List<SkillBase> itemList in initiactiveSkillBaseDic.Values)
            {
                foreach (SkillBase item in itemList)
                {
                    float remainingCooldown = SkillCoolMgr.Instance().GetRemainingCool(item);
                    if (remainingCooldown > 0)
                    {
                        if (initiactiveSkillCoolImageDic.ContainsKey(item.skillInfo.needLv))
                            initiactiveSkillCoolImageDic[item.skillInfo.needLv].fillAmount = remainingCooldown / item.skillInfo.coolTime;
                    }
                }
                
            }

            foreach (List<SkillBase> itemList in initiactiveSkillElementBaseDic.Values)
            {
                foreach (SkillBase item in itemList)
                {
                    float remainingCooldown = SkillCoolMgr.Instance().GetRemainingCool(item);
                    if (remainingCooldown > 0)
                    {
                        if (initiactiveSkillElementCoolImageDic.ContainsKey((item.skillInfo.needLv, item.skillInfo.needElement)))
                            initiactiveSkillElementCoolImageDic[(item.skillInfo.needLv, item.skillInfo.needElement)].fillAmount = remainingCooldown / item.skillInfo.coolTime;
                    }
                }
            }
        }
    }

    public override void Hide()
    {
        ClearAtkRadius();
        base.Hide();
        EventEnterMgr.Instance().RemoveListener<E_InputName>("键盘某键按下", InputDown);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isPanelUp = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isPanelUp=false;
    }
}
