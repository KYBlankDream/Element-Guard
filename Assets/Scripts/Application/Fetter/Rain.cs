using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rain : SingleMono<Rain>
{
    private void Start()
    {
        EventEnterMgr.Instance().AddListener("Ë®î¿°í", Fun);
    }

    public void Fun()
    {
        ResMgr.Instance().LoadResAsync<GameObject>(Consts.Res_Environment + "Óê", (o) =>
        {
            LevelInfo lI = LevelMgr.Instance().levelInfo;
            o.transform.position = new Vector3(lI.gridX / 2, 20, lI.gridZ / 2);
        });
    }
}
