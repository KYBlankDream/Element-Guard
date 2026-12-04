using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MonsterGeneratorTip : MonoBehaviour,IPointerClickHandler
{
    public int entrance;
    int entranceCount;
    RectTransform rectTrans;

    float coolDown;//倒计时
    float second;//当前秒数

    public bool isActive = true; // UI 是否可见（仅当一波怪物结束后可见）

    Image countDownImage;//倒计时图片

    public void InitInfo(int entrance,int entranceCount)
    {
        this.entrance = entrance;
        this.entranceCount = entranceCount;

        rectTrans = GetComponent<RectTransform>();

        countDownImage = this.transform.FindSon("CountDownImage").GetComponent<Image>();

        StartGeneratorTipPos();

        MonsterGenerator.Instance().AddAllTips(this);
    }

    #region 怪物生成提示
    void StartGeneratorTipPos()
    {
        RectTransform canvasTran = UIMgr.Instance().canvas.GetComponent<RectTransform>();

        Vector3 pos = Camera.main.WorldToScreenPoint(MonsterGenerator.Instance().spawnPosList[entrance-1].GetVector3());
        Vector2 p;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasTran, pos, null, out p))
            rectTrans.anchoredPosition = p;

        Debug.Log(pos.x + "," + pos.y + "," + pos.z);
        Debug.Log(p.x + "," + p.y);
    }

    #endregion

    private void Update()
    {
        if (!isActive || coolDown == 0) return;

        second -= Time.deltaTime;
        countDownImage.fillAmount = Mathf.Clamp01(second / coolDown);

        if (second <= 0)
        {
            isActive = false;
            ShowHide(false);
            MonsterGenerator.Instance().StartGenerator(entrance, this, false);// **倒计时结束后自动生成怪物**
        }
    }

    public void SetSecond(float second)
    {
        coolDown = second;
        this.second = second;
        isActive = true;
        ShowHide(true);
    }
    public void ShowHide(bool isOn)
    {
        this.gameObject.SetActive(isOn);
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!isActive) return; // 只有当前 UI 可见时才能触发

        isActive = false;
        ShowHide(false);

        // 各入口独立控制：点击哪个入口的提示图标，只提前触发该入口的当前波次
        MonsterGenerator.Instance().StartGenerator(entrance, this, true);
    }


}
