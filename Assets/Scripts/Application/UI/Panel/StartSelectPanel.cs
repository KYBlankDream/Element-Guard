using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StartSelectPanel : ModeLevelSelectBase
{

    public override void Show()
    {
        moveRectTranTag = "this";
        contentTran = this.transform.FindSon("ModeContent") as RectTransform;

        base.Show();
    }

    public override void OnClick(string objName)
    {
        switch (objName)
        {
            case "BackButton":
                UIMgr.Instance().HidePanel("StartSelectPanel");
                break;
        }
    }


    protected override void ItemClickEvent()
    {
        switch (currentIndex)
        {
            case 0:
                AdventureMode();
                break;
            case 1:
                RecreationMode();
                break;
        }
    }

    void AdventureMode()
    {
        UIMgr.Instance().HidePanel("StartSelectPanel");
        //选择冒险模式的地图
        UIMgr.Instance().ShowPanel<AdventureModeSelectPanel>("AdventureModeSelectPanel");
    }

    void RecreationMode()
    {
        //打开娱乐模式
        Debug.Log("娱乐模式");
    }
}
