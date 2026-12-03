using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Outline
{

    public enum E_OutlinePreviewMode
    {
        ScreenSpaceCommandBuffer, // 方案1：CommandBuffer 360° 屏幕空间真描边
        SelectionBox,             // 方案2：脚底 MC 风格选中框
        OriginalMaterial          // 原版材质替换描边
    }

    // 预览模式切换开关（默认切到方案1供对比，三种方案代码全部完整保留）
    public static E_OutlinePreviewMode previewMode = E_OutlinePreviewMode.ScreenSpaceCommandBuffer;

    // 描边样式配置（屏幕像素宽度，不受模型缩放和相机距离影响）
    public Color outlineColor = Color.white; // 我方单位默认纯白描边（全地形高对比度）
    public Color monsterOutlineColor = new Color(1f, 0.25f, 0.2f, 1f); // 敌方怪物亮红描边
    public float outlineWidth = 3.5f;       // 描边宽度（像素）
    public Color topOutlineColor = Color.green; // 顶部描边颜色
    public float topOutlineWidth = 0.025f;//顶部描边宽度

    public List<Material[]> normalMaterialList = new List<Material[]>();// 默认材质
    private List<Material[]> outlineMaterialList = new List<Material[]>();// 描边材质


    public void SetOutline(GameObject obj, bool isOn)
    {
        Color color = (obj != null && obj.GetComponent<Monster>() != null) ? monsterOutlineColor : outlineColor;
        ApplyOutline(obj, isOn, color);
    }

    public void SetOutline(GameObject obj, bool isOn, E_UITab tab)
    {
        // 背包中的预览对象不显示场景描边
        if (tab == E_UITab.BackPack)
            return;
        Color color = (obj != null && obj.GetComponent<Monster>() != null) ? monsterOutlineColor : outlineColor;
        ApplyOutline(obj, isOn, color);
    }

    private void ApplyOutline(GameObject obj, bool isOn, Color targetOutlineColor)
    {
        if (previewMode == E_OutlinePreviewMode.ScreenSpaceCommandBuffer)
        {
            ScreenOutlineEffect effect = ScreenOutlineEffect.Instance;
            if (effect != null)
                effect.SetTarget(obj, isOn, targetOutlineColor);
            return;
        }

        if (previewMode == E_OutlinePreviewMode.SelectionBox)
        {
            HoverSelectionBox.Instance.SetTarget(obj, isOn, targetOutlineColor);
            return;
        }

        if (obj == null)
            return;

        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        if (renderers == null || renderers.Length == 0)
            return;

        // 仅首次记录原始材质，避免反复悬停时把描边材质错当成默认材质保存
        if (normalMaterialList.Count == 0)
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                normalMaterialList.Add(renderers[i].materials);
            }
        }

        if (isOn)
        {
            if (outlineMaterialList.Count <= 0)
            {
                Shader outlineShader = Shader.Find("Unlit/Outline");
                if (outlineShader == null)
                    return;

                bool hasSmoothNormals = obj.GetComponentInChildren<SmoothNormals>() != null;

                for (int j = 0; j < normalMaterialList.Count; j++)
                {
                    outlineMaterialList.Add(new Material[normalMaterialList[j].Length]);

                    for (int i = 0; i < normalMaterialList[j].Length; i++)
                    {
                        Material srcMat = normalMaterialList[j][i];
                        if (srcMat == null)
                            continue;

                        Material outlineMat = new Material(outlineShader);
                        if (srcMat.HasProperty("_MainTex"))
                            outlineMat.SetTexture("_MainTex", srcMat.GetTexture("_MainTex"));
                        if (srcMat.HasProperty("_Color"))
                            outlineMat.SetColor("_Color", srcMat.GetColor("_Color"));
                        if (srcMat.HasProperty("_Glossiness"))
                            outlineMat.SetFloat("_Glossiness", srcMat.GetFloat("_Glossiness"));
                        if (srcMat.HasProperty("_Metallic"))
                            outlineMat.SetFloat("_Metallic", srcMat.GetFloat("_Metallic"));
                        if (srcMat.HasProperty("_Mode"))
                        {
                            float mode = srcMat.GetFloat("_Mode");
                            outlineMat.SetFloat("_Mode", mode);
                            // 仅在非 Transparent 模式下沿用原 BlendMode，避免史莱姆等半透外层打乱 Stencil 描边顺序
                            if (mode < 2f)
                                outlineMat.SetupMaterialWithBlendMode((BlendMode)mode);
                        }
                        outlineMat.SetColor("_OutlineColor", targetOutlineColor);
                        outlineMat.SetFloat("_OutlineWidth", outlineWidth);
                        outlineMat.SetFloat("_UseSmoothNormal", hasSmoothNormals ? 1f : 0f);

                        outlineMaterialList[j][i] = outlineMat;
                    }
                }
            }

            int count = Mathf.Min(renderers.Length, outlineMaterialList.Count);
            for (int i = 0; i < count; i++)
            {
                renderers[i].materials = outlineMaterialList[i];
            }
        }
        else
        {
            int count = Mathf.Min(renderers.Length, normalMaterialList.Count);
            for (int i = 0; i < count; i++)
            {
                renderers[i].materials = normalMaterialList[i];
            }
        }
    }


    public void SetTopOutline(bool isOn)
    {
        List<Cell> cellList = LevelMgr.Instance().GetAllActiveArea();
        List<Renderer[]> renderers = new List<Renderer[]>();
        for (int x = 0; x < cellList.Count; x++)
        {
            Renderer[] ren = cellList[x].transform.GetComponentsInChildren<Renderer>();
            renderers.Add(ren);
        }
        if (normalMaterialList.Count <= 0)
        {

            for (int y = 0; y < renderers.Count; y++)
            {
                for (int i = 0; i < renderers[y].Length; i++)
                {
                    normalMaterialList.Add(renderers[y][i].materials);
                }
            }
        }


        if (isOn)
        {
            if (outlineMaterialList.Count <= 0)
            {
                for (int j = 0; j < normalMaterialList.Count; j++)
                {
                    // 创建顶部描边材质实例
                    outlineMaterialList.Add(new Material[normalMaterialList[j].Length]);

                    for (int i = 0; i < normalMaterialList[j].Length; i++)
                    {
                        outlineMaterialList[j][i] = normalMaterialList[j][i];

                        Material outlineMat = new Material(Shader.Find("Custom/TopOutline"));
                        outlineMat.SetTexture("_MainTex", normalMaterialList[j][i].GetTexture("_MainTex"));
                        outlineMat.SetColor("_Color", normalMaterialList[j][i].GetColor("_Color"));
                        outlineMat.SetColor("_OutlineColor", topOutlineColor);
                        outlineMat.SetFloat("_OutlineWidth", topOutlineWidth);

                        // 保存 Renderer 使用的顶部描边材质
                        outlineMaterialList[j][i] = outlineMat;
                    }
                }
            }

            // 应用顶部描边材质
            if (renderers != null)
            {
                for (int y = 0; y < renderers.Count; y++)
                {
                    for (int i = 0; i < renderers[y].Length; i++)
                    {
                        renderers[y][i].materials = outlineMaterialList[y];
                    }
                }
            }
        }
        else
        {
            // 恢复默认材质
            if (renderers != null)
            {
                for (int y = 0; y < renderers.Count; y++)
                {
                    for (int i = 0; i < renderers[y].Length; i++)
                    {
                        renderers[y][i].materials = normalMaterialList[y];
                    }
                }
            }

            normalMaterialList.Clear();
        }
    }

    public void ClearMaterial()
    {
        normalMaterialList.Clear();
        outlineMaterialList.Clear();
    }
}
