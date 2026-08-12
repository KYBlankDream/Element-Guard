using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Minecar : MonoBehaviour
{
    int moveSpeed = 20;
    List<Cell> shortesPath;

    Cell currentCell;
    Cell nextCell;
    int currentIndex;
    CellVector cellPos;
    private void Update()
    {
        Move();
    }

    void Move()
    {
        this.transform.position = Vector3.MoveTowards(this.transform.position, nextCell.cellPos.GetVector3() + Vector3.up, moveSpeed * Time.deltaTime);

        if(IsInNextCell())
        {
            currentIndex++;

            GetMoveDirection();
        }
    }

    /// <summary>
    /// 获得移动路径
    /// </summary>
    public void GetPath(List<Cell> path)
    {
        shortesPath = path;
        if (shortesPath == null)
            TipObjectMgr.Instance().RemoveMineCar();

        this.transform.position = shortesPath[0].cellPos.GetVector3() + Vector3.up;
        currentCell = shortesPath[0];
        nextCell = shortesPath[1];
        currentIndex = 0;
        
    }

    Cell GetNextCell(int currentIndex)
    {
        if(currentIndex +1 >=shortesPath.Count -1)
        {
            GetPath(shortesPath);
            return nextCell;
        }
        return shortesPath[currentIndex+1];
    }

    public bool IsInNextCell()
    {
        RaycastHit hit;
        if (Physics.Raycast(this.transform.position + Vector3.up, Vector3.down, out hit, 100, 1 << LayerMask.NameToLayer("Cell")))
        {
            //然后设置当前格子为现在检测到的格子
            currentCell = hit.transform.GetComponent<Cell>();

            //格子位置 = 碰撞到物体的格子位置
            cellPos = currentCell.cellPos;

            if (cellPos == nextCell.cellPos && Vector3.Distance(this.transform.position, cellPos.GetVector3() + Vector3.up) <= 0.05f)
            {
                return true;
            }
        }
        return false;
    }


    public void GetMoveDirection()
    {
        //下一个格子
        nextCell = GetNextCell(currentIndex);

        if (currentCell.X > nextCell.X)
            this.transform.rotation = Quaternion.AngleAxis(-90, Vector3.up);
        else if (currentCell.X < nextCell.X)
            this.transform.rotation = Quaternion.AngleAxis(90, Vector3.up);


        if (currentCell.Z < nextCell.Z)
            this.transform.rotation = Quaternion.AngleAxis(0, Vector3.up);
        else if (currentCell.Z > nextCell.Z)
            this.transform.rotation = Quaternion.AngleAxis(180, Vector3.up);
    }
}
