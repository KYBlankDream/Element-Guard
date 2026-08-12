using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class GlowingFragmentController : MonoBehaviour
{
    [Header("基础设置")]
    public Color mainColor = new Color(0,0.86f,1,1);
    [Range(0, 50)] public float radius = 1;

    [Header("碎格子效果")]
    public Color background = Color.black;// 间隔透明区域颜色
    [Range (0, 0.9f)] public float innerRadius = 0.7f;// 内圆半径比例
    [Range(0.1f, 1f)] public float outerRadius = 1f;// 外圆半径比例
    public int segmentCount = 32;// 总分段数
    [Range(0, 1)] public float visibleRatio = 0.5f;// 内圆半径比例
    [Range(0, 0.1f)] public float edgeSmooth = 0.02f;// 外圆半径比例
     public float rotationSpeed = 1;// 旋转速度

    private Material _material;

    void Start()
    {
        InitializeMaterial();
        UpdateAllProperties();
    }

    void Update()
    {
#if UNITY_EDITOR
        UpdateAllProperties();
#endif
    }

    void InitializeMaterial()
    {
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            _material = Application.isPlaying ?
                renderer.material :
                renderer.sharedMaterial;
        }
    }

    void UpdateAllProperties()
    {
        if (_material == null) return;

        // 基础参数
        _material.SetColor("_Color", mainColor);
        _material.SetFloat("_Radius", radius);

        // 碎格子参数
        _material.SetColor("_Background", background);
        _material.SetFloat("_InnerRadius", innerRadius);
        _material.SetFloat("_OuterRadius", outerRadius);
        _material.SetInt("_SegmentCount", segmentCount);
        _material.SetFloat("_VisibleRatio", visibleRatio);
        _material.SetFloat("_EdgeSmooth", edgeSmooth);
        _material.SetFloat("_RotationSpeed", rotationSpeed);

        // 同步物体缩放
        transform.localScale = new Vector3(radius, 1, radius);
    }
}
