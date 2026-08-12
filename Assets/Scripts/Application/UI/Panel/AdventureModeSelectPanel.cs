using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

public class AdventureModeSelectPanel : ModeLevelSelectBase
{
    List<LevelInfo> levelInfoList = new List<LevelInfo>();
    public override void Show()
    {
        moveRectTranTag = "parent";

        contentTran = this.transform.FindSon("LevelContent") as RectTransform;

        levelInfoList = DataMgr.Instance().GetAllLevelInfo();

        for (int i = 0; i < levelInfoList.Count; i++)
        {
            GameObject obj = ResMgr.Instance().LoadRes<GameObject>(Consts.Res_UI_Other + "LevelSelect");
            obj.transform.SetParent(contentTran.transform, false);
            RectTransform rect = obj.GetComponent<RectTransform>();

            Image iamgeComp = rect.FindSon("LevelButton").GetComponent<Image>();
            TextMeshProUGUI text = rect.FindSon("LevelNameText").GetComponent<TextMeshProUGUI>();

            iamgeComp.sprite = SpriteAtlasUIMgr.Instance().GetSpriteAtlas("Level", levelInfoList[i].levelSpriteResName);
            text.text = levelInfoList[i].levelName;
        }

        base.Show();
    }

    public override void OnClick(string objName)
    {
        switch (objName)
        {
            case "BackButton":
                UIMgr.Instance().HidePanel("AdventureModeSelectPanel");
                UIMgr.Instance().ShowPanel<StartSelectPanel>("StartSelectPanel");
                break;
        }
    }

    protected override void ItemClickEvent()
    {
        UIMgr.Instance().HidePanel("AdventureModeSelectPanel");
        SceneMgr.Instance().LoadSceneAsync("MainScene",
                () =>
                {
                    //加载进度条
                    
                },
                () =>
                {

                    //加载完之后再进行怪物的生成倒计时 并展开场景
                    //在场景加载完成之后
                    LevelMgr.Instance().StartLevel(currentIndex + 1);
                    GameMgr.Instance().InitInfo();
                });
    }

}
