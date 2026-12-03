using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// 方案1：基于 CommandBuffer + 屏幕空间边缘扩张的 360° 真模型轮廓描边
/// 支持：多对象同时描边（多格预览墙无缝合并）、可放置区域整体无缝外框、不替换原材质、不与受击闪红冲突
/// </summary>
[RequireComponent(typeof(Camera))]
public class ScreenOutlineEffect : MonoBehaviour
{
    private class OutlineEntry
    {
        public GameObject target;
        public Renderer[] renderers;
        public Color color;
    }

    private static ScreenOutlineEffect instance;
    public static ScreenOutlineEffect Instance
    {
        get
        {
            if (instance == null)
            {
                Camera mainCam = Camera.main;
                if (mainCam == null)
                    return null;

                instance = mainCam.GetComponent<ScreenOutlineEffect>();
                if (instance == null)
                    instance = mainCam.gameObject.AddComponent<ScreenOutlineEffect>();
            }
            return instance;
        }
    }

    private readonly List<OutlineEntry> entries = new List<OutlineEntry>();
    public float outlineWidth = 3.0f;

    // 地图可放置区域整体剪影 Mesh
    private Mesh areaMaskMesh;
    private Color areaMaskColor = new Color(0.25f, 1f, 0.35f, 1f);
    private bool showAreaMask;

    private Material outlineMat;
    private CommandBuffer cmd;
    private Camera cam;

    private static readonly int MaskTexId = Shader.PropertyToID("_OutlineMaskTex");
    private static readonly int OutlineColorId = Shader.PropertyToID("_OutlineColor");
    private static readonly int OutlineWidthId = Shader.PropertyToID("_OutlineWidth");

    private void Awake()
    {
        cam = GetComponent<Camera>();
        Shader shader = Shader.Find("Hidden/ScreenOutline");
        if (shader != null)
            outlineMat = new Material(shader);
        cmd = new CommandBuffer { name = "ScreenOutlineMask" };
    }

    public void SetAreaMaskMesh(Mesh mesh, Color color, bool isOn)
    {
        areaMaskMesh = mesh;
        areaMaskColor = color;
        showAreaMask = isOn && mesh != null;
    }

    public void SetTarget(GameObject target, bool isOn, Color color)
    {
        if (!isOn)
        {
            if (target == null)
            {
                entries.Clear();
                return;
            }

            for (int i = entries.Count - 1; i >= 0; i--)
            {
                if (entries[i].target == null || entries[i].target == target)
                    entries.RemoveAt(i);
            }
            return;
        }

        if (target == null)
            return;

        for (int i = 0; i < entries.Count; i++)
        {
            if (entries[i].target == target)
            {
                entries[i].color = color;
                entries[i].renderers = target.GetComponentsInChildren<Renderer>();
                return;
            }
        }

        entries.Add(new OutlineEntry
        {
            target = target,
            renderers = target.GetComponentsInChildren<Renderer>(),
            color = color
        });
    }

    private void OnRenderImage(RenderTexture src, RenderTexture dst)
    {
        // 清理已销毁的对象引用
        for (int i = entries.Count - 1; i >= 0; i--)
        {
            if (entries[i].target == null)
                entries.RemoveAt(i);
        }

        bool hasAreaPass = showAreaMask && areaMaskMesh != null;

        List<Color> distinctColors = new List<Color>();
        for (int i = 0; i < entries.Count; i++)
        {
            if (!entries[i].target.activeInHierarchy)
                continue;
            if (!distinctColors.Contains(entries[i].color))
                distinctColors.Add(entries[i].color);
        }

        int totalPasses = (hasAreaPass ? 1 : 0) + distinctColors.Count;
        if (outlineMat == null || totalPasses == 0)
        {
            Graphics.Blit(src, dst);
            return;
        }

        RenderTexture maskRT = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.R8);
        RenderTexture tempA = totalPasses > 1 ? RenderTexture.GetTemporary(src.width, src.height, 0, src.format) : null;
        RenderTexture tempB = totalPasses > 2 ? RenderTexture.GetTemporary(src.width, src.height, 0, src.format) : null;

        RenderTexture currentSrc = src;
        int passIndex = 0;

        // 1. 先绘制地图可放置区域大外轮廓（垫在最底层，不盖住预览墙/植物/怪物描边）
        if (hasAreaPass)
        {
            cmd.Clear();
            cmd.SetRenderTarget(maskRT);
            cmd.ClearRenderTarget(false, true, Color.clear);
            cmd.SetViewProjectionMatrices(cam.worldToCameraMatrix, GL.GetGPUProjectionMatrix(cam.projectionMatrix, false));
            cmd.DrawMesh(areaMaskMesh, Matrix4x4.identity, outlineMat, 0, 0);
            Graphics.ExecuteCommandBuffer(cmd);

            outlineMat.SetTexture(MaskTexId, maskRT);
            outlineMat.SetColor(OutlineColorId, areaMaskColor);
            outlineMat.SetFloat(OutlineWidthId, outlineWidth);

            passIndex++;
            RenderTexture currentDst = (passIndex == totalPasses) ? dst : tempA;
            Graphics.Blit(currentSrc, currentDst, outlineMat, 1);
            currentSrc = currentDst;
        }

        // 2. 按颜色分组绘制对象轮廓（同色多格预览墙自动合并为一个无缝轮廓）
        for (int cIdx = 0; cIdx < distinctColors.Count; cIdx++)
        {
            Color col = distinctColors[cIdx];
            cmd.Clear();
            cmd.SetRenderTarget(maskRT);
            cmd.ClearRenderTarget(false, true, Color.clear);
            cmd.SetViewProjectionMatrices(cam.worldToCameraMatrix, GL.GetGPUProjectionMatrix(cam.projectionMatrix, false));

            for (int i = 0; i < entries.Count; i++)
            {
                OutlineEntry entry = entries[i];
                if (entry.target == null || !entry.target.activeInHierarchy || entry.color != col || entry.renderers == null)
                    continue;

                for (int rIdx = 0; rIdx < entry.renderers.Length; rIdx++)
                {
                    Renderer r = entry.renderers[rIdx];
                    if (r == null || !r.enabled || !r.gameObject.activeInHierarchy)
                        continue;
                    if (!(r is MeshRenderer) && !(r is SkinnedMeshRenderer))
                        continue;

                    int subMeshCount = GetSubMeshCount(r);
                    for (int s = 0; s < subMeshCount; s++)
                    {
                        cmd.DrawRenderer(r, outlineMat, s, 0);
                    }
                }
            }

            Graphics.ExecuteCommandBuffer(cmd);

            outlineMat.SetTexture(MaskTexId, maskRT);
            outlineMat.SetColor(OutlineColorId, col);
            outlineMat.SetFloat(OutlineWidthId, outlineWidth);

            passIndex++;
            RenderTexture currentDst;
            if (passIndex == totalPasses)
                currentDst = dst;
            else
                currentDst = (currentSrc == tempA) ? tempB : tempA;

            Graphics.Blit(currentSrc, currentDst, outlineMat, 1);
            currentSrc = currentDst;
        }

        RenderTexture.ReleaseTemporary(maskRT);
        if (tempA != null)
            RenderTexture.ReleaseTemporary(tempA);
        if (tempB != null)
            RenderTexture.ReleaseTemporary(tempB);
    }

    private static int GetSubMeshCount(Renderer r)
    {
        if (r is SkinnedMeshRenderer smr && smr.sharedMesh != null)
            return smr.sharedMesh.subMeshCount;
        MeshFilter mf = r.GetComponent<MeshFilter>();
        if (mf != null && mf.sharedMesh != null)
            return mf.sharedMesh.subMeshCount;
        return 1;
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
        entries.Clear();
        areaMaskMesh = null;
        showAreaMask = false;
        if (cmd != null)
        {
            cmd.Release();
            cmd = null;
        }
        if (outlineMat != null)
            Destroy(outlineMat);
    }
}
