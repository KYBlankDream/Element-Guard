using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

[ExecuteInEditMode]
public class SkillRangeAdvancedController : MonoBehaviour
{
    [Header("基础设置")]
    public Color mainColor = Color.red;

    public bool isControllerSize;

    [Range(0, 50)] public float radius = 5;
    public bool enableFade = true;
    [Range(0, 5)] public float fadePower = 2;

    public enum ShapeType { Circle, Sector, Rectangle, Ring }
    [Header("形状")]
    public ShapeType shapeType = ShapeType.Circle;
    [Range(0, 360)] public float sectorAngle = 90;
    public Vector2 rectangleSize = new Vector2(5, 2);
    [Range(0, 1)] public float ringInnerRadius = 0.7f;

    [Header("边缘效果")]
    public bool enableEdge = true;
    public Color edgeColor = Color.yellow;
    [Range(0, 1)] public float edgeWidth = 0.2f;
    public bool enableEdgeGlow = true;
    [Range(0, 5)] public float glowSpeed = 1;

    [Header("动态效果")]
    public bool enableRipple;
    [Range(0, 5)] public float rippleSpeed = 2;
    [Range(0, 20)] public float rippleDensity = 10;
    public bool enableHover;
    [Range(0, 2)] public float hoverIntensity = 0.5f;

    [Header("高级效果")]
    public bool enablePulse;
    [Range(0, 5)] public float pulseSpeed = 1;
    public bool enableMultiEdge;
    public Color edge2Color = Color.cyan;
    [Range(0, 1)] public float edge2Width = 0.1f;

    private Material _material;


    void Start()
    {
        InitializeMaterial();
        UpdateAllProperties();
    }


    protected virtual void Update()
    {
#if UNITY_EDITOR
        UpdateAllProperties();
#endif

        if (enableHover)
        {
            UpdateHoverEffect();
        }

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
        _material.SetColor("_MainColor", mainColor);
        _material.SetFloat("_Radius", radius);
        SetShaderKeyword("_ENABLE_FADE", enableFade);
        _material.SetFloat("_FadePower", fadePower);

        // 形状参数
        _material.SetInt("_ShapeType", (int)shapeType);
        _material.SetFloat("_SectorAngle", sectorAngle);
        _material.SetFloat("_RectWidth", rectangleSize.x);
        _material.SetFloat("_RectLength", rectangleSize.y);
        _material.SetFloat("_RingInnerRadius", ringInnerRadius);

        // 边缘效果
        SetShaderKeyword("_ENABLE_EDGE", enableEdge);
        _material.SetColor("_EdgeColor", edgeColor);
        _material.SetFloat("_EdgeWidth", edgeWidth);
        SetShaderKeyword("_ENABLE_EDGE_GLOW", enableEdgeGlow);
        _material.SetFloat("_GlowSpeed", glowSpeed);

        // 动态效果
        SetShaderKeyword("_ENABLE_RIPPLE", enableRipple);
        _material.SetFloat("_RippleSpeed", rippleSpeed);
        _material.SetFloat("_RippleDensity", rippleDensity);
        SetShaderKeyword("_ENABLE_HOVER", enableHover);
        _material.SetFloat("_HoverIntensity", hoverIntensity);

        // 高级效果
        SetShaderKeyword("_ENABLE_PULSE", enablePulse);
        _material.SetFloat("_PulseSpeed", pulseSpeed);
        SetShaderKeyword("_ENABLE_MULTI_EDGE", enableMultiEdge);
        _material.SetColor("_Edge2Color", edge2Color);
        _material.SetFloat("_Edge2Width", edge2Width);

        if (isControllerSize)
        {
            // 同步物体缩放
            transform.localScale = new Vector3(radius, 1, radius);
        }
    }

    void UpdateHoverEffect()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            float dist = Vector3.Distance(hit.point, transform.position);
            float intensity = Mathf.Clamp01(1 - dist / radius) * hoverIntensity;
            _material.SetFloat("_HoverIntensity", intensity);
        }
    }

    void SetShaderKeyword(string keyword, bool state)
    {
        if (state) 
            _material.EnableKeyword(keyword);
        else 
            _material.DisableKeyword(keyword);
    }



}