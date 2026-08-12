using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slime : Monster
{
    public bool isBigSlime = true;
    public Vector3[] posOffsets = new Vector3[]
    {
    new Vector3(0.3f, 0, 0.3f),
    new Vector3(-0.3f, 0, 0.3f),
    new Vector3(0.3f, 0, -0.3f),
    new Vector3(-0.3f, 0, -0.3f)
    };


    public override void Start()
    {
        base.Start();
        StartCoroutine(YieldMove());
    }

    public void StartMove()
    {
        if (CurrentHp > 0)
            IsCanMove = true;
    }

    public void EndMove()
    {
        IsCanMove = false;
    }



    public override void Death()
    {
        base.Death();

        if (newCellList != null)
            GetPath();
    }
    public void SpawnSmallSlime()
    {
        if (!isBigSlime)
            return;

        string resPath = Consts.Res_Monster + "Ð¡Ê·À³Ä·";

        for (int i = 0; i < 4; i++)
        {
            int index = i;
            SpawnMgr.Instance().SpawnMonster(entrance,this.newCellList, resPath, (obj) =>
            {
                obj.GetComponent<SmallSlime>().InitInfo(posOffsets[index]);
            });
        }
    }

    IEnumerator YieldMove()
    {
        IsCanMove = false;
        yield return new WaitForSeconds(1);

        IsCanMove = true;
    }



    public override void OnDisable()
    {
        base.OnDisable();

        isBigSlime = true;
    }
}
