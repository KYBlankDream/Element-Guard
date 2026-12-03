using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 地图可放置区域大范围外轮廓：将整片可放置区顶面合并为单个 Mesh 交给 ScreenOutlineEffect 做屏幕空间无缝描边
/// 彻底消除格子边角漏缝与深度冲突，且仅占 1 次 DrawMesh
/// </summary>
public static class ActiveAreaBorder
{
    private static Mesh areaMaskMesh;
    private static readonly Color BorderColor = new Color(0.25f, 1f, 0.35f, 1f);

    public static void SetVisible(bool isOn)
    {
        ScreenOutlineEffect effect = ScreenOutlineEffect.Instance;
        if (effect == null)
            return;

        if (!isOn)
        {
            effect.SetAreaMaskMesh(null, BorderColor, false);
            return;
        }

        if (areaMaskMesh == null)
            BuildAreaMaskMesh();

        effect.SetAreaMaskMesh(areaMaskMesh, BorderColor, areaMaskMesh != null);
    }

    public static void Clear()
    {
        ScreenOutlineEffect effect = ScreenOutlineEffect.Instance;
        if (effect != null)
            effect.SetAreaMaskMesh(null, BorderColor, false);

        if (areaMaskMesh != null)
        {
            Object.Destroy(areaMaskMesh);
            areaMaskMesh = null;
        }
    }

    private static void BuildAreaMaskMesh()
    {
        List<Cell> activeCells = LevelMgr.Instance().GetAllActiveArea();
        if (activeCells == null || activeCells.Count == 0)
            return;

        List<Vector3> verts = new List<Vector3>(activeCells.Count * 4);
        List<int> tris = new List<int>(activeCells.Count * 6);
        float half = 0.5f;

        for (int i = 0; i < activeCells.Count; i++)
        {
            Cell c = activeCells[i];
            if (c == null)
                continue;

            int x = c.X;
            int z = c.Z;
            float y = c.Y + 1.0f;

            int idx = verts.Count;
            verts.Add(new Vector3(x - half, y, z - half));
            verts.Add(new Vector3(x - half, y, z + half));
            verts.Add(new Vector3(x + half, y, z + half));
            verts.Add(new Vector3(x + half, y, z - half));

            tris.Add(idx);
            tris.Add(idx + 1);
            tris.Add(idx + 2);
            tris.Add(idx);
            tris.Add(idx + 2);
            tris.Add(idx + 3);
        }

        if (verts.Count == 0)
            return;

        areaMaskMesh = new Mesh { name = "ActiveAreaMaskMesh" };
        if (verts.Count > 65000)
            areaMaskMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        areaMaskMesh.SetVertices(verts);
        areaMaskMesh.SetTriangles(tris, 0);
        areaMaskMesh.RecalculateBounds();
    }
}
