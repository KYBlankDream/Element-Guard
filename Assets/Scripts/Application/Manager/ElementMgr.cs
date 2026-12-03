using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.U2D;

public class ElementMgr : Single<ElementMgr>
{

    public Dictionary<E_ElementStats, int> elementTagDic = new Dictionary<E_ElementStats, int>();
    SpriteAtlas atlas;

    public ElementMgr()
    {
        atlas = ResMgr.Instance().LoadRes<SpriteAtlas>(Consts.Res_UI_Items + "Element");
    }

    /// <summary>
    /// 增加元素
    /// </summary>
    /// <param name="elementTag"></param>
    public void AddElement(E_ElementStats elementTag)
    {
        if (elementTagDic.ContainsKey(elementTag))
        {
            elementTagDic[elementTag] += 1;
            UIMgr.Instance().GetPanel<GamePanel>("GamePanel").SetElementNum(elementTag, elementTagDic[elementTag]);
        }
        else
        {
            elementTagDic.Add(elementTag, 1);

            Sprite elementSprite = atlas.GetSprite(elementTag.ToString());
            UIMgr.Instance().GetPanel<GamePanel>("GamePanel").AddElementFetter(elementTag, elementSprite);
        }

        FetterMgr.Instance().IsFetterNumSatisfy(elementTag);
    }
    /// <summary>
    /// 减少元素
    /// </summary>
    /// <param name="elementTag"></param>
    public void RemoveElement(E_ElementStats elementTag)
    {
        if (!elementTagDic.ContainsKey(elementTag))
            return;

        elementTagDic[elementTag] = Mathf.Max(0, elementTagDic[elementTag] - 1);

        GamePanel panel = UIMgr.Instance().GetPanel<GamePanel>("GamePanel");
        panel?.SetElementNum(elementTag, elementTagDic[elementTag]);
    }

    public void Clear()
    {
        elementTagDic.Clear();
    }


    public int GetElementNum(E_ElementStats element)
    {
        if (elementTagDic.ContainsKey(element))
        {
            return elementTagDic[element];
        }
        return 0;
    }


    public Sprite GetElementSprite(E_ElementStats elementTag)
    {
        return atlas.GetSprite(elementTag.ToString());
    }



}
