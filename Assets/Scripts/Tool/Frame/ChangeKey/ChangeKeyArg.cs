using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeKeyArg
{
    public E_InputName inputName;
    public KeyCode keyCode;

    public Sprite sprite;

    public ChangeKeyArg(E_InputName inputName,KeyCode keyCode)
    {
        this.inputName = inputName;
        this.keyCode = keyCode;
        this.sprite = SpriteAtlasUIMgr.Instance().GetSpriteAtlas("KeyInput" , keyCode.ToString());
    }
}
