using System.Collections;
using System.Collections.Generic;
using System.Net.Http;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class KeyBinging : MonoBehaviour
{
    Button buttonComp;//自己
    public Image image;//图片边框

    public Text keyText;//用来显示具体按键的文本
    public Image keyImage;//用来显示具体按键的图片

    public E_InputName inputName;//名字
    KeyCode keyCode;//按键

    //未设置显示
    string noSetText = "未设置";//未设置文本

    private void Awake()
    {

        EventEnterMgr.Instance().AddListener<ChangeKeyArg>("修改某键文本", ChangeKeyText);

        ChangeKeyMgr.Instance().InitCustomInput(inputName, ChangeKeyMgr.Instance().keyDic[inputName]);

        buttonComp = this.GetComponent<Button>();
        buttonComp.onClick.AddListener(OnClick);

    }

    public void OnClick()
    {
        //判断上一个是否还在激活中
        ChangeKeyMgr.Instance().CheckLastIsActive();

        //设置当前激活的按钮
        ChangeKeyMgr.Instance().SetNowActiveButton(buttonComp, inputName);


        //把按键图片隐藏了
        SetTextFatherActive(false);
        //把提示文字显示
        SetTipText("正在设置");


        //设置正在检测按键
        ChangeKeyMgr.Instance().SetActiveCheckCustom(true, inputName);
    }
    /// <summary>
    /// 设置边框是否激活
    /// </summary>
    /// <param name="isOn"></param>
    void SetTextFatherActive( bool isOn)
    {
        if (image != null)
        {
            //当前文本父物体(主要是边框图片)(可以不添加)
            image.gameObject.SetActive(isOn);
        }
        else if(keyText != null)
        {
            keyText.gameObject.SetActive(isOn);
        }
    }
    /// <summary>
    /// 设置提示文本
    /// </summary>
    /// <param name="tipContent"></param>
    void SetTipText(string tipContent)
    {
        Transform obj = transform.Find("TipText");
        if (obj == null)
            return;
        Text tipObj = obj.GetComponent<Text>();
        if (tipObj != null)
            tipObj.text = tipContent;
    }


    public void ChangeKeyText(ChangeKeyArg arg)
    {
        //按键修改
        keyCode = arg.keyCode;

        if (inputName == arg.inputName)
        {
            if (arg.sprite == null)
            {
                //修改文本
                SetText();
            }
            else
            {
                SetImage(arg.sprite);
            }
        }
        
    }
    void SetText()
    {
        //恢复按钮点击
        //如果是改为鼠标左键，该按钮恢复可点击 延迟0.2秒
        if (keyCode == KeyCode.Mouse0)
        {
            StartCoroutine(DelayInteractable(0.2f));
        }
        //如果不是改为鼠标左键，就直接恢复按钮可点击
        else
        {
            ChangeKeyMgr.Instance().SetNowActiveButtonInteractable(true,buttonComp);
        }

        //按键是否是空
        if (keyCode == KeyCode.None)
        {
            //把按键图片隐藏了
            SetTextFatherActive(false);
            //提示为未设置
            SetTipText(noSetText);
            
            return;
        }

        
        SetTextFatherActive(true);
        SetTipText("");

        SetTextShow();
    }

    void SetTextShow()
    {
        switch (keyCode)
        {
            
        }
    }



    void SetImage(Sprite sprite)
    {
        //恢复按钮点击
        //如果是改为鼠标左键，该按钮恢复可点击 延迟0.2秒
        if (keyCode == KeyCode.Mouse0)
        {
            StartCoroutine(DelayInteractable(0.2f));
        }
        //如果不是改为鼠标左键，就直接恢复按钮可点击
        else
        {
            ChangeKeyMgr.Instance().SetNowActiveButtonInteractable(true, buttonComp);
        }

        //按键是否是空
        if (keyCode == KeyCode.None)
        {
            //把按键图片隐藏了
            keyImage.gameObject.SetActive(false);

            return;
        }


        keyImage.gameObject.SetActive(true);
        keyImage.sprite = sprite;
    }
    IEnumerator DelayInteractable(float time)
    {
        yield return new WaitForSeconds(time);

        ChangeKeyMgr.Instance().SetNowActiveButtonInteractable(true, buttonComp);
    }

    private void OnDisable()
    {
        EventEnterMgr.Instance().RemoveListener<ChangeKeyArg>("修改某键文本", ChangeKeyText);
    }
}
