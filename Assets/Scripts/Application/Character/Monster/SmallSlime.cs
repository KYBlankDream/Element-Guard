using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmallSlime : Slime
{
    Vector3 posOffset;
    public void InitInfo(Vector3 posOffset)
    {
        this.posOffset = posOffset;
        this.transform.position += posOffset;
        isBigSlime = false;
    }

    public override void Move()
    {
        //中间可能会有阻挡，不移动，进行攻击
        if (!IsCanMove || isEntangle || isImmobilize || isStun || CurrentHp <= 0)
        {
            isMoveing = false;
            return;
        }


        this.transform.position = Vector3.MoveTowards(this.transform.position, nextCell.cellPos.GetVector3() + Vector3.up+ posOffset, CurrentMoveSpeed * Time.deltaTime);
        isMoveing = true;
        //如果到达下一个点，就接着得到下一个点
        if (IsInNextCell())
        {
            currentIndex++;

            SetNextVector();
        }

    }

    public override bool IsInNextCell()
    {
        RaycastHit hit;
        if (Physics.Raycast(this.transform.position + Vector3.up, Vector3.down, out hit, 100, 1 << LayerMask.NameToLayer("Cell")))
        {
            //如果检测到的格子不是当前的格子了，就移除格子的怪物
            if (currentCell != null && hit.transform.GetComponent<Cell>() != currentCell)
                currentCell.RemoveMonster(this);

            //然后设置当前格子为现在检测到的格子
            currentCell = hit.transform.GetComponent<Cell>();
            currentCell.AddMonster(this);
            //格子位置 = 碰撞到物体的格子位置
            cellPos = currentCell.cellPos;

            if (cellPos == nextCell.cellPos && Vector3.Distance(this.transform.position, cellPos.GetVector3() +Vector3.up + posOffset) <= 0.05f)
            {
                return true;
            }
        }
        return false;
    }
}
