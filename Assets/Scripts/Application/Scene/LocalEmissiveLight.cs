using UnityEngine;

/// <summary>
/// 为发光方块提供自然的 MC 风格局部补光，并跟随场景昼夜亮度调整。
/// 自动将光源点抬升到方块中上部（lightOffset），避免埋在方块底面 y=0 处照不出来。
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(Light))]
public class LocalEmissiveLight : MonoBehaviour
{
    [Header("光照设置")]
    public Color lightColor = new Color(1f, 0.72f, 0.38f);
    [Min(0f)] public float dayIntensity = 0.25f;
    [Min(0f)] public float nightIntensity = 0.85f;
    [Min(0.1f)] public float lightRange = 4.5f;
    [Range(0f, 1f)] public float shadowStrength = 0f;
    public Vector3 lightOffset = new Vector3(0f, 0.65f, 0f);

    [Header("明暗呼吸")]
    public bool flicker = true;
    [Range(0f, 0.3f)] public float flickerAmount = 0.06f;
    [Min(0f)] public float flickerSpeed = 2f;

    Light rootLight;
    Light activeLight;
    float ambientIntensity = 1f;
    float randomOffset;

    void OnEnable()
    {
        CacheLight();
        if (Application.isPlaying)
            randomOffset = Random.value * 100f;
        ApplyLightSettings();
        Illumination.RegisterLocalLight(this);
        UpdateLightIntensity();
    }

    void OnDisable()
    {
        Illumination.UnregisterLocalLight(this);
    }

    void Update()
    {
        UpdateLightIntensity();
    }

    void OnValidate()
    {
        dayIntensity = Mathf.Max(0f, dayIntensity);
        nightIntensity = Mathf.Max(0f, nightIntensity);
        lightRange = Mathf.Max(0.1f, lightRange);
        flickerSpeed = Mathf.Max(0f, flickerSpeed);

        if (!gameObject.scene.IsValid())
            return;

        CacheLight();
        ApplyLightSettings();
        UpdateLightIntensity();
    }

    void CacheLight()
    {
        if (rootLight == null)
            rootLight = GetComponent<Light>();

        // 运行时且处于有效场景实例中才创建子光源，避免对 Prefab 资产执行 SetParent 报错
        if (Application.isPlaying && gameObject.scene.IsValid())
        {
            if (activeLight == null || activeLight == rootLight)
            {
                Transform child = transform.Find("_EmissiveLightPoint");
                if (child == null)
                {
                    GameObject go = new GameObject("_EmissiveLightPoint");
                    go.transform.SetParent(transform, false);
                    child = go.transform;
                }
                child.localPosition = lightOffset;

                activeLight = child.GetComponent<Light>();
                if (activeLight == null)
                    activeLight = child.gameObject.AddComponent<Light>();

                if (rootLight != null)
                    rootLight.enabled = false;
            }
            else
            {
                activeLight.transform.localPosition = lightOffset;
            }
        }
        else
        {
            activeLight = rootLight;
        }
    }

    void ApplyLightSettings()
    {
        if (activeLight == null)
            return;

        activeLight.type = LightType.Point;
        activeLight.renderMode = LightRenderMode.ForcePixel;
        activeLight.color = lightColor;
        activeLight.range = lightRange;
        activeLight.shadows = shadowStrength > 0f ? LightShadows.Soft : LightShadows.None;
        activeLight.shadowStrength = shadowStrength;
    }

    void UpdateLightIntensity()
    {
        CacheLight();
        if (activeLight == null)
            return;

        float nightFactor = 1f - Mathf.Clamp01(ambientIntensity / 2f);
        float targetIntensity = Mathf.Lerp(dayIntensity, nightIntensity, nightFactor);
        float flickerOffset = Application.isPlaying && flicker
            ? Mathf.Sin((Time.time + randomOffset) * flickerSpeed) * flickerAmount
            : 0f;

        activeLight.intensity = Mathf.Max(0f, targetIntensity + flickerOffset);
    }

    public void SetAmbientIntensity(float intensity)
    {
        ambientIntensity = Mathf.Max(0f, intensity);
        UpdateLightIntensity();
    }

    public void RefreshSettings()
    {
        CacheLight();
        ApplyLightSettings();
        UpdateLightIntensity();
    }
}
