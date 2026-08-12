using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MouseFollowSkillRange : SkillRangeAdvancedController
{


    //鼠标在世界位置
    Vector3 mousePos;
    Ray ray;
    RaycastHit posHit;

    //要执行的技能内容
    UnityAction<bool, Vector3> posAction;

    public bool isRemoveThis = true;

    private void OnEnable()
    {
        EventEnterMgr.Instance().AddListener<E_InputName>("键盘某键按下", InputDown);
    }

    protected override void Update()
    {
        base.Update();

        SetPos();
    }


    void SetPos()
    {
        ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out posHit, 100, 1 << LayerMask.NameToLayer("Cell")))
            mousePos = posHit.point;
        mousePos.y = 1.1f;

        this.transform.position = mousePos;
    }
    public void SetSize(float size)
    {
        radius = size;
    }


    public void SetSkill(UnityAction<bool, Vector3> action)
    {
        this.posAction = action;
    }

    private void InputDown(E_InputName arg0)
    {
        switch (arg0)
        {
            case E_InputName.MouseLeft:

                if(posAction != null)
                    posAction.Invoke(true, mousePos);
                if (isRemoveThis)
                    PoolMgr.Instance().OnDisable(this.gameObject);

                break;
            case E_InputName.MouseMiddle:

                posAction.Invoke(false, mousePos);
                PoolMgr.Instance().OnDisable(this.gameObject);

                break;
        }   
    }

    private void OnDisable()
    {
        EventEnterMgr.Instance().RemoveListener<E_InputName>("键盘某键按下", InputDown);
    }




}
