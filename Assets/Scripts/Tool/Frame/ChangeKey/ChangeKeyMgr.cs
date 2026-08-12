using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class ChangeKeyMgr : Single<ChangeKeyMgr>
{
    bool isActiveCheckCustom = false;//是否激活检测改键

    RectTransform canvas;

    private E_InputName nowInputName;//现在的名字
    public E_InputName lastInputName;//上一次点击的名字

    public Dictionary<E_InputName, KeyCode> keyDic = new Dictionary<E_InputName, KeyCode>();//对应按键字典

    public ChangeKeyMgr()
    {
        MonoMgr.Instance().AddListener(Update);

        canvas = UIMgr.Instance().canvas;
    }


    /// <summary>
    /// 设置当前激活的按钮
    /// </summary>
    /// <param name="button"></param>
    public void SetNowActiveButton(Button button, E_InputName inputName)
    {

        lastInputName = inputName;

        SetNowActiveButtonInteractable(false,button);
    }


    /// <summary>
    /// 设置激活自定义按键检测
    /// </summary>
    public void SetActiveCheckCustom(bool isOn,E_InputName inputName)
    {

        isActiveCheckCustom = isOn;
        nowInputName = inputName;
    }

    /// <summary>
    /// 设置当前激活的按钮的 是否响应属性
    /// </summary>
    /// <param name="isOn"></param>
    public void SetNowActiveButtonInteractable(bool isOn,Button button)
    {
        if(button != null)
        {
            button.interactable = isOn;
        } 
    }


    /// <summary>
    /// 检测上一个改键是否还在激活中
    /// </summary>
    /// <param name="inputName">名字</param>
    public void CheckLastIsActive()
    {
        //如果在激活中
        if (isActiveCheckCustom)
        {
            //先把上一个改建重新设置为之前按键
            CustomInputNone(lastInputName, keyDic[lastInputName]);
            SetActiveCheckCustom(false,lastInputName);
        }
    }

    void Update()
    {
        //激活正在检测才进入
        if (isActiveCheckCustom)
        {
            CheckIsDown();
        }
    }

    /// <summary>
    /// 根据InputName得到KeyCode
    /// </summary>
    /// <param name="inputName">InputName</param>
    /// <returns></returns>
    public KeyCode GetKeyCodeByInputName(E_InputName inputName)
    {
        //如果按键库里有这个名字
        if (keyDic.ContainsKey(inputName))
        {
            //就返回这个按键
            return keyDic[inputName];
        }
        //否则返回按键空
        return KeyCode.None;
    }

    private void CheckIsDown()
    {
        //判断是否有按下按键
        if (!Input.anyKeyDown)
            return;

        //如果有按键
        //遍历按键
        foreach (KeyCode keyCode in Enum.GetValues(typeof(KeyCode)))
        {
            //如果是按下的这个按键
            if (Input.GetKeyDown(keyCode))
            {
                

                //判断按下的按键是哪个
                switch (keyCode)
                {
                    //如果是鼠标左键，鼠标位置 必须是在 正在修改的ui控件下 或者 在空处
                    //case KeyCode.Mouse0:

                    //    if ((GetMouseNowTopUi().name == Consts.P_CustomKeyPanel || GetMouseNowIndexUi(GetMouseNowAllUiCount() - 2).name == nowActiveUiName))
                    //        EventEnterMgr.Instance().EventTrigger("修改某键按下", new ChangeKeyArg(nowInputName, keyCode));
                    //    break;

                    //其他的按键，就正常改变按键值
                    default:
                        SetActiveCheckCustom(false, nowInputName);
                        CustomInputNone(nowInputName, keyCode);
                        break;
                }
                return;
            }

        }
    }



    #region 设置自定义按键
    /// <summary>
    /// 修改自定义按键值，直接把重复按键修改为空
    /// </summary>
    /// <param name="inputName">哪个名字</param>
    /// <param name="keyCode">哪个按键</param>
    public void CustomInputNone(E_InputName inputName, KeyCode keyCode)
    {
        //用来判断其他的按键是否有重复的
        KeyCode otherKeyCode = KeyCode.None;

        //遍历键盘字典中的值
        foreach (KeyCode code in keyDic.Values)
        {
            //如果传入的自定义按键已经存在在别的名字
            if (keyCode == code)
            {
                //临时记录重复的按键值
                otherKeyCode = code;

            }
        }

        //如果用来记录是否有重复的值不是空，就需要把之前记录的名字的对应按键设置为空
        if (otherKeyCode != KeyCode.None)
        {
            //找到其他值相同的名字
            E_InputName otherInputName = keyDic.GetKeyByValue(otherKeyCode);
            //如果名字跟传入要修改的名字不同，才进入
            if(otherInputName != inputName)
            {
                EventEnterMgr.Instance().EventTrigger<ChangeKeyArg>("修改某键文本", new ChangeKeyArg(otherInputName, KeyCode.None));
                keyDic[otherInputName] = KeyCode.None;
            }
            
        }


        //将要改名字设置成对应按键
        InitCustomInput(inputName, keyCode);
        keyDic[inputName] = keyCode;

    }

    /// <summary>
    /// 初始化按键文本
    /// </summary>
    /// <param name="inputName">自定义的名字</param>
    /// <param name="keyCode">按键</param>
    public void InitCustomInput(E_InputName inputName, KeyCode keyCode)
    {
        //用于初始化的 添加和更改显示文本
        EventEnterMgr.Instance().EventTrigger<ChangeKeyArg>("修改某键文本", new ChangeKeyArg(inputName, keyCode));
        return;
    }

    /// <summary>
    /// 初始化自定义按键
    /// </summary>
    public void InitCustomInput()
    {
        //用于初始化的
        CustomInputNone(E_InputName.Esc, KeyCode.Escape);
        CustomInputNone(E_InputName.MouseLeft, KeyCode.Mouse0);
        CustomInputNone(E_InputName.MouseMiddle, KeyCode.Mouse2);
        CustomInputNone(E_InputName.MouseRight,KeyCode.Mouse1);
        CustomInputNone(E_InputName.W, KeyCode.W);
        CustomInputNone(E_InputName.A, KeyCode.A);
        CustomInputNone(E_InputName.S, KeyCode.S);
        CustomInputNone(E_InputName.D, KeyCode.D);
        CustomInputNone(E_InputName.E, KeyCode.E);
        CustomInputNone(E_InputName.Num1, KeyCode.Alpha1);
        CustomInputNone(E_InputName.Num2, KeyCode.Alpha2);
        CustomInputNone(E_InputName.Num3, KeyCode.Alpha3);
        CustomInputNone(E_InputName.Num4, KeyCode.Alpha4);
        CustomInputNone(E_InputName.Num5, KeyCode.Alpha5);
        CustomInputNone(E_InputName.Num6, KeyCode.Alpha6);
        CustomInputNone(E_InputName.Num7, KeyCode.Alpha7);
        CustomInputNone(E_InputName.Num8, KeyCode.Alpha8);
        CustomInputNone(E_InputName.Num9, KeyCode.Alpha9);
        return;
    }
    /// <summary>
    /// 重置为默认按键
    /// </summary>
    public void ResetDefault()
    {
        InitCustomInput();
    }

    #endregion


    #region 得到鼠标当前位置的UI

    /// <summary>
    /// 得到当前鼠标位置所有的UI
    /// </summary>
    /// <returns></returns>
    public List<GameObject> GetMouseNowAllUi()
    {
        List<RaycastResult> results = GetMouseUi();

        if (results.Count > 0)
        {
            List<GameObject> uiList = new List<GameObject>();
            for (int i = 0; i < results.Count; i++)
            {
                uiList.Add(results[i].gameObject);
            }
            return uiList;
        }
        return null;
    }
    /// <summary>
    /// 得到当前鼠标UI的个数
    /// </summary>
    /// <returns></returns>
    public int GetMouseNowAllUiCount()
    {
        return GetMouseNowAllUi().Count;
    }
    /// <summary>
    /// 得到当前鼠标UI中的第几个UI
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public GameObject GetMouseNowIndexUi(int index)
    {
        List<GameObject> objs = GetMouseNowAllUi();
        if (index >= objs.Count)
            return null;

        return objs[index];
    }
    /// <summary>
    /// 得到当前鼠标最顶上层的UI
    /// </summary>
    /// <param name="canvas"></param>
    /// <returns></returns>
    public GameObject GetMouseNowTopUi()
    {
        return GetMouseNowIndexUi(0);
    }

    private List<RaycastResult> GetMouseUi()
    {
        PointerEventData pointerEvent = new PointerEventData(EventSystem.current);
        pointerEvent.position = Input.mousePosition;

        GraphicRaycaster gr = canvas.GetComponent<GraphicRaycaster>();

        List<RaycastResult> results = new List<RaycastResult>();

        gr.Raycast(pointerEvent, results);
        return results;
    }
    #endregion
}
