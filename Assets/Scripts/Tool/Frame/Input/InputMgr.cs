using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;


public class InputMgr : Single<InputMgr>
{
    bool isCheckInput = true;//是否可以检测输入

    KeyCode keyCode;

    public InputMgr()
    {
        MonoMgr.Instance().AddListener(Update);
    }

    
    /// <summary>
    /// 设置是否可以检测输入
    /// </summary>
    /// <param name="isCheckKey"></param>
    public void SetCheckInput(bool isCheckKey)
    {
        this.isCheckInput = isCheckKey;
    }


    public void Update()
    {
        if (!isCheckInput)
            return;

        Key(E_InputName.Esc);
        Key(E_InputName.MouseLeft);
        Key(E_InputName.MouseMiddle);
        Key(E_InputName.MouseRight);
        Key(E_InputName.W);
        Key(E_InputName.A);
        Key(E_InputName.S);
        Key(E_InputName.D);
        Key(E_InputName.E);
        Key(E_InputName.Num1);
        Key(E_InputName.Num2);
        Key(E_InputName.Num3);
        Key(E_InputName.Num4);
        Key(E_InputName.Num5);
        Key(E_InputName.Num6);
        Key(E_InputName.Num7);
        Key(E_InputName.Num8);
        Key(E_InputName.Num9);

    }

    

    private void Key(E_InputName inputName)
    {
        keyCode = ChangeKeyMgr.Instance().GetKeyCodeByInputName(inputName);
        if (keyCode == KeyCode.None)
            return;
        

        if (Input.GetKeyDown(keyCode))
        {
            EventEnterMgr.Instance().EventTrigger("键盘某键按下", inputName);
        }

        if (Input.GetKey(keyCode))
        {
            EventEnterMgr.Instance().EventTrigger("键盘某键长按", inputName);
        }

        if (Input.GetKeyUp(keyCode))
        {
            EventEnterMgr.Instance().EventTrigger("键盘某键松开", inputName);
        }
        
    }
}
