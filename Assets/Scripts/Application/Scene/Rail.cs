using System.Collections;
using UnityEngine;

public class Rail : MonoBehaviour
{
    public int entrance; // 哪个入口的铁轨
    public bool isRed;   // 是否没有路径，要变红色铁轨

    private static Material[] straightRail;
    private static Material[] bendRail;
    private static Material[] straightRedRail;
    private static Material[] bendRedRail;

    private MeshRenderer meshRenderer;

    private bool isStraight;
    private bool isBend;

    private bool isRailForward;
    private bool isRailBack;
    private bool isRailLeft;
    private bool isRailRight;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        EnsureMaterials();
    }

    private void OnEnable()
    {
        if (meshRenderer == null)
            meshRenderer = GetComponent<MeshRenderer>();
        EnsureMaterials();
    }

    private static void EnsureMaterials()
    {
        if (straightRail == null || straightRail[0] == null)
            straightRail = new Material[] { ResMgr.Instance().LoadRes<Material>(Consts.Res_Material + "铁轨") };
        if (bendRail == null || bendRail[0] == null)
            bendRail = new Material[] { ResMgr.Instance().LoadRes<Material>(Consts.Res_Material + "弯铁轨") };
        if (straightRedRail == null || straightRedRail[0] == null)
            straightRedRail = new Material[] { ResMgr.Instance().LoadRes<Material>(Consts.Res_Material + "红色铁轨") };
        if (bendRedRail == null || bendRedRail[0] == null)
            bendRedRail = new Material[] { ResMgr.Instance().LoadRes<Material>(Consts.Res_Material + "红色弯铁轨") };
    }

    public void InitInfo(int entrance)
    {
        this.entrance = entrance;
    }

    /// <summary>
    /// 直接根据路径上的前后相邻格子(prevCell -> currCell -> nextCell)精确计算直轨/弯轨与朝向，
    /// 彻底避免旧版 Physics.OverlapBox 漏检或被相邻墙体误判导致的错位、交叉问题。
    /// </summary>
    public void InitInfo(int entrance, Cell prevCell, Cell currCell, Cell nextCell)
    {
        this.entrance = entrance;
        this.isRed = false;

        isRailForward = false;
        isRailBack = false;
        isRailLeft = false;
        isRailRight = false;

        if (currCell != null)
        {
            CheckNeighborDirection(currCell, prevCell);
            CheckNeighborDirection(currCell, nextCell);
        }

        ApplyOrientationFromConnections();
        ChangeMaterial();
    }

    private void CheckNeighborDirection(Cell curr, Cell neighbor)
    {
        if (neighbor == null)
            return;

        int dx = neighbor.X - curr.X;
        int dz = neighbor.Z - curr.Z;

        if (dz > 0) isRailForward = true;
        else if (dz < 0) isRailBack = true;

        if (dx < 0) isRailLeft = true;
        else if (dx > 0) isRailRight = true;
    }

    private void ApplyOrientationFromConnections()
    {
        isStraight = false;
        isBend = true;

        if (isRailLeft && isRailBack)
        {
            // 左 <-> 下 弯轨
            transform.rotation = Quaternion.AngleAxis(90f, Vector3.up);
            return;
        }
        if (isRailRight && isRailBack)
        {
            // 右 <-> 下 弯轨
            transform.rotation = Quaternion.AngleAxis(0f, Vector3.up);
            return;
        }
        if (isRailLeft && isRailForward)
        {
            // 左 <-> 上 弯轨
            transform.rotation = Quaternion.AngleAxis(180f, Vector3.up);
            return;
        }
        if (isRailRight && isRailForward)
        {
            // 右 <-> 上 弯轨
            transform.rotation = Quaternion.AngleAxis(-90f, Vector3.up);
            return;
        }

        isBend = false;
        isStraight = true;

        if (isRailLeft || isRailRight)
        {
            // 左右直轨
            transform.rotation = Quaternion.AngleAxis(90f, Vector3.up);
            return;
        }

        // 上下直轨（默认）
        transform.rotation = Quaternion.AngleAxis(0f, Vector3.up);
    }

    public void ChangeMaterial()
    {
        if (meshRenderer == null)
            meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer == null)
            return;

        EnsureMaterials();

        if (isRed)
        {
            meshRenderer.sharedMaterials = isBend ? bendRedRail : straightRedRail;
        }
        else
        {
            meshRenderer.sharedMaterials = isBend ? bendRail : straightRail;
        }
    }

    public IEnumerator YieldRotateAndMaterial()
    {
        yield return null;
        ChangeMaterial();
    }

    private void OnDisable()
    {
        isRailForward = false;
        isRailBack = false;
        isRailLeft = false;
        isRailRight = false;
        isStraight = false;
        isBend = false;
        isRed = false;
    }
}
