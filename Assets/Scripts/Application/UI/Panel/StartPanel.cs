using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StartPanel : UIBasePanel,IPointerMoveHandler,IPointerExitHandler
{

    public MainPlayer mainPlayer;
    Vector3 pos;

    public Illumination illumination;

    private void Start()
    {
        mainPlayer = GameObject.Find("史蒂夫").GetComponent<MainPlayer>();
        illumination = GameObject.Find("太阳").GetComponent<Illumination>();

        // 添加音效（优化版）
        AddUIAudioEvents(GetAllControl<Button>());
    }

    public override void OnClick(string objName)
    {
        switch (objName)
        {
            case "开始游戏":
                UIMgr.Instance().ShowPanel<StartSelectPanel>("StartSelectPanel");
                break;

            case "选项":
                UIMgr.Instance().ShowPanel<SettingPanel>("SettingPanel");
                break;

            case "关于":

                break;

            case "退出游戏":
                Application.Quit();
                break;

            case "白天":
                illumination.SetDay();
                break;

            case "黑天":
                illumination.SetNight();
                break;
        }
    }


    public void OnPointerMove(PointerEventData eventData)
    {
        pos = eventData.position;
        pos.z = 8;

        mainPlayer.isUpdateLookAt = false;
        mainPlayer.SetHeadRotation(pos);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        mainPlayer.isUpdateLookAt = true;
    }
}
