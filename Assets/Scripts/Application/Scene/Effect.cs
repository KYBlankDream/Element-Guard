using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Effect : MonoBehaviour
{
    ParticleSystem ps;

    private void Start()
    {
        ps = GetComponent<ParticleSystem>();
    }

    public void SetSpawnPos(Vector3 pos)
    {
        this.transform.position = pos;
    }

    private void FixedUpdate()
    {
        if (!ps.isPlaying)
        {
            PoolMgr.Instance().OnDisable(this.gameObject);
        }
    }
}
