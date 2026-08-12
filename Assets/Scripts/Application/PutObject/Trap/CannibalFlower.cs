using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 食人花
/// </summary>
public class CannibalFlower : Trap
{
    Ray ray;
    RaycastHit hit;

    public bool isMasticatoring;//是否正在咀嚼

    Monster monster;

    public void Atk()
    {
        if (monster != null)
        {
            monster.transform.position = Vector3.one * 999;
            isMasticatoring = true;
            MusicMgr.Instance().PlaySound(Consts.Res_Sound_ShootObj + "大嘴花");
        }
        else
        {
            animator.SetBool("EatStart", false);
            isMasticatoring = false;
        }
    }

    public void Damage()
    {
        if(currentTriggerIntervalTimer >= lvInfo.atkSpeed)
        {
            currentTriggerIntervalTimer = 0;
            monster.ChangeHp(-lvInfo.atk, false, false, false,false);
        }

        if(monster.CurrentHp <= 0)
        {
            animator.SetTrigger("EatEnd");
            isMasticatoring = false;
            currentTriggerNum++;
        }
    }


    public override void Update()
    {
        base.Update();
        if(currentTriggerNum > itemInfo.trapTriggerNum)
        {
            Destroy(this.gameObject);
        }

        if(wall != null)
        {
            ray = new Ray(this.transform.position + Vector3.up * 0.5f, this.transform.forward);
            if (isMasticatoring)
            {
                Damage();
            }
            else
            {
                if(Physics.Raycast(ray,out hit, lvInfo.atkDis, 1 << LayerMask.NameToLayer("Monster")))
                {

                    monster = hit.transform.GetComponentInParent<Monster>();

                    if(monster != null)
                    {
                        animator.SetBool("EatStart", true);
                        animator.SetBool("Atk",true);
                    }
                    else
                    {
                        animator.SetBool("EatStart", false);
                        animator.SetBool("Atk", false);
                    }
                }
                else
                {
                    animator.SetBool("EatStart", false);
                    animator.SetBool("Atk", false);
                }
            }

        }

    }
    private void OnTriggerStay(Collider other)
    {

    }

    public override void OnDisable()
    {
        base.OnDisable();

        if(monster != null && isMasticatoring)
        {
            monster.transform.position = this.transform.position;
            isMasticatoring=false;
        }
    }

}
