using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;
using UnityEngine;
using UnityEngine.Events;

public class MouseRotateDirection : MonoBehaviour
{
    //鼠标在世界位置
    Vector3 mousePos;
    Ray ray;
    RaycastHit posHit;

    //要执行的技能内容
    UnityAction<bool,Quaternion> action;

    public bool isRemoveThis = true;

    public void InitInfo(Vector3 spawnPos)
    {
        this.transform.position = new Vector3(spawnPos.x,1.1f,spawnPos.z);
    }

    private void OnEnable()
    {
        EventEnterMgr.Instance().AddListener<E_InputName>("键盘某键按下", InputDown);
    }

    protected void Update()
    {
        ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out posHit, 100, 1 << LayerMask.NameToLayer("Cell")))
            mousePos = posHit.point;
        mousePos.y = 1.1f;

        this.transform.rotation = Quaternion.LookRotation((mousePos - this.transform.position).normalized);
    }

    public void SetSkill(UnityAction<bool,Quaternion> action)
    {
        this.action = action;
    }

    private void InputDown(E_InputName arg0)
    {
        switch (arg0)
        {
            case E_InputName.MouseLeft:

                if (action != null)
                    action.Invoke(true,this.transform.rotation);
                if (isRemoveThis)
                    PoolMgr.Instance().OnDisable(this.gameObject);

                break;
            case E_InputName.MouseMiddle:

                action.Invoke(false, this.transform.rotation);
                PoolMgr.Instance().OnDisable(this.gameObject);

                break;
        }
    }

    private void OnDisable()
    {
        EventEnterMgr.Instance().RemoveListener<E_InputName>("键盘某键按下", InputDown);
    }
}
