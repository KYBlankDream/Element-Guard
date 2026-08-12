using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CellData
{

    public List<CellInfo> cellList = new List<CellInfo>();

    public CellInfo GetCellInfo(CellVector cellPos)
    {
        for (int i = 0; i < cellList.Count; i++)
        {
            if (cellList[i].cellPos == cellPos)
                return cellList[i];
        }
        return null;
    }
}
