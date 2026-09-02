using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntangleBuff : Buff
{
    GameObject o;
    public EntangleBuff(float id) : base(id)
    {
    }

    public override void OnAdd()
    {
        base.OnAdd();
        
        if (o != null)
            return;

        PoolMgr.Instance().OnEnter(Consts.Res_Effect_SkillEffect + "²øÔ¹ÌÙ", (o) =>
        {
            //if (currentTime < buffInfo.duration && this.o != null)
            //{
            //    Debug.Log("2");
            //    PoolMgr.Instance().OnDisable(o);
            //    o = null;
            //    return;
            //}
            
            o.transform.position = target.transform.position;
            this.o = o;
            (target as Monster).isEntangle = true;
        });
    }

    public override void OnRemove()
    {
        base.OnRemove();
        if(this.o != null)
            PoolMgr.Instance().OnDisable(o);
        o = null;

        (target as Monster).isEntangle = false;
        
    }
}
