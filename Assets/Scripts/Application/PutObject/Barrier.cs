using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Barrier : MonoBehaviour
{

    private int hp;//障碍物生命值

    public int Hp
    {
        get { return hp; }
    }

    public virtual void Wound(int value)
    {
        this.hp -= value;
        if (this.hp <= 0)
        {
            //播放动画


            Destroy(this.gameObject);
        }
    }
}
