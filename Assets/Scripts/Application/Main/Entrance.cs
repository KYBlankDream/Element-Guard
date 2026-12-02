using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entrance : MonoBehaviour
{
    private void Start()
    {
        //输入系统开启
        InputMgr.Instance().SetCheckInput(true);
        //初始化按键
        ChangeKeyMgr.Instance().InitCustomInput();
        //UI系统的创建开启，把EventSystem创建，界面的按钮才可使用
        UIMgr.Instance();
        //放主界面的音乐
        MusicMgr.Instance().PlayMusic("主界面");

        //LevelMgr.Instance().StartLevel(1);
        //GameMgr.Instance().InitInfo();
    }
}
