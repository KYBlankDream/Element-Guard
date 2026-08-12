using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyDownPanel : UIBasePanel
{


    public override void OnClick(string objName)
    {
        switch (objName)
        {
            case "BackButton":
                UIMgr.Instance().HidePanel("KeyDownPanel");
                break;
        }
    }


}
