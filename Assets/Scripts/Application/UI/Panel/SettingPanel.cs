using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : UIBasePanel
{
    //分辨率部分
    TextMeshProUGUI resolutionRatioText;//分辨率显示的文本
    RectTransform resolutionRatioSelectPanel;//分辨率选择的面板
    ToggleGroup resolutionSelectToggleGroup;//分辨率开关组

    List<Vector2> resolutionRatioList;//分辨率的值列表
    Toggle fullScreenToggle;//全屏开关
    List<Toggle> resolutionRatioToggleList = new List<Toggle>();//所有分辨率开关
    List<TextMeshProUGUI> resolutionRatioTextList = new List<TextMeshProUGUI>();//所有分辨率的显示文本


    //玩家纹理
    Image playerTextureImage;//玩家纹理图片组件
    Sprite sp;


    //音效组件
    Slider musicSlider;
    Slider soundSlider;

    //开关组
    Toggle dayToggle;
    Toggle dayAndNightToggle;
    Toggle nightToggle;

    //Video过场视频对象
    interlude o;

    public override void Awake()
    {
        base.Awake();

        EventEnterMgr.Instance().AddListener<E_InputName>("键盘某键按下", InputDown);
    }

    private void Start()
    {
        //分辨率部分

        //分辨率显示的分辨率大小
        resolutionRatioText = GetControl<TextMeshProUGUI>("ResolutionRatioText");

        //分辨率的选择组
        resolutionSelectToggleGroup = GetControl<ToggleGroup>("SelectGroup");
        //全屏开关
        fullScreenToggle = GetControl<Toggle>("FullScreenToggle");

        //分辨率选择的面板
        Image rrsp = GetControl<Image>("ResolutionRatioSelectPanel");
        if(rrsp != null)
        {
            resolutionRatioSelectPanel = rrsp.rectTransform;
            //先创建列表再把面板隐藏
            CreateResolutionRatioList();
            SetResolutionRatioSelectPanelActive(false);
        }

#warning 这里还需重新设置，需要重新从表里读取纹理
        //玩家纹理部分
        playerTextureImage = GetControl<Image>("PlayerTextureButton");
        if(playerTextureImage != null)
        {
            if (sp != null)
                playerTextureImage.sprite = sp;
            else
                playerTextureImage.sprite = ResMgr.Instance().LoadRes<Sprite>(Consts.Res_Texture + "史蒂夫");
        }

        //
        musicSlider = GetControl<Slider>("MusicSlider");
        soundSlider = GetControl<Slider>("SoundSlider");
        musicSlider.value = MusicMgr.Instance().musicVolume;
        soundSlider.value = MusicMgr.Instance().soundVolume;

        //
        dayToggle = GetControl<Toggle>("DayToggle");
        dayAndNightToggle = GetControl<Toggle>("DayAndNightToggle");
        nightToggle = GetControl<Toggle>("NightToggle");
        if(dayToggle != null && dayAndNightToggle != null && nightToggle != null)
        {
            switch (GameMgr.Instance().dayOrNight)
            {
                case E_GameDayAndNight.Day:
                    dayToggle.isOn = true;
                    break;
                case E_GameDayAndNight.DayAndNightCycle:
                    dayAndNightToggle.isOn = true;
                    break;
                case E_GameDayAndNight.Night:
                    nightToggle.isOn = true;
                    break;
            }
        }

    }


    public override void Update()
    {
        base.Update();

        //分辨率选择窗口移动
        if (resolutionRatioSelectPanel!= null && resolutionRatioSelectPanel.gameObject.activeSelf)
        {
            if (resolutionRatioSelectPanel.anchoredPosition.x >= 0)
                return;
            resolutionRatioSelectPanel.anchoredPosition += Vector2.right * 30;
        }
    }

    /// <summary>
    /// 创建分辨率列表
    /// </summary>
    private void CreateResolutionRatioList()
    {
        resolutionRatioList = new List<Vector2>() { new Vector2(640, 480), new Vector2(800, 600), new Vector2(1024, 768), new Vector2(1280, 720), new Vector2(1360, 768), new Vector2(1680, 1050), new Vector2(1920, 1080) };
        for (int i = 0; i < resolutionRatioList.Count; i++)
        {
            RectTransform resolutionRatioSelectTran = ResMgr.Instance().LoadRes<GameObject>(Consts.Res_UI_Other + "ResolutionRatioSelect").transform as RectTransform;
            resolutionRatioSelectTran.SetParent(resolutionSelectToggleGroup.transform,false);

            string name = resolutionRatioList[i].x.ToString() + "*" + resolutionRatioList[i].y.ToString();

            RectTransform toggleTran = resolutionRatioSelectTran.FindSon("Toggle") as RectTransform;
            toggleTran.name = name + "Toggle";
            Toggle toggleComp = toggleTran.GetComponent<Toggle>();
            toggleComp.group = resolutionSelectToggleGroup;
            resolutionRatioToggleList.Add(toggleComp);
            if (i == resolutionRatioList.Count - 1)
                toggleComp.isOn = true;

            RectTransform labelTran = resolutionRatioSelectTran.FindSon("Label") as RectTransform;
            labelTran.name = name + "Text";
            TextMeshProUGUI labelComp = labelTran.GetComponent<TextMeshProUGUI>();
            labelComp.text = name;
            resolutionRatioTextList.Add(labelComp);
        }
        FindControlComp<Toggle>();
        FindControlComp<TextMeshProUGUI>();
    }
    void SetResolutionRatioSelectPanelActive(bool isActive)
    {
        if (!isActive)
        {
            resolutionRatioSelectPanel.anchoredPosition = new Vector2(-250, resolutionRatioSelectPanel.anchoredPosition.y);
        }
        resolutionRatioSelectPanel.gameObject.SetActive(isActive);
    }

    void InputDown(E_InputName inputName)
    {
        switch (inputName)
        {
            case E_InputName.Esc:
                UIMgr.Instance().HidePanel("SettingPanel");
                UIMgr.Instance().HidePanel("GameSettingPanel");
                break;
        }
    }

    public override void OnClick(string objName)
    {
        switch (objName)
        {
            //分辨率选择按钮
            case "ResolutionRatioSelectButton":
                SetResolutionRatioSelectPanelActive(resolutionRatioSelectPanel.gameObject.activeSelf ? false : true);
                break;
            //按键按钮
            case "KeyDownButton":
                UIMgr.Instance().ShowPanel<KeyDownPanel>("KeyDownPanel");
                break;

            case "PlayerTextureButton":
                ImageUploader iu = new ImageUploader();
                iu.UploadImage();
                sp = iu.GetSprite();
                playerTextureImage.sprite = sp;
                break;

            case "PlayterTextureClearButton":
                ImageUploader i = new ImageUploader();
                i.SetMaterialTexture(ResMgr.Instance().LoadRes<Texture>(Consts.Res_Texture + "史蒂夫"));
                playerTextureImage.sprite = ResMgr.Instance().LoadRes<Sprite>(Consts.Res_Texture + "史蒂夫");
                break;

            case "BackButton":
                UIMgr.Instance().HidePanel("SettingPanel");
                break;

            //游戏内设置选项

            //返回游戏按钮:
            case "BackGameButton":
                UIMgr.Instance().HidePanel("GameSettingPanel");
                break;
            //重新开始按钮
            case "RestartButton":

                break;
            //返回主页按钮
            case "HomePageButton":
                SceneMgr.Instance().LoadSceneAsync("StartScene", () =>
                {
                    this.o = ResMgr.Instance().LoadRes<GameObject>(Consts.Res_UI_Other + "interlude").GetComponent<interlude>();
                }, () =>
                {
                    if(o!=null)
                        o.Hide();
                    UIMgr.Instance().HidePanel("GameSettingPanel");
                    LevelMgr.Instance().EndLevel();
                });
                break;
            //退出游戏按钮
            case "ExitGameButton":
                Application.Quit();
                break;
        }
    }

    public override void OnValueChanged(string objName, bool isOn)
    {
        for (int i = 0; i < resolutionRatioToggleList.Count; i++)
        {
            if (resolutionRatioToggleList[i].name == objName)
            {
                Screen.SetResolution((int)resolutionRatioList[i].x, (int)resolutionRatioList[i].y, fullScreenToggle.isOn);
                resolutionRatioToggleList[i].isOn = isOn;
                resolutionRatioText.text = resolutionRatioTextList[i].text;
            }
        }
        switch (objName)
        {
            case "FullScreenToggle":
                for (int i = 0; i < resolutionRatioToggleList.Count; i++)
                {
                    if (resolutionRatioToggleList[i].isOn)
                    {
                        Screen.SetResolution((int)resolutionRatioList[i].x, (int)resolutionRatioList[i].y, isOn);
                    }
                }
                fullScreenToggle.isOn = isOn;
                break;
            case "DayToggle":
                GameMgr.Instance().dayOrNight = E_GameDayAndNight.Day;
                break;
            case "DayAndNightToggle":
                GameMgr.Instance().dayOrNight = E_GameDayAndNight.DayAndNightCycle;
                break;
            case "NightToggle":
                GameMgr.Instance().dayOrNight = E_GameDayAndNight.Night;
                break;
        }
    }

    public override void OnValueChanged(string objName, float value)
    {
        switch(objName)
        {
            //音乐滑动条
            case "MusicSlider":
                MusicMgr.Instance().SetMusicVolume(value);
                break;
            //音效滑动条
            case "SoundSlider":
                MusicMgr.Instance().SetSoundVolume(value);
                break;
        }
    }
    public override void Hide()
    {
        GamePanel gp = UIMgr.Instance().GetPanel<GamePanel>("GamePanel");
        if (gp != null)
            gp.ChangeGameSpeed(1);
    }

    private void OnDestroy()
    {
        EventEnterMgr.Instance().RemoveListener<E_InputName>("键盘某键按下", InputDown);
    }
}
