using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 发射器
/// </summary>
public class Emitter : FunctionItems
{
    Transform spawnPos;

    public override void Start()
    {
        base.Start();
        spawnPos = transform.FindSon("发射口");
        StartCoroutine(YieldShoot());
    }
    IEnumerator YieldShoot()
    {
        while (true)
        {
            yield return new WaitForSeconds( CurrentAtkSpeed );

            //发射一个箭矢
            PoolMgr.Instance().OnEnter(Consts.Res_Item + "箭头", (obj) =>
            {
                Arrow arrowComp = obj.GetComponent<Arrow>();    
                if(arrowComp == null)
                    arrowComp = obj.AddComponent<Arrow>();

                arrowComp.InitInfo(spawnPos.position,this);
            });
        }

    }

    public override void OnDisable()
    {
        StopCoroutine(YieldShoot());
    }


}
