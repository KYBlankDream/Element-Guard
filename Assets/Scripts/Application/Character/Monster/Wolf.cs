using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Wolf : Monster
{
    bool isTriggerOver;//是否触发过



    public override void Move()
    {
        base.Move();

        if (isTriggerOver)
            return;
        MoveRayCheckCube(0.6f,1.6f, this.transform, (wallComp) =>
        {
            isTriggerOver = true;
            StartCoroutine(JumpOverBlock());
        });
    }



    IEnumerator JumpOverBlock()
    {
        float jumpHeight = 2f;  // 控制跳跃高度
        float jumpTime = 0.4f;  // 跳到顶部的时间
        float fallTime = 0.3f;  // 从顶部落下的时间

        Vector3 startPos = transform.position;
        Vector3 peakPos = startPos + transform.forward + Vector3.up * (jumpHeight-1); // 跳到最高点
        Vector3 endPos = startPos + transform.forward * 2f; // 落在前方2格

        animator.SetBool("Jump", true);
        float elapsed = 0;
        while (elapsed < jumpTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / jumpTime;
            transform.position = Vector3.Lerp(startPos, peakPos, t);
            yield return null;
        }

        animator.SetBool("Jump", false);
        animator.SetBool("Fall", true);
        elapsed = 0;
        while (elapsed < fallTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / jumpTime;
            transform.position = Vector3.Lerp(peakPos, endPos, t);
            yield return null;
        }

        animator.SetBool("Fall", false);
        GetPath();
    }


    public override void OnDisable()
    {
        base.OnDisable();

        isTriggerOver = false;
    }
}
