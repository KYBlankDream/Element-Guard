using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainPlayer : MonoBehaviour
{
    Transform head;
    Vector3 s;

    [HideInInspector]
    public bool isUpdateLookAt = true;
    private void Start()
    {
        head = this.transform.FindSon("Head");
    }


    private void Update()
    {
        if (!isUpdateLookAt)
            return;

        s = Input.mousePosition;
        s.z = 2;
        SetHeadRotation(s);
    }

    public void SetHeadRotation(Vector3 pos)
    {
        pos = Camera.main.ScreenToWorldPoint(pos);

        head.LookAt(pos);

        pos.y = this.transform.position.y;
        this.transform.rotation = Quaternion.LookRotation(pos - this.transform.position);
    }
    
}
