using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pig : Monster
{
    bool sixtySix;//百分之66
    bool thirtyThree;//百分之33

    bool isRecover;//正在恢复

    AudioSource source;



    private void FixedUpdate()
    {
        if(isRecover)
        {
            if (source!=null && !source.isPlaying)
            {
                MusicMgr.Instance().ChangeSoundClip(this.source, "吃", 3);
                this.source.Play();
            }

        }
    }

    public override void Move()
    {
        base.Move();
    }

    public override void ChangeHp(float hp, bool isPercentOrValue, bool isMaxOrCurrent, bool isTriggerAnimation, bool isHasSound = true, float defPenetration = 0, float shieldExtraDamage = 0)
    {
        base.ChangeHp(hp, isPercentOrValue, isMaxOrCurrent, isTriggerAnimation, isHasSound, defPenetration, shieldExtraDamage);

        if (!sixtySix && CurrentHp <= MaxHp * 0.66f)
        {
            IsCanMove = false;
            sixtySix = true;
            animator.SetBool("Recover", true);
        }

        if (!sixtySix)
            return;

        if (!thirtyThree && CurrentHp <= MaxHp * 0.33f)
        {
            IsCanMove = false;
            thirtyThree = true;
            animator.SetBool("Recover", true);
        }
    }

    public void Recover()
    {
        //开启协程
        StartCoroutine(YieldMove());

        isRecover = true;

        //播放吃的音效
        MusicMgr.Instance().PlaySound("吃", 3, (source) =>
        {
            this.source = source;
            MusicMgr.Instance().SetSoundNoPlayingRemove(false);
        });


    }

    IEnumerator YieldMove()
    {
        yield return new WaitForSeconds(2);
        //加血
        ChangeHp(0.1f, true, true, false);

        //动画的恢复变成false
        animator.SetBool("Recover", false);

        //没有正在恢复
        isRecover = false;
        //移除这个吃的音效
        MusicMgr.Instance().RemoveSound(source);
        MusicMgr.Instance().SetSoundNoPlayingRemove(true);

        //可以移动
        if (this.CurrentHp >0)
            IsCanMove = true;

    }


    public override void OnDisable()
    {
        base.OnDisable();

        sixtySix = false;
        thirtyThree = false;
        isRecover = false;

        if(source!= null)
            MusicMgr.Instance().RemoveSound(source);
    }
}
