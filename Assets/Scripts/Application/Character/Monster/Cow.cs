using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cow : Monster
{
    float skillTime = 10;//技能触发间隔
    float timer;//计时器

    float generatorShieldValue = 50;//生成护盾值


    public override void Update()
    {
        base.Update();

        if (CurrentHp <= 0)
            return;

        timer += Time.deltaTime;

        if(timer >= skillTime)
        {
            timer = 0;
            //触发技能

            Skill();
        }
    }

    public void Skill()
    {
        animator.SetTrigger("Shield");
    }

    public void GeneratorShield()
    {
        ChangeShield(generatorShieldValue);
    }

    public override void OnDisable()
    {
        base.OnDisable();
        timer = 0;
    }
}
