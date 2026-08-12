using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectTrigger : MonoBehaviour
{
    public ParticleSystem targetParticleSystem; // 粒子系统

    private List<Collider> triggers = new List<Collider>();

    void Start()
    {
        // 获取所有子物体的触发器（Collider 且 isTrigger=true）
        Collider[] colliders = GetComponentsInChildren<Collider>(includeInactive: true);
        foreach (Collider col in colliders)
        {
            if (col.isTrigger)
            {
                triggers.Add(col);
            }
        }

        EventEnterMgr.Instance().AddListener<ParticleSystem>("粒子效果生成", EffectSpawn);
    }

    void EffectSpawn(ParticleSystem ps)
    {
        targetParticleSystem = ps;
        // 动态添加到粒子系统的 Triggers 列表
        if (targetParticleSystem != null)
        {
            var triggerModule = targetParticleSystem.trigger;

            for (int i = 0; i < triggers.Count; i++)
            {
                triggerModule.AddCollider(triggers[i]);
            }

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDisable()
    {
        EventEnterMgr.Instance().RemoveListener<ParticleSystem>("粒子效果生成", EffectSpawn);
    }
}
