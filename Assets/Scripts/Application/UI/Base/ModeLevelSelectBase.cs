using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ModeLevelSelectBase : UIBasePanel
{
    protected Vector2 leftPos;//左X位置
    protected Vector2 centerPos;//中心X位置
    protected Vector2 rightPos;//右X位置
    protected Vector2 hidePos;//隐藏位置

    protected RectTransform contentTran;//Content

    protected List<RectTransform> itemTranList = new List<RectTransform>();
    protected int currentIndex;
    protected RectTransform currentIndexTran;

    protected float moveSpeed = 5;//移动速度

    protected float centerScale = 1.2f;
    protected float sideScale = 1f;
    protected float mouseEnterScaleUp = 0.2f;//鼠标进入UI缩放提升

    protected RectTransform enterTran;

    protected string moveRectTranTag;//移动的Tran标签



    public override void Show()
    {
        base.Show();

        leftPos = this.transform.FindSon("LeftPos").position;
        centerPos = this.transform.FindSon("CenterPos").position;
        rightPos = this.transform.FindSon("RightPos").position;
        hidePos = this.transform.FindSon("HidePos").position;

        if(contentTran == null)
        {
            Debug.LogError("没有给ContentTran复制");
            return;
        }

        itemTranList.Clear();
        Image[] iamges = contentTran.GetComponentsInChildren<Image>();
        
        for (int i = 0; i < iamges.Length; i++)
        {
            itemTranList.Add(iamges[i].GetComponent<RectTransform>());
            UIMgr.Instance().AddCustomEvent(itemTranList[i], EventTriggerType.PointerClick, OnClickItem);
            UIMgr.Instance().AddCustomEvent(itemTranList[i], EventTriggerType.PointerEnter, OnEnterItem);
            UIMgr.Instance().AddCustomEvent(itemTranList[i], EventTriggerType.PointerExit, OnExitItem);
        }

        UpdateUIPos();
    }


    void UpdateUIPos()
    {
        for (int i = 0; i < itemTranList.Count; i++)
        {
            if (i == currentIndex)
            {
                MoveUI(itemTranList[i], centerPos, centerScale, true); // 中间 UI
            }
            else if (i == currentIndex + 1)
            {
                MoveUI(itemTranList[i], rightPos, sideScale, true); // 右侧 UI
            }
            else if (i == currentIndex - 1)
            {
                MoveUI(itemTranList[i], leftPos, sideScale, true); // 左侧 UI
            }
            else
            {
                MoveUI(itemTranList[i], hidePos, sideScale, false);//隐藏 UI
            }
        }
    }


    void MoveUI(RectTransform tran, Vector2 pos, float scale, bool isShowOrHide)
    {
        RectTransform rectTran = null;
        switch (moveRectTranTag)
        {
            case "this":
                rectTran = tran;
                break;
            case "parent":
                rectTran = tran.parent.GetComponent<RectTransform>();
                break;
        }
        StartCoroutine(SmoothMove(rectTran, pos, scale, isShowOrHide));
    }


    IEnumerator SmoothMove(RectTransform tran, Vector2 pos, float scale, bool isShowOrHide)
    {
        float timer = 0;
        Vector2 startPos = tran.position;
        Vector3 startScale = tran.localScale;

        if (!isShowOrHide)
            tran.gameObject.SetActive(false);

        while (timer < 1)
        {
            timer += Time.deltaTime * moveSpeed;
            tran.position = Vector3.Lerp(startPos, pos, timer);
            tran.localScale = Vector3.Lerp(startScale, Vector3.one * scale, timer);
            yield return null;
        }
        if (isShowOrHide)
            tran.gameObject.SetActive(true);

        tran.position = pos;
        tran.localScale = Vector3.one * scale;
    }

    public override void OnClickItem(BaseEventData eventData)
    {
        base.OnClickItem(eventData);
        currentIndexTran = GetPointerObj(eventData);

        RectTransform currentTran = null;

        switch (moveRectTranTag)
        {
            case "this":
                currentTran = itemTranList[currentIndex];
                break;
            case "parent":
                currentTran = itemTranList[currentIndex].parent.GetComponent<RectTransform>();
                break;
        }
        if (currentIndexTran == currentTran)
        {
            ItemClickEvent();
            return;
        }

        RectTransform beforeTran = null;
        RectTransform nextTran = null;

        int nextIndex = currentIndex + 1;
        if (nextIndex >= itemTranList.Count)
        {
            nextIndex = 0;  // 超过最大值归 0
            if (itemTranList.Count < 3)
                nextIndex = itemTranList.Count - 1;
        }


        int beforeIndex = currentIndex - 1;
        if (beforeIndex < 0)
        {
            beforeIndex = itemTranList.Count - 1;  // 低于 0 时回到最大值
            if (itemTranList.Count < 3)
                beforeIndex = 0;
        }


        switch (moveRectTranTag)
        {
            case "this":
                nextTran = itemTranList[nextIndex];
                beforeTran = itemTranList[beforeIndex];
                break;
            case "parent":
                nextTran = itemTranList[nextIndex].parent.GetComponent<RectTransform>();
                beforeTran = itemTranList[beforeIndex].parent.GetComponent<RectTransform>();
                break;
        }

        if (currentIndexTran == nextTran)
        {
            currentIndex++;
            UpdateUIPos();
        }
        if (currentIndexTran == beforeTran)
        {
            currentIndex--;
            UpdateUIPos();
        }
    }

    public override void OnEnterItem(BaseEventData eventData)
    {
        base.OnEnterItem(eventData);
        enterTran = GetPointerObj(eventData);

        if (enterTran == null)
            return;
        enterTran.localScale += Vector3.one * mouseEnterScaleUp;
    }

    public void OnExitItem(BaseEventData eventData)
    {
        enterTran.localScale -= Vector3.one * mouseEnterScaleUp;
    }



    protected RectTransform GetPointerObj(BaseEventData eventData)
    {

        if (!(eventData is PointerEventData pointerData))
            return null;

        GameObject obj = pointerData.pointerCurrentRaycast.gameObject;


        while (obj != null)
        {
            RectTransform rt = obj.GetComponent<RectTransform>();
            if (rt != null && itemTranList.Contains(rt))
            {
                if (moveRectTranTag == "this")
                    return rt;
                else if (moveRectTranTag == "parent")
                    return rt.parent as RectTransform;
            }
            obj = obj.transform.parent?.gameObject; // 继续向上遍历
        }
        return null;
    }


    protected virtual void ItemClickEvent()
    {

    }

}
