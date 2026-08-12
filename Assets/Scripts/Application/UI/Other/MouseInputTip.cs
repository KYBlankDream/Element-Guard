using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseInputTip : MonoBehaviour
{
    RectTransform thisRect;

    RectTransform canvasRect;

    Vector2 pos;
    void Start()
    {
        thisRect = GetComponent<RectTransform>();

        canvasRect = UIMgr.Instance().canvas;
    }

    public void Init(bool isHasRightMouse)
    {
        if (!isHasRightMouse)
        {
            Transform rightMouse = this.transform.FindSon("RightMouse");
            rightMouse.gameObject.SetActive(false);
        }
    }
    // Update is called once per frame
    void Update()
    {
        if( RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, Input.mousePosition, null, out pos))
        {
            thisRect.anchoredPosition = pos;
        }
    }
}
