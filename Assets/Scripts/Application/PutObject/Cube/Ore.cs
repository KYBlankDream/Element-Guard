using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ore : Character
{
    Canvas canvas;

    GameObject addMoneyTipObj;

    public override void Start()
    {
        base.Start();
        StartCoroutine(YieldAddMoney());

        GameObject obj = GameObject.Find("WorldCanvas");
        if(obj == null)
        {
            obj = new GameObject("WorldCanvas");
            canvas = obj.AddComponent<Canvas>();
        }
        else
            canvas = obj.GetComponent<Canvas>();

        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;
        canvas.GetComponent<RectTransform>().anchoredPosition = this.transform.position;
    }



    IEnumerator YieldAddMoney()
    {
        while (true)
        {
            yield return new WaitForSeconds(CurrentAtkSpeed);

            LevelMgr.Instance().ChangeMoney(CurrentAtk);

            addMoneyTipObj = ResMgr.Instance().LoadRes<GameObject>(Consts.Res_UI_Other + "OreAddMoneyTip");
            addMoneyTipObj.transform.SetParent(canvas.transform, false);

            addMoneyTipObj.AddComponent<OreAddMoneyTip>();
            RectTransform rectTransform = addMoneyTipObj.transform as RectTransform;
            rectTransform.anchoredPosition3D = this.transform.position + Vector3.up;
        }
    }

}
