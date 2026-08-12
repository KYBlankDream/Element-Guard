using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CollimationUIController : MonoBehaviour
{
    RectTransform rect;
    Vector2 newPos;

    Ray ray;
    RaycastHit hit;

    Monster monsterComp;
    Character wallComp;

    UnityAction<Monster> monsterAction;
    UnityAction<Character> wallAction;

    void Start()
    {
        EventEnterMgr.Instance().AddListener<E_InputName>("¼üÅÌÄ³¼ü°´ÏÂ", InputDown);

        rect = GetComponent<RectTransform>();
        this.transform.SetParent(UIMgr.Instance().canvas.FindSon("Other"), false);
    }
    void Update()
    {
        ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(UIMgr.Instance().canvas, Input.mousePosition, null, out newPos);

        rect.anchoredPosition = newPos;

        if(Physics.Raycast(ray,out hit,1000,1<< LayerMask.NameToLayer("Monster") | 1<< LayerMask.NameToLayer("Wall")))
        {
            if(monsterComp != null && monsterComp != hit.transform.GetComponentInParent<Monster>())
            {
                monsterComp.SetOutline(false, false);
            }

            monsterComp = hit.transform.GetComponentInParent<Monster>();

            if(monsterComp != null)
            {
                monsterComp.SetOutline(true,false);
            }
            else
            {
                wallComp = hit.transform.GetComponentInParent<Character>();
                if(wallComp != null)
                {
                    wallComp.SetOutline(true);
                }
            }
        }
        else if(monsterComp != null)
        {
            monsterComp.SetOutline(false, false);
        }
        else if(wallComp != null)
        {
            wallComp.SetOutline(false);
        }
    }


    public void SetAction(UnityAction<Monster> monsterAction = null,UnityAction<Character> wallAction = null)
    {
        if(monsterAction != null)
            this.monsterAction = monsterAction;
        if (wallAction != null)
            this.wallAction = wallAction;
    }

    void InputDown(E_InputName inputName)
    {
        switch (inputName)
        {
            case E_InputName.MouseLeft:
                if(monsterComp != null || wallComp != null)
                {
                    RemoveThis();

                    monsterAction?.Invoke(monsterComp);
                    wallAction?.Invoke(wallComp);
                }
                break;
            case E_InputName.MouseMiddle:
                RemoveThis();
                break;
        }
    }

    void RemoveThis()
    {
        if (monsterComp != null)
        {
            monsterComp.SetOutline(false, false);
        }
        Destroy(this.gameObject);
    }

    private void OnDisable()
    {
        EventEnterMgr.Instance().RemoveListener<E_InputName>("¼üÅÌÄ³¼ü°´ÏÂ", InputDown);
    }
}
