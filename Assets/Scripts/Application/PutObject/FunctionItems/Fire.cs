using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fire : FunctionItems
{
    Buff buff;
    public override void Start()
    {
        base.Start();
        wall.isCanDestroy = true;
        buff = new BurnBuff(1);
    }

    private void OnTriggerEnter(Collider other)
    {
        //判断是怪物还是其他东西赋予火焰
        Monster monster = other.GetComponent<Monster>();
        if (monster != null)
        {
            BuffHandler handler = monster.GetComponent<BuffHandler>();
            handler.AddBuff(buff);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        Monster monster = other.GetComponent<Monster>();

        if (monster != null)
        {
            BuffHandler handler = monster.GetComponent<BuffHandler>();
            handler.ResetCurrentTime(buff);
        }
    }

}
