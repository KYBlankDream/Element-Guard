using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.U2D;
using UnityEngine.UI;

public class Item : PileUp,IPointerEnterHandler,IPointerExitHandler,IPointerUpHandler
{
    RectTransform rectTran;

    UIBasePanel panel;

    private void Start()
    {
        panel = this.GetComponentInParent<ItemPanel>();
        if(panel == null)
            panel = this.GetComponentInParent<GamePanel>();
    }

    public void InitInfo(E_UITab tab,string spriteName,Transform parent = null, RectTransform rect = null)
    {
        this.gameObject.layer = 5;

        rectTran = this.transform.GetComponent<RectTransform>();

        this.tab = tab;//属于哪个页签

        if(parent != null)
            this.transform.SetParent(parent, false);

        this.spriteName = spriteName;
        


        BoxCollider2D box = this.gameObject.GetComponent<BoxCollider2D>();
        if(box == null)
            box = this.gameObject.AddComponent<BoxCollider2D>();
        box.isTrigger = true;


        InitInfo(rect);//父物体的初始化


    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        panel.ChangeItemNameAndDescription(itemName, itemDescription);
        panel.ChangeItemMoney(needMoney);
        panel.blackBack.gameObject.SetActive(true);
        EventEnterMgr.Instance().AddListener<E_InputName>("键盘某键按下", InputDown);

    }

    public void OnPointerExit(PointerEventData eventData)
    {
        panel.blackBack.gameObject.SetActive(false);
        EventEnterMgr.Instance().RemoveListener<E_InputName>("键盘某键按下", InputDown);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        //如果系统的钱不足需要的钱
        if(LevelMgr.Instance().Money < needMoney)
        {
            //提示金钱不足
            Debug.LogWarning("金钱不足");
            return;
        }

        //如果是购买道具
        if(tab == E_UITab.BuyItem)
        {
            if (itemInfo == null)
                Debug.LogError("当前没有这个道具的信息");
            if(BackPackMgr.Instance().GetItemInfo(id) == null)
                itemInfo.currentNum = 0;
            //那么这里就是购买
            BackPackMgr.Instance().AddItem(this);
            LevelMgr.Instance().ChangeMoney(-needMoney);
        }
        else
        {
#warning 现在是道具的数据并不完整，写完整之后这个可以删除
            if(itemInfo == null)
            {
                WallCombinationMgr.Instance().CreatePreview(Consts.Res_PlaneAndBuild + tab.ToString() + "/" + itemName, E_WallCombinationType.一个方块, isBelongWall);
            }
            else
            {
                switch (tab)
                {
                    case E_UITab.Element:
                        GameObject obj = new GameObject(itemName);
                        ElementItem elementComp = obj.AddComponent<ElementItem>();

                        elementComp.InitInfo(this,image.sprite, (E_ElementStats)Enum.Parse(typeof(E_ElementStats), itemName));

                        gamePanel.SetUpdatePreviewAndIsPaper(false, false);
                        break;

                    default:
                        WallCombinationMgr.Instance().CreatePreview(this, E_WallCombinationType.一个方块, isBelongWall);

                        gamePanel.SetMouseUITip(true);

                        //并且处于预览状态
                        gamePanel.SetUpdatePreviewAndIsPaper(true,false);

                        break;
                }
            }

            UIMgr.Instance().HidePanel("ItemPanel");

        }
    }
    
}
