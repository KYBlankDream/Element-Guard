using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rail : MonoBehaviour
{
    public int entrance;//哪个入口的铁轨

    public bool isRed;//是否没有路径，要变红色铁轨

    Material[] straightRail;//直铁轨
    Material[] bendRail;//弯铁轨
    Material[] straightRedRail;//直的红色铁轨
    Material[] bendRedRail;//弯的红色铁轨

    bool isStraight;
    bool isBend;

    public bool isWallForward;
    public bool isWallBack;
    public bool isWallLeft;
    public bool isWallRight;

    public bool isRailForward;
    public bool isRailBack;
    public bool isRailLeft;
    public bool isRailRight;

    Collider[] colliders;

    RaycastHit hit;

    private void OnEnable()
    {
        straightRail = new Material[] { ResMgr.Instance().LoadRes<Material>(Consts.Res_Material + "铁轨") };
        bendRail = new Material[] { ResMgr.Instance().LoadRes<Material>(Consts.Res_Material + "弯铁轨") };
        straightRedRail = new Material[] { ResMgr.Instance().LoadRes<Material>(Consts.Res_Material + "红色铁轨") };
        bendRedRail = new Material[] { ResMgr.Instance().LoadRes<Material>(Consts.Res_Material + "红色弯铁轨") };
    }
    private void Start()
    {
        this.gameObject.AddComponent<BoxCollider>();
    }
    public void InitInfo(int entrance)
    {
        this.entrance = entrance;
    }
    private void Update()
    {
        
    }
    public void RotateDirection()
    {
        colliders = Physics.OverlapBox(this.transform.position,Vector3.one *0.5f,Quaternion.identity);

        for (int i = 0; i < colliders.Length; i++)
        {
            Rail rail = colliders[i].GetComponent<Rail>();
            Cell cell = colliders[i].GetComponent<Cell>();

            Vector3 direction = (colliders[i].transform.position - this.transform.position).normalized;

            if (rail != null)
            {
                if (rail.entrance != entrance)
                    continue;
                if (colliders[i].gameObject == this.gameObject)
                    continue;

                if (Vector3.Dot(direction, Vector3.forward) > 0.8f)
                    isRailForward = true;
                if (Vector3.Dot(direction, Vector3.back) > 0.8f)
                    isRailBack = true;
                if (Vector3.Dot(direction, Vector3.left) > 0.8f)
                    isRailLeft = true;
                if (Vector3.Dot(direction, Vector3.right) > 0.8f)
                    isRailRight = true;
            }

            if (cell!= null && (cell.wallList.Count >0 || cell.IsPreviewWall))
            {

                if (Vector3.Dot(direction, Vector3.forward) > 0.8f)
                    isWallForward = true;
                if (Vector3.Dot(direction, Vector3.back) > 0.8f)
                    isWallBack = true;
                if (Vector3.Dot(direction, Vector3.left) > 0.8f)
                    isWallLeft = true;
                if (Vector3.Dot(direction, Vector3.right) > 0.8f)
                    isWallRight = true;
            }
        }


        isStraight = false;
        isBend = true;
        
        if (isWallForward && isWallRight || (isRailLeft && isRailBack))
        {
            //右上弯
            this.transform.rotation = Quaternion.AngleAxis(90, Vector3.up);
            return;
        }
        if (isWallForward && isWallLeft || (isRailRight && isRailBack))
        {
            //左上弯
            this.transform.rotation = Quaternion.AngleAxis(0, Vector3.up);
            return;
        }
        if (isWallBack && isWallRight || (isRailLeft && isRailForward))
        {
            //右下弯
            this.transform.rotation = Quaternion.AngleAxis(180, Vector3.up);
            return;
        }
        if (isWallBack && isWallLeft || (isRailRight && isRailForward))
        {
            //左下弯
            this.transform.rotation = Quaternion.AngleAxis(-90, Vector3.up);
            return;
        }

        isBend = false;
        isStraight = true;

        if (isWallForward || isWallBack || isRailLeft || isRailRight)
        {
            //直
            
            this.transform.rotation = Quaternion.AngleAxis(90, Vector3.up);
            return;
        }
        if (isWallLeft || isWallRight || isRailForward || isRailBack)
        {
            //直
            this.transform.rotation = Quaternion.AngleAxis(0, Vector3.up);
            return;
        }

    }

    
    public void ChangeMaterial()
    {
        if (isRed)
        {
            if (isBend)
                GetComponent<MeshRenderer>().materials = bendRedRail;
            if (isStraight)
                GetComponent<MeshRenderer>().materials = straightRedRail;
        }
        else
        {
            if (isStraight)
                GetComponent<MeshRenderer>().materials = straightRail;
            if (isBend) 
                GetComponent<MeshRenderer>().materials = bendRail;
        }
    }

    public IEnumerator YieldRotateAndMaterial()
    {
        yield return new WaitForSeconds(0.01f);
        RotateDirection();
        ChangeMaterial();
    }


    private void OnDisable()
    {
        isWallForward = false;
        isWallBack = false;
        isWallLeft = false;
        isWallRight = false;
        isRailForward = false;
        isRailBack = false;
        isRailLeft = false;
        isRailRight = false;

        isRed = false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(this.transform.position + Vector3.up + Vector3.forward, this.transform.position + Vector3.up + Vector3.forward + Vector3.down);
        Gizmos.DrawLine(this.transform.position + Vector3.up + Vector3.back, this.transform.position + Vector3.up + Vector3.back + Vector3.down);
        Gizmos.DrawLine(this.transform.position + Vector3.up + Vector3.left, this.transform.position + Vector3.up + Vector3.left + Vector3.down);
        Gizmos.DrawLine(this.transform.position + Vector3.up + Vector3.right, this.transform.position + Vector3.up + Vector3.right + Vector3.down);
    }
}
