using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIBasePanel : MonoBehaviour
{
    public Dictionary<string ,List<UIBehaviour>> dicControl = new Dictionary<string ,List<UIBehaviour>>();

    public Transform blackBack;//黑色背景
    public TextMeshProUGUI itemName;//道具名字
    public TextMeshProUGUI itemDescription;//道具描述
    public TextMeshProUGUI itemMoney;//道具所需金钱

    public virtual void Awake()
    {
        FindControlComp<Button>();
        FindControlComp<Image>();
        FindControlComp<Text>();
        FindControlComp<TextMeshProUGUI>();
        FindControlComp<InputField>();
        FindControlComp<Slider>();
        FindControlComp<Toggle>();
        FindControlComp<Scrollbar>();
        FindControlComp<ScrollRect>();
        FindControlComp<HorizontalLayoutGroup>();
        FindControlComp<ToggleGroup>();
        FindControlComp<GridLayoutGroup>();
    }

    public virtual void Show()
    {
        blackBack = this.transform.FindSon("ItemBack");
        if(blackBack != null)
        {
            itemName = blackBack.FindSon("Name").GetComponent<TextMeshProUGUI>();
            itemDescription = blackBack.FindSon("Description").GetComponent<TextMeshProUGUI>();
            itemMoney = blackBack.FindSon("Money").GetComponent<TextMeshProUGUI>();
            blackBack.gameObject.SetActive(false);
        }

        // 添加音效（优化版）
        AddUIAudioEvents(GetAllControl<Button>());
    }

    public virtual void Hide()
    {

    }

    public virtual void OnClick(string objName)
    {

    }
    public virtual void OnValueChanged(string objName, bool isOn)
    {

    }
    public virtual void OnValueChanged(string objName, float value)
    {

    }

    /// <summary>
    /// 得到组件
    /// </summary>
    /// <typeparam name="T">类型</typeparam>
    /// <param name="objName">组件物体名字</param>
    /// <returns></returns>
    public T GetControl<T>(string objName) where T : UIBehaviour
    {
        if (dicControl.ContainsKey(objName))
        {
            for (int i = 0; i < dicControl[objName].Count; i++)
            {
                if (dicControl[objName][i] is T)
                    return dicControl[objName][i] as T;
            }
        }
        return null;
    }

    public List<UIBehaviour> GetAllControl<T>() where T : UIBehaviour
    {
        List<UIBehaviour> result = new List<UIBehaviour>();

        foreach (var controls in dicControl.Values)
        {
            foreach (var control in controls)
            {
                if (control is T tControl)
                {
                    result.Add(tControl);
                }
            }
        }

        return result;
    }

    public void FindControlComp<T>() where T : UIBehaviour
    {
        T[] comps = GetComponentsInChildren<T>();

        for (int i = 0; i < comps.Length; i++)
        {
            string objName = comps[i].gameObject.name;

            if (dicControl.ContainsKey(objName))
            {
                dicControl[objName].Add(comps[i]);
            }
            else
            {
                //在字典中添加组件
                dicControl.Add(objName, new List<UIBehaviour>() { comps[i] });
                //并且监听对应事件
                if (comps[i] is Button)
                {
                    (comps[i] as Button).onClick.AddListener(() =>
                    {
                        OnClick(objName);
                    });
                }
                else if (comps[i] is Toggle)
                {
                    (comps[i] as Toggle).onValueChanged.AddListener((isOn) =>
                    {
                        OnValueChanged(objName,isOn);
                    });
                }
                else if (comps[i] is Slider)
                {
                    (comps[i] as Slider).onValueChanged.AddListener((value) =>
                    {
                        OnValueChanged(objName,value);
                    });
                }
                else if (comps[i] is Scrollbar)
                {
                    (comps[i] as Scrollbar).onValueChanged.AddListener((value) =>
                    {
                        OnValueChanged(objName, value);
                    });
                }
            }
        }
        
    }


    public virtual void Update()
    {
        if (blackBack != null && blackBack.gameObject.activeSelf)
            blackBack.position = Input.mousePosition + Vector3.right * 5;
    }

    /// <summary>
    /// 改变道具名字和描述
    /// </summary>
    /// <param name="name"></param>
    /// <param name="description"></param>
    public void ChangeItemNameAndDescription(string name, string description)
    {
        itemName.text = name;
        itemDescription.text = description;
    }
    public void ChangeItemMoney(float money)
    {
        itemMoney.text = money.ToString();
    }




    public void AddUIAudioEvents(List<UIBehaviour> uiElements)
    {
        foreach (var element in uiElements)
        {
            if (element != null)
            {
                UIMgr.Instance().AddCustomEvent(element.transform as RectTransform, EventTriggerType.PointerEnter, OnEnterItem);
                UIMgr.Instance().AddCustomEvent(element.transform as RectTransform, EventTriggerType.PointerClick, OnClickItem);
            }
        }
    }
    public virtual void OnEnterItem(BaseEventData eventData)
    {
        MusicMgr.Instance().PlaySound(Consts.Res_Sound_UI + "High");
    }
    public virtual void OnClickItem(BaseEventData eventData)
    {
        MusicMgr.Instance().PlaySound(Consts.Res_Sound_UI + "按钮");
    }
}
