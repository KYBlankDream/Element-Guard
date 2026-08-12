using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectHandler : MonoBehaviour
{
    new ParticleSystem particleSystem;

    public LayerMask layer;

    protected SkillInfo skillInfo;
    
    protected Monster monster = null;

    public bool isOverlap;


    private void Awake()
    {
        particleSystem = GetComponent<ParticleSystem>();
    }

    public void InitInfo(SkillInfo skillInfo)
    {
        this.skillInfo = skillInfo;
    }

    void OnParticleTrigger()
    {

        // 1. 创建一个列表来存储触发的粒子
        List<ParticleSystem.Particle> enterParticles = new List<ParticleSystem.Particle>();
        ParticleSystem.ColliderData triggeredColliders = new ParticleSystem.ColliderData();
        // 2. 获取在 "Enter" 状态的粒子（即进入 Trigger 区域的粒子）
        int numEnter = particleSystem.GetTriggerParticles(ParticleSystemTriggerEventType.Enter, enterParticles,out triggeredColliders);

        // 3. 遍历所有触发的粒子
        for (int i = 0; i < numEnter; i++)
        {
            List<Monster> monsterList = new List<Monster>();
            for (int j = 0; j < triggeredColliders.GetColliderCount(i); j++)
            {
                ParticleSystem.Particle p = enterParticles[i];
                Collider[] valueTargeat;
                if (!isOverlap)
                {
                    //这里，需要得到范围的，并不是接触到的物体，巨型西瓜注释
                    valueTargeat = new Collider[] { triggeredColliders.GetCollider(i, j).GetComponent<Collider>() };
                }
                else
                {
                    valueTargeat = Physics.OverlapSphere(triggeredColliders.GetCollider(i, j).transform.position, p.startSize);
                }

                foreach (var item in valueTargeat)
                {
                    monster = item.GetComponentInParent<Monster>();

                    if (monster == null)
                        continue;

                    if (!monsterList.Contains(monster))
                        monsterList.Add(monster);
                    else
                        continue;

                    Effect();
                }
            }
        }

        // 5. 更新粒子数据，否则修改不会生效
        particleSystem.SetTriggerParticles(ParticleSystemTriggerEventType.Enter, enterParticles);
    }

    protected virtual void Effect()
    {

    }


    private void OnDisable()
    {
        
    }
}
