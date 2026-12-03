using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.U2D;
using UnityEngine.UI;

public class GamePanel : UIBasePanel
{
    Transform bookMenuTran;//书菜单

    Image paperImageComp;//纸图片脚本

    List<Button> nineButtonList = new List<Button>();//9个格子物品栏

    //怪物数量部分
    TextMeshProUGUI monsterNumText;

    //游戏倍速
    public Sprite playIcon;
    public Sprite pauseIcon;
    TextMeshProUGUI oneTwoThreeSpeedText;

    //设置按钮
    public Button settingButton;

    //时钟部分
    Image clockImage;//时钟图片
    int clockTime ;//时钟图片计时
    int gameTime;//游戏时间

    Transform layoutGroupTran;//存放组件UI的父物体
    string combinationName;//点击的组件名字
    Vector2 combinationSize = new Vector2(160,160);//组件大小

    string levelName;

    public bool isItemGiveUpdate;//是否道具正在给予
    bool isUpdatePreview;//是否正在预览状态
    public bool isPaper;//是否是纸张点击

    Dictionary<E_WallCombinationType,int> combinationTypeDict = new Dictionary<E_WallCombinationType, int>();

    GameObject mouseInputUiTip;//鼠标UI放置提示


    //大提示框部分
    Ray outlineFrameRay;
    RaycastHit outlineFrameHit;
    public Character charactComp;//射线找到的实体脚本
    public Character selectCharactComp;//当前选中的攻击墙实体脚本
    public bool isOutlineArea;//是否在范围内

    public bool isUpdateCharacterStatsPanel;//是否正在角色属性面板

    //羁绊
    Transform fetterGroupTran;//存放元素羁绊的父物体
    Dictionary<E_ElementStats,GameObject> elementGroupObjDic = new Dictionary<E_ElementStats, GameObject>();//元素羁绊UI字典


    //血量
    float hp;
    RectTransform hpScrollTran;
    List<GameObject> hpObjList = new List<GameObject>();

    //金钱
    TextMeshProUGUI moneyTextComp;

    //蓝量
    float mp;
    RectTransform mpScrollTran;
    List<GameObject> mpObjList = new List<GameObject>();

    //怪物属性提示
    GameObject monsterStatsTip;
    Image iconImage;
    Slider hpSlider;
    Image hpFillImage;
    Color hpFillDefaultColor = Color.white;
    Image shieldFillImage;
    RectTransform shieldFillRect;
    TextMeshProUGUI hpNumText;
    Monster lastHpTrackedMonster;
    float lastTrackedHp;
    float healFlashTimer;
    private static readonly Color ShieldBarColor = new Color(0.32f, 0.88f, 1f, 0.95f);
    private static readonly Color HealFlashColor = new Color(0.30f, 1f, 0.48f, 1f);

    RectTransform armorTran;
    List<Image> armorImageList = new List<Image>();

    //怪物检测
    RaycastHit monsterCheckHit;
    Ray monsterCheckRay;
    public Monster monsterComp;//射线找到的怪物脚本
    private Monster outlineMonsterComp;//当前悬停描边的怪物
    public bool isMonsterArea;//是否在怪物范围

    //



    //物品栏按钮
    public Button containerButton;

    public override void Awake()
    {
#warning 可能在这里写并不对，有可能需要在OnEnable里
        base.Awake();

        EventEnterMgr.Instance().AddListener<E_InputName>("键盘某键按下", InputDown);

        levelName = Consts.Res_Combination土地;

    }

    private void Start()
    {
        //时间初始设置
        gameTime = LevelMgr.Instance().GameTime;
        clockTime = gameTime/375;
        clockImage.sprite = ResMgr.Instance().LoadRes<Sprite>(Consts.Res_UI_Clock + clockTime.ToString());

    }

    public override void Update()
    {
        base.Update();
        OutlineFrame();

        if (monsterStatsTip == null || !monsterStatsTip.activeSelf)
            return;

        //怪物属性提示如果显示
        if (monsterComp == null ||
            !monsterComp.gameObject.activeInHierarchy ||
            monsterComp.CurrentHp <= 0)
        {
            SetMonsterStatsTip(false);
            monsterComp = null;
            isMonsterArea = false;
            return;
        }

        RefreshMonsterHpAndShieldUI();
    }

    private void InitMonsterShieldBar()
    {
        if (hpSlider == null || hpSlider.fillRect == null)
            return;

        hpFillImage = hpSlider.fillRect.GetComponent<Image>();
        if (hpFillImage != null)
            hpFillDefaultColor = hpFillImage.color;

        if (shieldFillImage == null)
        {
            GameObject shieldObj = new GameObject("ShieldFill", typeof(RectTransform), typeof(Image));
            shieldObj.transform.SetParent(hpSlider.fillRect.parent, false);
            shieldObj.transform.SetSiblingIndex(hpSlider.fillRect.GetSiblingIndex() + 1);

            shieldFillRect = shieldObj.GetComponent<RectTransform>();
            shieldFillRect.anchorMin = new Vector2(0f, 0f);
            shieldFillRect.anchorMax = new Vector2(0f, 1f);
            shieldFillRect.offsetMin = Vector2.zero;
            shieldFillRect.offsetMax = Vector2.zero;

            shieldFillImage = shieldObj.GetComponent<Image>();
            shieldFillImage.color = ShieldBarColor;
            shieldFillImage.raycastTarget = false;
            shieldObj.SetActive(false);
        }
    }

    private void RefreshMonsterHpAndShieldUI()
    {
        if (monsterComp == null || monsterComp.MaxHp <= 0)
            return;

        float curHp = Mathf.Clamp(monsterComp.CurrentHp, 0f, monsterComp.MaxHp);
        float maxHp = monsterComp.MaxHp;
        float shield = Mathf.Max(0f, monsterComp.Shield);

        // 检测同一只怪物是否回血，触发绿色回血高亮反馈
        if (lastHpTrackedMonster != monsterComp)
        {
            lastHpTrackedMonster = monsterComp;
            lastTrackedHp = curHp;
            healFlashTimer = 0f;
        }
        else
        {
            if (curHp > lastTrackedHp + 0.01f)
                healFlashTimer = 0.45f;
            lastTrackedHp = curHp;
        }

        float totalPool = Mathf.Max(maxHp, curHp + shield);
        float hpRatio = Mathf.Clamp01(curHp / totalPool);

        if (hpSlider != null)
            hpSlider.SetValueWithoutNotify(hpRatio);

        if (shieldFillImage != null && shieldFillRect != null)
        {
            if (shield > 0.01f)
            {
                float shieldEnd = Mathf.Clamp01((curHp + shield) / totalPool);
                shieldFillRect.anchorMin = new Vector2(hpRatio, 0f);
                shieldFillRect.anchorMax = new Vector2(shieldEnd, 1f);
                shieldFillRect.offsetMin = Vector2.zero;
                shieldFillRect.offsetMax = Vector2.zero;
                if (!shieldFillImage.gameObject.activeSelf)
                    shieldFillImage.gameObject.SetActive(true);
            }
            else if (shieldFillImage.gameObject.activeSelf)
            {
                shieldFillImage.gameObject.SetActive(false);
            }
        }

        if (hpFillImage != null)
        {
            if (healFlashTimer > 0f)
            {
                healFlashTimer = Mathf.Max(0f, healFlashTimer - Time.deltaTime);
                hpFillImage.color = Color.Lerp(hpFillDefaultColor, HealFlashColor, healFlashTimer / 0.45f);
            }
            else if (hpFillImage.color != hpFillDefaultColor)
            {
                hpFillImage.color = hpFillDefaultColor;
            }
        }

        if (hpNumText != null)
        {
            string hpStr = Mathf.CeilToInt(curHp) + "/" + Mathf.CeilToInt(maxHp);
            if (shield > 0.01f)
                hpStr += "  <color=#66F0FF>" + Mathf.CeilToInt(shield) + "</color>";
            if (hpNumText.text != hpStr)
                hpNumText.text = hpStr;
        }
    }


    public override void Show()
    {
        base.Show();

        bookMenuTran = GetControl<Image>("BookMenu").transform;
        bookMenuTran.gameObject.SetActive(false);

        for (int i = 1; i <= 9; i++)
        {
            nineButtonList.Add(GetControl<Button>("Item_" + i.ToString()));
        }

        layoutGroupTran = GetControl<HorizontalLayoutGroup>("Layout").transform;

        monsterNumText = GetControl<TextMeshProUGUI>("MonsterNum");

        oneTwoThreeSpeedText = GetControl<TextMeshProUGUI>("123X");

        settingButton = GetControl<Button>("Setting");

        clockImage = GetControl<Image>("Clock");

        fetterGroupTran = this.transform.FindSon("Fetter");

        containerButton = GetControl<Button>("Container");

        //怪物属性提示
        monsterStatsTip = this.transform.FindSon("MonsterStatsTip").gameObject;
        iconImage = GetControl<Image>("Icon");
        hpSlider = GetControl<Slider>("HPSlider");
        hpNumText = GetControl<TextMeshProUGUI>("HPNum");
        InitMonsterShieldBar();

        armorTran = GetControl<HorizontalLayoutGroup>("ArmorGroup").transform as RectTransform;
        for (int i = 1; i <= 10; i++)
        {
            armorImageList.Add(GetControl<Image>("ArmorIcon" + i));
            armorImageList[i-1].gameObject.SetActive(false);
        }

        SetMonsterStatsTip(false);

        //血量
        hpScrollTran = this.transform.FindSon("HpScroll").GetComponent<RectTransform>();

        //金钱
        moneyTextComp = GetControl<TextMeshProUGUI>("MoneyNum");

        //蓝量
        mpScrollTran = this.transform.FindSon("MpScroll").GetComponent<RectTransform>();

    }


    public override void OnClick(string combinationName)
    {
        this.combinationName = combinationName;
        switch (combinationName)
        {
            case "Book":
                bookMenuTran.gameObject.SetActive(!bookMenuTran.gameObject.activeSelf);
                return;
            case "BuyButton":
                Buy();
                return;

            //物品栏
            case "Container":
                //打开选择面板
                OpenItemPanel();
                return;

           //倍速控制
            case "0.5":
                ChangeGameSpeed(0.5f);
                return;
            case "123":
                //如果是0.5倍速，就传入1，如果不是，就+1倍速
                ChangeGameSpeed(Time.timeScale = Time.timeScale == 0.5f ? 1 : Time.timeScale + 1);
                return;
            case "Pause":
                Pause();
                return;
            case "Setting":
                //设置
                OpenSetting();
                return;
        }

        switch (combinationName)
        {
            case "Item_1":
            case "Item_2":
            case "Item_3":
            case "Item_4":
            case "Item_5":
            case "Item_6":
            case "Item_7":
            case "Item_8":
            case "Item_9":
                
                break;
        }

        //纸张
        combinationName = combinationName.Substring(0,combinationName.LastIndexOf("_"));
        switch (combinationName)
        {
            case "O":
                CreatePreview(E_WallCombinationType.O);
                break;
            case "I":
                CreatePreview(E_WallCombinationType.I);
                break;
            case "S":
                CreatePreview(E_WallCombinationType.S);
                break;
            case "Z":
                CreatePreview(E_WallCombinationType.Z);
                break;
            case "短J":
                CreatePreview(E_WallCombinationType.短J);
                break;
            case "J":
                CreatePreview(E_WallCombinationType.J);
                break;
            case "L":
                CreatePreview(E_WallCombinationType.L);
                break;
            case "T":
                CreatePreview(E_WallCombinationType.T);
                break;
            case "N":
                CreatePreview(E_WallCombinationType.N);
                break;
            case "十字架":
                CreatePreview(E_WallCombinationType.十字架);
                break;
        }
    }

    public override void OnValueChanged(string objName, float value)
    {
        switch (objName)
        {
            case "HPSlider":
                RefreshMonsterHpAndShieldUI();
                break;
        }
    }



    public void InputDown(E_InputName inputName)
    {
        switch (inputName)
        {
            case E_InputName.MouseLeft:
                MouseLeftClick();
                //怪物属性提示
                MonsterStatsRayCheck();
                break;
            case E_InputName.MouseMiddle:
                MouseMiddleClick();
                break;
            case E_InputName.MouseRight:
                MouseRightClick();
                break;

            case E_InputName.E:
                //打开选择面板
                OpenItemPanel();
                break;
        }
    }

    public void MouseLeftClick()
    {
        if(isUpdatePreview)
        {
            //确定放置，把控件对象删除
            bool isPut = WallCombinationMgr.Instance().SurePut();
            if (isPut)
            {
                isUpdatePreview = false;

                //纸书这边不需要扣钱,因为扣钱是在购买纸张的时候扣除
                if (isPaper)
                {
                    Destroy(GetControl<Button>(combinationName).gameObject);
                }


                //鼠标提示移除
                Destroy(mouseInputUiTip);
            }

        }

        if(isOutlineArea && !isItemGiveUpdate)
        {
            UIMgr.Instance().ShowPanel<CharacterStatsPanel>("CharacterStatsPanel", E_CanvasLayer.other, (panel) =>
            {
                isUpdateCharacterStatsPanel = true;
                selectCharactComp = charactComp;
                panel.InitInfo(selectCharactComp);
            });
        }

        



        //如果物品栏有当前物品

        //如果物品栏没有当前物品
    }
    /// <summary>
    /// 鼠标中键按下
    /// </summary>
    public void MouseMiddleClick()
    {
        if(isUpdatePreview)
        {
            isUpdatePreview = false;

            //取消对这个组合的操作
            WallCombinationMgr.Instance().Cancel();
            if (isPaper)
            {
                bookMenuTran.gameObject.SetActive(true);
            }

            //鼠标提示移除
            Destroy(mouseInputUiTip);
        }
    }
    /// <summary>
    /// 鼠标右键按下
    /// </summary>
    public void MouseRightClick()
    {
        if (isUpdatePreview)
        {
            //进行旋转
            WallCombinationMgr.Instance().Rotate();
        }
    }

    /// <summary>
    /// 设置9张
    /// </summary>
    /// <param name="index"></param>
    /// <param name="itemPileUp"></param>
    public void SetNineImage(int index, PileUp itemPileUp)
    {
        GameObject obj = ResMgr.Instance().LoadRes<GameObject>(Consts.Res_UI_Other + "Item");
        RectTransform rect = nineButtonList[index - 1].GetComponent<RectTransform>();

        Item itemComp = obj.GetComponent<Item>();
        if(itemComp == null)
            itemComp = obj.AddComponent<Item>();
        itemComp.InitInfo(itemPileUp.tab, itemPileUp.spriteName, rect,rect);

    }

    /// <summary>
    /// 设置正处于预览状态并且是纸张
    /// </summary>
    /// <param name="isPaper"></param>
    public void SetUpdatePreviewAndIsPaper(bool isUpdatePreview,bool isPaper)
    {
        //并且处于预览状态
        this.isUpdatePreview = isUpdatePreview;
        this.isPaper = isPaper;
    }

    /// <summary>
    /// 打开物品栏
    /// </summary>
    void OpenItemPanel()
    {
        ItemPanel panel = UIMgr.Instance().GetPanel<ItemPanel>("ItemPanel");
        if (panel != null)
        {
            UIMgr.Instance().HidePanel("ItemPanel");
            return;
        }
        UIMgr.Instance().ShowPanel<ItemPanel>("ItemPanel", E_CanvasLayer.mid);
    }

    /// <summary>
    /// 切换物品栏
    /// </summary>
    public void ChangeItem()
    {

    }


    #region 书纸
    public void Buy()
    {
#warning 这里要足够钱才可进行购买,并且combinationTypeDict中并没有超过一定数量

        //可以播放一个抽纸的动画


        //随机取一个类型
        int r = Random.Range(0, 10);
        E_WallCombinationType combinationType = (E_WallCombinationType)r;

        if (combinationTypeDict.ContainsKey(combinationType))
            combinationTypeDict[combinationType]++;
        else
            combinationTypeDict.Add(combinationType, 1);

        //创建对象，添加按钮和图片控件脚本
        GameObject obj = new GameObject(combinationType.ToString() + "_" + combinationTypeDict[combinationType]);

        obj.AddComponent<Button>();
        paperImageComp = obj.AddComponent<Image>();

        //设置父对象Layout
        obj.transform.SetParent(layoutGroupTran, false);

        //设置大小
        (obj.transform as RectTransform).sizeDelta = combinationSize;

        //根据类型判断使用哪个纸
        switch (combinationType)
        {
            case E_WallCombinationType.O:
                SetPaperSprite("O纸");
                break;
            case E_WallCombinationType.I:
                SetPaperSprite("I纸");
                break;
            case E_WallCombinationType.S:
                SetPaperSprite("S纸");
                break;
            case E_WallCombinationType.Z:
                SetPaperSprite("Z纸");
                break;
            case E_WallCombinationType.短J:
                SetPaperSprite("短J纸");
                break;
            case E_WallCombinationType.J:
                SetPaperSprite("J纸");
                break;
            case E_WallCombinationType.L:
                SetPaperSprite("L纸");
                break;
            case E_WallCombinationType.T:
                SetPaperSprite("T纸");
                break;
            case E_WallCombinationType.N:
                SetPaperSprite("N纸");
                break;
            case E_WallCombinationType.十字架:
                SetPaperSprite("十字架纸");
                break;
        }
    }


    /// <summary>
    /// 创建预览
    /// </summary>
    /// <param name="combinationType"></param>
    void CreatePreview(E_WallCombinationType combinationType)
    {


        WallCombinationMgr.Instance().CreatePreview(levelName, combinationType,true);
        //书菜单隐藏
        bookMenuTran.gameObject.SetActive(false);

        SetUpdatePreviewAndIsPaper(true,true);
    }

    /// <summary>
    /// 设置创建的纸张图片
    /// </summary>
    /// <param name="resName">资源名字</param>
    void SetPaperSprite(string resName)
    {
        paperImageComp.sprite = ResMgr.Instance().LoadRes<Sprite>(Consts.Res_UI_Paper + resName);

        //由于有新加的按钮对象
        //再次寻找一次Button组件
        FindControlComp<Button>();
    } 
    #endregion

    /// <summary>
    /// 改变怪物数量显示
    /// </summary>
    public void ChangeMonsterNumShow(int num)
    {
        monsterNumText.text = num.ToString();
    }

    #region 游戏倍速
    public void ChangeGameSpeed(float gameSpeed)
    {
        if (gameSpeed > 3)
        {
            gameSpeed = 1;
        }
        Time.timeScale = gameSpeed;
        if (gameSpeed != 0.5f && gameSpeed != 0)
            oneTwoThreeSpeedText.text = gameSpeed.ToString() + "X";

        GetControl<Image>("Pause").sprite = pauseIcon;
    }
    void Pause()
    {
        if(Time.timeScale == 0)
        {
            ChangeGameSpeed(1);
            GetControl<Image>("Pause").sprite = pauseIcon;
        }
        else
        {
            //游戏倍速设置成0
            ChangeGameSpeed(0);
            GetControl<Image>("Pause").sprite = playIcon;
            MusicMgr.Instance().PlaySound(Consts.Res_Sound_UI + "暂停");
        }
    } 
    #endregion

    /// <summary>
    /// 设置面板
    /// </summary>
    void OpenSetting()
    {
        Pause();
        UIMgr.Instance().ShowPanel<SettingPanel>("GameSettingPanel", E_CanvasLayer.bot);
    }


    /// <summary>
    /// 鼠标提示
    /// </summary>
    /// <param name="isHasRightMouse"></param>
    /// <returns></returns>
    public GameObject SetMouseUITip(bool isHasRightMouse)
    {
        mouseInputUiTip = ResMgr.Instance().LoadRes<GameObject>(Consts.Res_UI_Other + "MouseInputTip");
        mouseInputUiTip.transform.SetParent(transform, false);
        MouseInputTip mouseInputTipComp = mouseInputUiTip.AddComponent<MouseInputTip>();

        mouseInputTipComp.Init(isHasRightMouse);

        return mouseInputUiTip;
    }


    #region 时钟
    /// <summary>
    /// 设置时钟图片
    /// </summary>
    public void SetClockSprite()
    {
        gameTime = LevelMgr.Instance().GameTime;

        if (gameTime == 0)
            clockTime = 0;
        else
            clockTime++;

        clockImage.sprite = ResMgr.Instance().LoadRes<Sprite>(Consts.Res_UI_Clock + clockTime.ToString());

    } 
    #endregion

    #region 描边边框
    public void OutlineFrame()
    {
        if (!isItemGiveUpdate)
        {
            if (EventSystem.current.IsPointerOverGameObject())
                return;
        }


        outlineFrameRay = Camera.main.ScreenPointToRay(Input.mousePosition);
        // 鼠标检测到场景物体时，切换当前对象的描边。
        if (Physics.Raycast(outlineFrameRay, out outlineFrameHit, 100, 1 << LayerMask.NameToLayer("Wall"), QueryTriggerInteraction.Ignore))
        {
            if (charactComp == outlineFrameHit.transform.GetComponent<Character>())
                return;

            if (charactComp != null)
                charactComp.SetOutline(false);

            charactComp = outlineFrameHit.transform.GetComponent<Character>();

            // 命中有效角色时显示悬停描边。
            if (charactComp != null)
            {
                charactComp.SetOutline(true);
                isOutlineArea = true;
            }
            else
            {
                isOutlineArea = false;
            }
        }
        else if (charactComp != null)
        {
            charactComp.SetOutline(false);
            isOutlineArea = false;

            if (isUpdateCharacterStatsPanel)
                return;

            charactComp = null;
        }

    } 
    #endregion

    #region 元素羁绊
    /// <summary>
    /// 添加元素羁绊
    /// </summary>
    /// <param name="elementTag">元素</param>
    /// <param name="elementSprite">显示的UI图片</param>
    public void AddElementFetter(E_ElementStats elementTag, Sprite elementSprite)
    {
        GameObject elementGridObj = ResMgr.Instance().LoadRes<GameObject>(Consts.Res_UI_Other + "ElementGrid");

        elementGridObj.transform.SetParent(fetterGroupTran, false);

        elementGroupObjDic.Add(elementTag, elementGridObj);

        //设置元素羁绊的图片
        Image image = elementGridObj.transform.FindSon("ElementImage").GetComponent<Image>();
        image.sprite = elementSprite;
        SetElementNum(elementTag, 1);
    }
    /// <summary>
    /// 移除元素羁绊
    /// </summary>
    /// <param name="elementTag"></param>
    public void RemoveElementFetter(E_ElementStats elementTag)
    {
        if (elementGroupObjDic.ContainsKey(elementTag))
        {
            //移除物体
            Destroy(elementGroupObjDic[elementTag]);
            elementGroupObjDic.Remove(elementTag);
        }
    }
    /// <summary>
    /// 设置元素羁绊数量
    /// </summary>
    /// <param name="elementTag">元素</param>
    /// <param name="value">数量</param>
    public void SetElementNum(E_ElementStats elementTag, int value)
    {
        if (elementGroupObjDic.ContainsKey(elementTag))
        {
            //设置元素羁绊的数量
            TextMeshProUGUI text = elementGroupObjDic[elementTag].transform.FindSon("ElementNum").GetComponent<TextMeshProUGUI>();
            text.text = value.ToString();

            //如果数量不足就移除这个元素羁绊
            if (value <= 0)
                RemoveElementFetter(elementTag);
        }

    } 
    #endregion


    public void ChangeHp(float hp)
    {
        Sprite fullHp = SpriteAtlasUIMgr.Instance().GetSpriteAtlas("Hp", "FullHp");
        Sprite halfHp = SpriteAtlasUIMgr.Instance().GetSpriteAtlas("Hp", "HalfHp");

        Image image = null;

        if (hpObjList.Count * 2 <= hp)
        {
            float value = Mathf.CeilToInt((hp - hpObjList.Count * 2) / 2f);
            for (int i = 1; i <= value; i ++)
            {
                GameObject nullHpObj = ResMgr.Instance().LoadRes<GameObject>(Consts.Res_UI_Other + "NullHp");
                nullHpObj.transform.SetParent(hpScrollTran);
                hpObjList.Add(nullHpObj);

                image = nullHpObj.transform.FindSon("ShowHp").GetComponent<Image>();
                if(image == null)
                    image = nullHpObj.transform.FindSon("ShowHp").AddComponent<Image>();
                image.sprite = fullHp; 
            }

            this.hp = hpObjList.Count * 2;

            if (hp % 2 != 0)
            {
                image.sprite = halfHp;
                this.hp--;
            }
        }
        else
        {

            while (this.hp != hp)
            {
                if (this.hp % 2 != 0)
                {
                    Destroy(hpObjList[hpObjList.Count - 1]);
                    hpObjList.RemoveAt(hpObjList.Count - 1);
                }
                else
                    hpObjList[hpObjList.Count - 1].transform.FindSon("ShowHp").GetComponent<Image>().sprite = halfHp;

                this.hp -= 1;


                if (this.hp <= 0)
                {
                    Debug.Log("游戏结束");
                    return;
                }
            }
        }
    }


    public void ChangeMoneyNum(float num)
    {
        moneyTextComp.text = num.ToString();
    }


    public void ChangeMp(float mp)
    {
        Sprite fullMp = SpriteAtlasUIMgr.Instance().GetSpriteAtlas("Mp", "FullMp");
        Sprite halfMp = SpriteAtlasUIMgr.Instance().GetSpriteAtlas("Mp", "HalfMp");

        Image image = null;

        if (mpObjList.Count * 2 <= mp)
        {
            float value = Mathf.CeilToInt((mp - mpObjList.Count * 2) / 2f);
            for (int i = 1; i <= value; i++)
            {
                GameObject nullMpObj = ResMgr.Instance().LoadRes<GameObject>(Consts.Res_UI_Other + "NullMp");
                nullMpObj.transform.SetParent(mpScrollTran);
                mpObjList.Add(nullMpObj);

                image = nullMpObj.transform.FindSon("ShowMp").GetComponent<Image>();
                if (image == null)
                    image = nullMpObj.transform.FindSon("ShowMp").AddComponent<Image>();
                image.sprite = fullMp;
            }

            this.mp = mpObjList.Count * 2;

            if (mp % 2 != 0)
            {
                image.sprite = halfMp;
                this.mp--;
            }
            else if (mpObjList.Count > 0)
            {
                mpObjList[mpObjList.Count - 1].transform.FindSon("ShowMp").GetComponent<Image>().sprite = fullMp;
            }
        }
        else
        {

            while (this.mp != mp)
            {
                if (this.mp % 2 != 0)
                {
                    Destroy(mpObjList[mpObjList.Count - 1]);
                    mpObjList.RemoveAt(mpObjList.Count - 1);
                }
                else if(mpObjList.Count > 0)
                    mpObjList[mpObjList.Count - 1].transform.FindSon("ShowMp").GetComponent<Image>().sprite = halfMp;

                this.mp -= 1;
            }
        }
    }


    /// <summary>
    /// 怪物属性射线检测
    /// </summary>
    void MonsterStatsRayCheck()
    {
        if (!isItemGiveUpdate && EventSystem.current.IsPointerOverGameObject())
        {
            ClearMonsterOutline();
            return;
        }

        monsterComp = null;
        monsterCheckRay = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(monsterCheckRay, out monsterCheckHit, 1000, 1 << LayerMask.NameToLayer("Monster")))
        {
            monsterComp = monsterCheckHit.transform.GetComponentInParent<Monster>();
            bool canShowMonster = monsterComp != null &&
                                  monsterComp.gameObject.activeInHierarchy &&
                                  monsterComp.CurrentHp > 0;
            isMonsterArea = canShowMonster;
            SetMonsterStatsTip(canShowMonster);

            if (!canShowMonster)
                monsterComp = null;
        }
        else
        {
            isMonsterArea = false;
            SetMonsterStatsTip(false);
        }

        UpdateMonsterOutline(monsterComp);
    }

    private void UpdateMonsterOutline(Monster targetMonster)
    {
        if (outlineMonsterComp == targetMonster)
            return;

        if (outlineMonsterComp != null)
            outlineMonsterComp.SetOutline(false, false);

        outlineMonsterComp = targetMonster;

        if (outlineMonsterComp != null)
            outlineMonsterComp.SetOutline(true, false);
    }

    private void ClearMonsterOutline()
    {
        if (outlineMonsterComp != null)
        {
            outlineMonsterComp.SetOutline(false, false);
            outlineMonsterComp = null;
        }
    }

    /// <summary>
    /// 设置怪物属性UI提示
    /// </summary>
    /// <param name="isActive">是否显示</param>
    /// <param name="monsterComp">怪物脚本</param>
    public void SetMonsterStatsTip(bool isActive)
    {
        if (monsterStatsTip == null)
            return;

        isActive = isActive && monsterComp != null &&
                   monsterComp.gameObject.activeInHierarchy &&
                   monsterComp.CurrentHp > 0;
        monsterStatsTip.SetActive(isActive);

        if (isActive)
        {
            //怪物Icon图标
            Sprite monsterIconSprite = SpriteAtlasUIMgr.Instance().GetSpriteAtlas("MonsterIcon", monsterComp.CharacterName);
            if(monsterIconSprite != null)
                iconImage.sprite = monsterIconSprite;

            RefreshMonsterHpAndShieldUI();

            if (monsterComp.CurrentDef <= 0)
            {
                for (int i = 0; i < armorImageList.Count; i++)
                {
                    armorImageList[i].gameObject.SetActive(false);
                }
                return;
            }
            switch (monsterComp.CurrentDef)
            {
                case <=10:
                    foreach (var item in armorImageList)
                        item.sprite = SpriteAtlasUIMgr.Instance().GetSpriteAtlas("Armor", "皮革盔甲");
                    break;
                case <= 20:
                    foreach (var item in armorImageList)
                        item.sprite = SpriteAtlasUIMgr.Instance().GetSpriteAtlas("Armor", "铁盔甲");
                    break;
                case <= 30:
                    foreach (var item in armorImageList)
                        item.sprite = SpriteAtlasUIMgr.Instance().GetSpriteAtlas("Armor", "金盔甲");
                    break;
                case <= 40:
                    foreach (var item in armorImageList)
                        item.sprite = SpriteAtlasUIMgr.Instance().GetSpriteAtlas("Armor", "钻石盔甲");
                    break;
                default:
                    foreach (var item in armorImageList)
                        item.sprite = SpriteAtlasUIMgr.Instance().GetSpriteAtlas("Armor", "下界盔甲");
                    break;
            }
            
            float num = monsterComp.CurrentDef % 10;
            if (num == 0)
                num = 10;
            for (int i = 1; i <= armorImageList.Count; i++)
            {
                if(i <= num)
                    armorImageList[i - 1].gameObject.SetActive(true);
                else
                    armorImageList[i - 1].gameObject.SetActive(false);
            }
        }
    }


    private void OnDisable()
    {
        EventEnterMgr.Instance().RemoveListener<E_InputName>("键盘某键按下", InputDown);
    }
}






