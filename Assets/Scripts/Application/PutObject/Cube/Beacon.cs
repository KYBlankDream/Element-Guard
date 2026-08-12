using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Beacon : MonoBehaviour
{

    private void Update()
    {
        this.transform.rotation = Quaternion.AngleAxis(0.75f, Vector3.up) * this.transform.rotation;
    }
}
