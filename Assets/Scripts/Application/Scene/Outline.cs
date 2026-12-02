using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Outline
{

    // 描边样式配置
    public Color outlineColor = Color.yellow; // 描边颜色
    public float outlineWidth = 0.2f;       // 描边宽度
    public Color topOutlineColor = Color.green; // 顶部描边颜色
    public float topOutlineWidth = 0.025f;//顶部描边宽度

    public List<Material[]> normalMaterialList = new List<Material[]>();// 默认材质
    private List<Material[]> outlineMaterialList = new List<Material[]>();// 描边材质


    public void SetOutline(GameObject obj, bool isOn)
    {
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        for (int i = 0; i < renderers.Length; i++)
        {
            normalMaterialList.Add(renderers[i].materials);
        }
        if (isOn)
        {
            if (outlineMaterialList.Count <= 0)
            {
                for (int j = 0; j < normalMaterialList.Count; j++)
                {
                    // 创建描边材质实例
                    outlineMaterialList.Add(new Material[normalMaterialList[j].Length]);

                    for (int i = 0; i < normalMaterialList[j].Length; i++)
                    {
                        outlineMaterialList[j][i] = normalMaterialList[j][i];

                        Material outlineMat = new Material(Shader.Find("Unlit/Outline"));
                        outlineMat.SetTexture("_MainTex", normalMaterialList[j][i].GetTexture("_MainTex"));
                        outlineMat.SetFloat("_Mode", normalMaterialList[j][i].GetFloat("_Mode"));
                        outlineMat.SetupMaterialWithBlendMode((BlendMode)outlineMat.GetFloat("_Mode"));
                        outlineMat.SetColor("_Color", normalMaterialList[j][i].GetColor("_Color"));
                        outlineMat.SetColor("_OutlineColor", outlineColor);
                        outlineMat.SetFloat("_OutlineWidth", outlineWidth);

                        // 保存 Renderer 使用的描边材质
                        outlineMaterialList[j][i] = outlineMat;
                    }
                }
            }

            // 应用描边材质
            if (renderers != null)
            {
                for (int i = 0; i < renderers.Length; i++)
                {
                    renderers[i].materials = outlineMaterialList[i];
                }
            }
        }
        else
        {
            // 恢复默认材质
            if (renderers != null)
            {
                for (int i = 0; i < renderers.Length; i++)
                {
                    renderers[i].materials = normalMaterialList[i];
                }
            }
        }
    }
    public void SetOutline(GameObject obj, bool isOn,E_UITab tab)
    {
        // 背包中的预览对象不显示场景描边
        if (tab == E_UITab.BackPack)
            return;
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        for (int i = 0; i < renderers.Length; i++)
        {
            normalMaterialList.Add(renderers[i].materials);
        }
        if (isOn)
        {
            if (outlineMaterialList.Count <= 0)
            {
                for (int j = 0; j < normalMaterialList.Count; j++)
                {
                    // 创建描边材质实例
                    outlineMaterialList.Add(new Material[normalMaterialList[j].Length]);

                    for (int i = 0; i < normalMaterialList[j].Length; i++)
                    {
                        outlineMaterialList[j][i] = normalMaterialList[j][i];

                        Material outlineMat = new Material(Shader.Find("Unlit/Outline"));
                        outlineMat.SetTexture("_MainTex", normalMaterialList[j][i].GetTexture("_MainTex"));
                        outlineMat.SetFloat("_Mode", normalMaterialList[j][i].GetFloat("_Mode"));
                        outlineMat.SetupMaterialWithBlendMode((BlendMode)outlineMat.GetFloat("_Mode"));
                        outlineMat.SetColor("_Color", normalMaterialList[j][i].GetColor("_Color"));
                        outlineMat.SetColor("_OutlineColor", outlineColor);
                        outlineMat.SetFloat("_OutlineWidth", outlineWidth);

                        // 保存 Renderer 使用的描边材质
                        outlineMaterialList[j][i] = outlineMat;
                    }
                }
            }

            // 应用描边材质
            if (renderers != null)
            {
                for (int i = 0; i < renderers.Length; i++)
                {
                    renderers[i].materials = outlineMaterialList[i];
                }
            }
        }
        else
        {
            // 恢复默认材质
            if (renderers != null)
            {
                for (int i = 0; i < renderers.Length; i++)
                {
                    renderers[i].materials = normalMaterialList[i];
                }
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
