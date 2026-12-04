using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wolf : Monster
{
    private bool isTriggerOver; // 是否已触发过跳跃（每只狼只跳一次）
    private bool isJumping;     // 是否正在跳跃中

    public override void Move()
    {
        if (isJumping)
            return;

        base.Move();

        if (isTriggerOver)
            return;

        MoveRayCheckCube(0.6f, 1.6f, this.transform, (wallComp) =>
        {
            if (isTriggerOver || isJumping)
                return;

            // 检查落点（前方 2 格）是否在可通行区域且未被墙体阻挡，避免跳进双层墙或界外直接消失
            if (!TryGetValidLandingCell(out Cell landingCell))
                return;

            isTriggerOver = true;
            StartCoroutine(JumpOverBlock(landingCell));
        });
    }

    private bool TryGetValidLandingCell(out Cell landingCell)
    {
        landingCell = null;

        // 将朝向对齐到最近的主轴方向（±X / ±Z），确保精准落到目标网格中心
        Vector3 dir = transform.forward;
        int stepX = 0;
        int stepZ = 0;
        if (Mathf.Abs(dir.x) >= Mathf.Abs(dir.z))
            stepX = dir.x >= 0f ? 1 : -1;
        else
            stepZ = dir.z >= 0f ? 1 : -1;

        int curX = currentCell != null ? currentCell.X : Mathf.RoundToInt(transform.position.x);
        int curZ = currentCell != null ? currentCell.Z : Mathf.RoundToInt(transform.position.z);

        CellVector landingVec = new CellVector(curX + stepX * 2, 0, curZ + stepZ * 2);
        Cell candidate = LevelMgr.Instance().GetCellByVector(landingVec);
        if (candidate == null || !candidate.isUpdateActiveArea || candidate.isBlockedByWall)
            return false;

        List<Cell> pathFromLanding = LevelMgr.Instance().GetShortesPath(candidate);
        if (pathFromLanding == null || pathFromLanding.Count == 0)
            return false;

        landingCell = candidate;
        return true;
    }

    private IEnumerator JumpOverBlock(Cell landingCell)
    {
        isJumping = true;
        IsCanMove = false;

        float jumpHeight = 2f; // 控制跳跃高度
        float jumpTime = 0.4f; // 上升时间
        float fallTime = 0.3f; // 下落时间

        Vector3 startPos = transform.position;
        Vector3 endPos = new Vector3(landingCell.X, startPos.y, landingCell.Z);
        Vector3 peakPos = (startPos + endPos) * 0.5f + Vector3.up * Mathf.Max(0.5f, jumpHeight - 1f);

        if (animator != null)
            animator.SetBool("Jump", true);

        float elapsed = 0f;
        while (elapsed < jumpTime)
        {
            if (isDeath)
                yield break;

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / jumpTime);
            transform.position = Vector3.Lerp(startPos, peakPos, t);
            yield return null;
        }

        if (animator != null)
        {
            animator.SetBool("Jump", false);
            animator.SetBool("Fall", true);
        }

        elapsed = 0f;
        while (elapsed < fallTime)
        {
            if (isDeath)
                yield break;

            elapsed += Time.deltaTime;
            // 修复：之前误除以 jumpTime(0.4) 而非 fallTime(0.3)，导致 t 最高只到 0.75 悬空落不到地面
            float t = Mathf.Clamp01(elapsed / fallTime);
            transform.position = Vector3.Lerp(peakPos, endPos, t);
            yield return null;
        }

        transform.position = endPos;

        if (animator != null)
            animator.SetBool("Fall", false);

        // 修复：先将 currentCell 更新为落点格子，再重新寻路，避免从旧格子寻路把狼拉回墙前
        currentCell = landingCell;
        isJumping = false;
        IsCanMove = true;
        GetPath();
    }

    public override void OnDisable()
    {
        StopAllCoroutines();
        isTriggerOver = false;
        isJumping = false;
        if (animator != null)
        {
            animator.SetBool("Jump", false);
            animator.SetBool("Fall", false);
        }

        base.OnDisable();
    }
}
