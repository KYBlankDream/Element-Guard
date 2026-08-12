using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.U2D;
using UnityEngine.UI;

public class ItemPanel : UIBasePanel,IPointerDownHandler
{
    int a = 61;
    Scrollbar scrollbar;
    RectTransform itemViewTran;
    RectTransform itemContentTran;
    RectTransform backPackUpContentTran;
    RectTransform backPackDownContentTran;

    Transform itemSelectTran;
    Transform backPackTran;
    Transform itemTabTran;
    Transform backPackTabTran;

    float col;//行数和每行的具体0.几
    float forwardCol;//上一行的临界值
    float backCol;//下一行的临界值

    bool addOrRemove;//增加还是减少

    bool contentCanMove;

    E_UITab currentTab;//当前页签
    SpriteAtlas atlas;//图集
    Dictionary<E_UITab, GameObject> tabObjDic = new Dictionary<E_UITab, GameObject>();//不同页签的tab对象
    Dictionary<E_UITab,List<string>> uiTabList = new Dictionary<E_UITab, List<string>>();//用按钮控制每个标签，单击按钮时切换UItab，并且执行SetCol
    List<GameObject> itemList = new List<GameObject>();//页签内的道具对象




    public override void Show()
    {
        base.Show();

        scrollbar = GetControl<Scrollbar>("VerticalScroll");
        itemViewTran = this.transform.FindSon("ItemView").GetComponent<RectTransform>();
        itemContentTran = this.transform.FindSon("ItemContent").GetComponent<RectTransform>();
        backPackUpContentTran = this.transform.FindSon("BackPackUpContent").GetComponent<RectTransform>();
        backPackDownContentTran = this.transform.FindSon("BackPackDownContent").GetComponent<RectTransform>();
        itemSelectTran = this.transform.FindSon("ItemSelectPanel");
        backPackTran = this.transform.FindSon("BackPackPanel");

        itemTabTran = this.transform.FindSon("ItemTab");
        backPackTabTran = this.transform.FindSon("BackPackTab");
        uiTabList = SpriteAtlasUIMgr.Instance().GetItemSpriteAtlasFile();


        currentTab = LevelMgr.Instance().CurrentTab;
        

        //图集
        atlas = ResMgr.Instance().LoadRes<SpriteAtlas>(Consts.Res_UI_Atlas + "Tab");

        CreateUiTab();
        OnClick(currentTab.ToString()) ;

    }

    public override void Update()
    {
        base.Update();
    }

    public override void OnClick(string objName)
    {
        switch (objName)
        {

            case "FunctionItem":
                SetCurrentUiTab(E_UITab.FunctionItem);
                ResetSprite(E_UITab.FunctionItem);
                break;
            case "AtkWall":
                SetCurrentUiTab(E_UITab.AtkWall);
                ResetSprite(E_UITab.AtkWall);
                break;
            case "Ore":
                SetCurrentUiTab(E_UITab.Ore);
                ResetSprite(E_UITab.Ore);
                break;
            case "Element":
                SetCurrentUiTab(E_UITab.Element);
                ResetSprite(E_UITab.Element);
                break;
            case "BuyItem":
                SetCurrentUiTab(E_UITab.BuyItem);
                ResetSprite(E_UITab.BuyItem);
                break;
            case "BackPack":
                SetCurrentUiTab(E_UITab.BackPack);
                ResetSprite(E_UITab.BackPack);
                break;
        }
    }
    void CreateUiTab()
    {
        int i = 1;

        foreach (E_UITab tab in uiTabList.Keys)
        {
            GameObject obj = new GameObject(tab.ToString());
            tabObjDic.Add(tab, obj);

            Image image = obj.AddComponent<Image>();
            Button button = obj.AddComponent<Button>();

            button.transition = Selectable.Transition.SpriteSwap;

            switch (tab)
            {
                case E_UITab.BackPack:
                    obj.transform.SetParent(backPackTabTran.transform, false);
                    image.sprite = atlas.GetSprite("tab-1");
                    break;

                default:

                    obj.transform.SetParent(itemTabTran.transform, false);
                    //图片脚本中的图片
                    image.sprite = atlas.GetSprite("tab" + i.ToString());

                    i++;
                    break;
            }

            //页签上的图片或文字
            GameObject objSon = new GameObject("");
            objSon.transform.SetParent(obj.transform, false);
            Image sonImage = objSon.AddComponent<Image>();
            objSon.GetComponent<RectTransform>().sizeDelta = Vector2.one * 50;

            sonImage.sprite = ResMgr.Instance().LoadRes<SpriteAtlas>(Consts.Res_UI_Items + tab.ToString()).GetSprite(uiTabList[tab][0]);

        }
        FindControlComp<Button>();
        FindControlComp<Image>();
    }
    void ResetSprite(E_UITab tab)
    {
        int i = 1;

        foreach (E_UITab item in uiTabList.Keys)
        {
            Image image = GetControl<Image>(item.ToString());
            switch (item)
            {
                case E_UITab.BackPack:
                    if (item.ToString().Equals(tab.ToString()))
                    {
                        image.sprite = atlas.GetSprite("tab-11");
                        //image.transform.SetParent(itemSelectTran, true);
                    }
                    else
                    {
                        //图片脚本中的图片
                        image.sprite = atlas.GetSprite("tab-1");
                        //重回父物体
                        //image.transform.SetParent(itemTabTran.transform, false);
                    }
                    break;
                default:
                    if (item.ToString().Equals(tab.ToString()))
                    {
                        image.sprite = atlas.GetSprite("tab" + (i.ToString() + i.ToString()));
                        //image.transform.SetParent(itemSelectTran, true);
                    }
                    else
                    {
                        //图片脚本中的图片
                        image.sprite = atlas.GetSprite("tab" + i.ToString());
                        //重回父物体
                        //image.transform.SetParent(itemTabTran.transform, false);
                    }

                    i++;

                    break;
            }

        }

    }
    /// <summary>
    /// 设置页签
    /// </summary>
    public void SetCurrentUiTab(E_UITab uiTab)
    {

        currentTab = uiTab;
        ClearBeforeObj();

        switch (currentTab)
        {
            case E_UITab.BackPack:
                //需要从背包中获得图片
                List<ItemInfo> list = BackPackMgr.Instance().GetAllItemInfo();
                for (int i = 0; i < list.Count; i++)
                {
                    AddSprite(list[i].spriteName, backPackUpContentTran);
                }

                itemSelectTran.gameObject.SetActive(false);
                backPackTran.gameObject.SetActive(true);
                break;

            default:
                //需要从文件夹中获得图片,用字典最好，分辨页签
                for (int i = 0; i < uiTabList[currentTab].Count; i++)
                {
                    AddSprite(uiTabList[currentTab][i],itemContentTran);
                }
                itemSelectTran.gameObject.SetActive(true);
                backPackTran.gameObject.SetActive(false);
                break;
        }


        SetCol();

    }

    void AddSprite(string spriteName,Transform parent)
    {
        GameObject obj = ResMgr.Instance().LoadRes<GameObject>(Consts.Res_UI_Other + "Item");

        Item itemComp = obj.GetComponent<Item>();

        if (itemComp == null)
            itemComp = obj.AddComponent<Item>();

        obj.transform.SetParent(parent,false);

        itemComp.InitInfo(currentTab, spriteName);

        itemList.Add(obj);

    }



    void ClearBeforeObj()
    {
        for (int i = 0; i < itemList.Count; i++)
        {
            Destroy(itemList[i]);
        }
        itemList.Clear();
    }

    void SetCol()
    {
        GridLayoutGroup gridLayout = itemContentTran.GetComponent<GridLayoutGroup>();
        int h = itemContentTran.childCount / gridLayout.constraintCount  + 1;

        float height = (gridLayout.cellSize.y+gridLayout.spacing.y) * h;
        itemContentTran.sizeDelta = new Vector2 (itemContentTran.sizeDelta.x,height);

        col = (int)((itemContentTran.rect.height - itemViewTran.rect.height) / a);//行数
        if (col < 1)
            scrollbar.interactable = false;

        col = (float)(1 / col);
        forwardCol = 0;
        backCol = col;
    }

    public override void OnValueChanged(string objName, float value)
    {
        if (value < forwardCol)
        {
            addOrRemove = false;
            backCol -= col;
            forwardCol = backCol - col;

            contentCanMove = true;
        }

        if ((value >= backCol))
        {
            addOrRemove = true;
            forwardCol = backCol;
            backCol += col;

            contentCanMove = true;
        }

        if (!contentCanMove)
            return;
        switch (objName)
        {
            case "VerticalScroll":
                if(addOrRemove)
                    itemContentTran.anchoredPosition += Vector2.up * a;
                else
                    itemContentTran.anchoredPosition -= Vector2.up * a;
                break;
        }
        contentCanMove = false;
    }


    public void OnPointerDown(PointerEventData eventData)
    {
        GamePanel gamePanel = UIMgr.Instance().GetPanel<GamePanel>("GamePanel");
        if(IsPointerOverButton(eventData, gamePanel.containerButton))
        {
            gamePanel.containerButton.onClick.Invoke();
        }
        else
        {
            eventData.Use();
        }
    }
    bool IsPointerOverButton(PointerEventData eventData, Button button)
    {
        if (button == null) return false;

        // 使用 UI Raycast 检查点击是否在指定按钮上
        List<RaycastResult> results = new List<RaycastResult>();
        
        UIMgr.Instance().eventSystem.RaycastAll(eventData, results);

        foreach (RaycastResult result in results)
        {
            if (result.gameObject == button.gameObject)
            {
                return true;
            }
        }
        return false;
    }


    public override void Hide()
    {
        base.Hide();
        LevelMgr.Instance().CurrentTab = currentTab;
        uiTabList.Clear();

    }

}
