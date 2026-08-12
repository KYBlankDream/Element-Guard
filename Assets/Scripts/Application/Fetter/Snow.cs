using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Snow : SingleMono<Snow>
{
    // Start is called before the first frame update
    void Start()
    {
        EventEnterMgr.Instance().AddListener("ˮ�", Fun);
    }

    public void Fun()
    {

    }
}
