using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ElementItem : MonoBehaviour
{
    public E_ElementStats elementState;
    RectTransform canvasRect;
    RectTransform rect;
    Vector2 point;

    Item item;

    GamePanel gamePanel;

    GameObject mouseInputUiTip;

    private void Start()
    {
        EventEnterMgr.Instance().AddListener<E_InputName>("键盘某键按下", InputDown);

    }

    public void InitInfo(Item item,Sprite sprite,E_ElementStats element)
    {
        canvasRect = UIMgr.Instance().canvas;
        this.transform.SetParent(UIMgr.Instance().canvas.transform);

        this.item = item;

        Image image = this.GetComponent<Image>();
        if(image == null )
            image = this.AddComponent<Image>();
        image.sprite = sprite;

        elementState = element;

        rect = GetComponent<RectTransform>();
        rect.sizeDelta = Vector3.one * 100;

        SomeSceneSet();

    }

    private void Update()
    {
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, Input.mousePosition, null, out point))
            rect.anchoredPosition = point;

    }

    void InputDown(E_InputName inputName)
    {
        switch (inputName)
        {

            case E_InputName.MouseLeft:
                if (gamePanel.isOutlineArea)
                {
                    //如果有元素，就不添加
                    if (gamePanel.charactComp.IsHasElement())
                        return;

                    //鼠标下的物体添加元素
                    gamePanel.charactComp.AddElement(elementState);
                    //左侧元素栏添加显示
                    ElementMgr.Instance().AddElement(elementState);
                    //还需要扣钱
                    LevelMgr.Instance().ChangeMoney(-item.needMoney);
                    //游戏面板中的是否正在道具给予设置为false
                    gamePanel.isItemGiveUpdate = false;
                    //移除鼠标放置提示
                    Destroy(mouseInputUiTip);
                    //移除自己
                    Destroy(this.gameObject);
                }
                    break;
            case E_InputName.MouseMiddle:
                //游戏面板中的是否正在道具给予设置为false
                gamePanel.isItemGiveUpdate = false;
                //移除鼠标放置提示
                Destroy(mouseInputUiTip);
                //移除自己
                Destroy(this.gameObject);
                break;
        }

    }


    void SomeSceneSet()
    {
        gamePanel = UIMgr.Instance().GetPanel<GamePanel>("GamePanel");
        gamePanel.isItemGiveUpdate = true;

        mouseInputUiTip = gamePanel.SetMouseUITip(false);
    }


    private void OnDisable()
    {
        EventEnterMgr.Instance().RemoveListener<E_InputName>("键盘某键按下", InputDown);
    }
}
