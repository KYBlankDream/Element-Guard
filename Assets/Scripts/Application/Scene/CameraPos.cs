using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class CameraPos : MonoBehaviour
{
   // EditorWindow win;
    Vector3 pos = new Vector3();
    
    private void OnEnable()
    {
        pos.y = 10;
        pos.z = 0;
    }
    private void Update()
    {
        if (LevelMgr.Instance().levelInfo != null)
        {
            pos.x = DataMgr.Instance().GetLevelInfo(1).gridX / 2;

            this.transform.position = pos;
        }
    }
    private void OnDisable()
    {
       // win = EditorWindow.GetWindow<GridEditor>();
        //win.Close();
    }
}
