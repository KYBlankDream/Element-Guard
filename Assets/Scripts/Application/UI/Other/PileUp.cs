using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.U2D;
using UnityEngine.UI;

/// <summary>
/// 堆叠
/// </summary>
public class PileUp : MonoBehaviour
{
    public ItemInfo itemInfo;

    public int id;
    public string itemName;
    public string itemDescription;
    public bool isCanPileUp;//是否能堆叠
    public int maxPileUpNum = 64;//最大数量
    public bool isBelongWall;//是否属于墙

    public float needMoney;//需要的金钱

    public string spriteName;//图片路径
    public E_UITab tab;//页签

    public GamePanel gamePanel;

    public Image image;
    TextMeshProUGUI textComp;//数量显示的文本组件

    public virtual void InitInfo(RectTransform rect = null)
    {
        GameObject imageObj = this.transform.FindSon("Icon").gameObject;
        GameObject textObj = this.transform.FindSon("Num").gameObject;

        RectTransform imageRect = imageObj.GetComponent<RectTransform>();
        RectTransform textRect = textObj.GetComponent<RectTransform>();

        image = imageObj.GetComponent<Image>();
        if(image == null )
            image = imageObj.AddComponent<Image>();

        Button button = this.gameObject.GetComponent<Button>();
        if(button == null)
            button = this.gameObject.AddComponent<Button>();

        textComp = textObj.GetComponent<TextMeshProUGUI>();
        if(textComp == null )
            textComp = textObj.AddComponent<TextMeshProUGUI>();

        //设置大小
        if(rect != null)
        {
            this.GetComponent<RectTransform>().sizeDelta = rect.sizeDelta;
            imageRect.sizeDelta = rect.sizeDelta;
            textRect.sizeDelta = rect.sizeDelta * 0.6f;
            textComp.fontSize = rect.sizeDelta.x / 2;
        }

        imageRect.anchoredPosition = new Vector2(imageRect.sizeDelta.x/2, -imageRect.sizeDelta.y/2);

        gamePanel = UIMgr.Instance().GetPanel<GamePanel>("GamePanel");


        switch (tab)
        {
            case E_UITab.BackPack:
                image.sprite = ResMgr.Instance().LoadRes<SpriteAtlas>(Consts.Res_UI_Items + E_UITab.BuyItem.ToString()).GetSprite(spriteName);
                break;
            default:
                image.sprite = ResMgr.Instance().LoadRes<SpriteAtlas>(Consts.Res_UI_Items + tab.ToString()).GetSprite(spriteName);
                break;
        }


        itemName = image.sprite.name;
        itemName = itemName.Substring(0,itemName.IndexOf("("));
        this.name = itemName;


        itemInfo = DataMgr.Instance().GetItemInfo(itemName);
        if (itemInfo == null)
            return;
        id = itemInfo.itemId;
        itemDescription = itemInfo.itemDescription;
        isCanPileUp = itemInfo.isCanPileUp;
        maxPileUpNum = itemInfo.maxPileUpNum;
        needMoney = itemInfo.GetCreateMoney();
        isBelongWall = itemInfo.isBelongWall;

        itemInfo.tab = tab; 

        if (itemInfo.atlasPath == null)
            itemInfo.atlasPath = Consts.Res_UI_Items + tab.ToString();
        if (itemInfo != null)
        {
            itemInfo.spriteName = itemName;
            switch (tab)
            {
                case E_UITab.BackPack:
                    itemInfo.objPath = Consts.Res_PlaneAndBuild + E_UITab.BuyItem.ToString() + "/" + itemName;
                    break;
                default:
                    itemInfo.objPath = Consts.Res_PlaneAndBuild + tab.ToString() + "/" + itemName;
                    break;
            }
            
        }



        itemInfo.SetCurrentNum(itemInfo.itemId);

        ChangeNumTextComp();
    }


    void ChangeNumTextComp()
    {
        if (itemInfo != null && itemInfo.currentNum > 1 && tab == E_UITab.BackPack)
            textComp.text = itemInfo.currentNum.ToString();
        else
            textComp.text = "";
    }


    public void InputDown(E_InputName inputName)
    {
        switch (inputName)
        {
            case E_InputName.Num1:
            case E_InputName.Num2:
            case E_InputName.Num3:
            case E_InputName.Num4:
            case E_InputName.Num5:
            case E_InputName.Num6:
            case E_InputName.Num7:
            case E_InputName.Num8:
            case E_InputName.Num9:
                gamePanel.SetNineImage(int.Parse(inputName.ToString().Substring(3)), this);
                break;
        }
    }



}
