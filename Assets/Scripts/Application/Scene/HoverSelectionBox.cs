using UnityEngine;

/// <summary>
/// 方案2：悬停脚底 MC 风格选中框（不替换原模型材质，不受模型部件数与受击变红影响）
/// </summary>
public class HoverSelectionBox : MonoBehaviour
{
    private static HoverSelectionBox instance;
    public static HoverSelectionBox Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("HoverSelectionBox");
                instance = go.AddComponent<HoverSelectionBox>();
            }
            return instance;
        }
    }

    private GameObject currentTarget;
    private bool isMonsterTarget;
    private float targetSize = 1.08f;
    private float baseYOffset = 0.04f;

    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    private Material boxMat;

    private const float BorderThickness = 0.08f;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        meshFilter = gameObject.AddComponent<MeshFilter>();
        meshRenderer = gameObject.AddComponent<MeshRenderer>();
        meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;

        Shader unlit = Shader.Find("Unlit/Color");
        boxMat = new Material(unlit != null ? unlit : Shader.Find("Sprites/Default"));
        boxMat.color = Color.white;
        meshRenderer.sharedMaterial = boxMat;

        meshFilter.sharedMesh = BuildHollowSquareMesh(1f, BorderThickness);
        meshRenderer.enabled = false;
    }

    public void SetTarget(GameObject target, bool isOn, Color color)
    {
        if (!isOn)
        {
            if (target == null || target == currentTarget)
            {
                currentTarget = null;
                meshRenderer.enabled = false;
            }
            return;
        }

        if (target == null)
            return;

        currentTarget = target;
        isMonsterTarget = target.GetComponent<Monster>() != null;
        boxMat.color = color;

        if (isMonsterTarget)
        {
            targetSize = EstimateHorizontalSize(target, 0.85f, 1.35f);
            baseYOffset = 0.04f;
        }
        else
        {
            targetSize = 1.08f;
            baseYOffset = 0.04f;
        }

        meshRenderer.enabled = true;
        UpdateTransform();
    }

    private float EstimateHorizontalSize(GameObject target, float minSize, float maxSize)
    {
        Renderer[] renderers = target.GetComponentsInChildren<Renderer>();
        if (renderers == null || renderers.Length == 0)
            return 1.0f;

        Bounds b = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            b.Encapsulate(renderers[i].bounds);

        float maxExtent = Mathf.Max(b.size.x, b.size.z);
        return Mathf.Clamp(maxExtent + 0.18f, minSize, maxSize);
    }

    private void LateUpdate()
    {
        if (currentTarget == null || !currentTarget.activeInHierarchy)
        {
            if (meshRenderer.enabled)
            {
                currentTarget = null;
                meshRenderer.enabled = false;
            }
            return;
        }

        UpdateTransform();
    }

    private void UpdateTransform()
    {
        if (currentTarget == null)
            return;

        Vector3 pos = currentTarget.transform.position;
        if (isMonsterTarget)
        {
            // 格子顶面在 cell.Y + 1.0f（怪物脚底所在平面）
            Monster m = currentTarget.GetComponent<Monster>();
            float groundY = (m != null && m.currentCell != null) ? (m.currentCell.Y + 1.0f) : pos.y;
            transform.position = new Vector3(pos.x, groundY + baseYOffset, pos.z);
        }
        else
        {
            // 墙体在 y=1，塔槽上的攻击塔在 y=2，pos.y 本身就是物体底面高度
            transform.position = new Vector3(pos.x, pos.y + baseYOffset, pos.z);
        }

        float pulse = 1f + Mathf.Sin(Time.unscaledTime * 6f) * 0.025f;
        transform.rotation = Quaternion.identity;
        transform.localScale = new Vector3(targetSize * pulse, 1f, targetSize * pulse);
    }

    /// <summary>
    /// 生成单位大小(1x1)的水平空心方框 Mesh
    /// </summary>
    private static Mesh BuildHollowSquareMesh(float size, float thickness)
    {
        float half = size * 0.5f;
        float inner = Mathf.Max(half - thickness, 0.01f);

        Vector3[] verts = new Vector3[16];
        int[] tris = new int[24];

        // 上边 (Z+)
        AddQuad(verts, tris, 0, 0,
            new Vector3(-half, 0, inner),
            new Vector3(-half, 0, half),
            new Vector3(half, 0, half),
            new Vector3(half, 0, inner));
        // 下边 (Z-)
        AddQuad(verts, tris, 4, 6,
            new Vector3(-half, 0, -half),
            new Vector3(-half, 0, -inner),
            new Vector3(half, 0, -inner),
            new Vector3(half, 0, -half));
        // 左边 (X-)
        AddQuad(verts, tris, 8, 12,
            new Vector3(-half, 0, -inner),
            new Vector3(-half, 0, inner),
            new Vector3(-inner, 0, inner),
            new Vector3(-inner, 0, -inner));
        // 右边 (X+)
        AddQuad(verts, tris, 12, 18,
            new Vector3(inner, 0, -inner),
            new Vector3(inner, 0, inner),
            new Vector3(half, 0, inner),
            new Vector3(half, 0, -inner));

        Mesh mesh = new Mesh { name = "HoverSelectionBoxMesh" };
        mesh.vertices = verts;
        mesh.triangles = tris;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    private static void AddQuad(Vector3[] verts, int[] tris, int vIdx, int tIdx, Vector3 bl, Vector3 tl, Vector3 tr, Vector3 br)
    {
        verts[vIdx] = bl;
        verts[vIdx + 1] = tl;
        verts[vIdx + 2] = tr;
        verts[vIdx + 3] = br;

        tris[tIdx] = vIdx;
        tris[tIdx + 1] = vIdx + 1;
        tris[tIdx + 2] = vIdx + 2;
        tris[tIdx + 3] = vIdx;
        tris[tIdx + 4] = vIdx + 2;
        tris[tIdx + 5] = vIdx + 3;
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
        if (boxMat != null)
            Destroy(boxMat);
        if (meshFilter != null && meshFilter.sharedMesh != null)
            Destroy(meshFilter.sharedMesh);
    }
}
