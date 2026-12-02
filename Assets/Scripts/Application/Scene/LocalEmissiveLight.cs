using UnityEngine;

/// <summary>
/// 为发光方块提供克制的局部彩色补光，并跟随场景昼夜亮度调整。
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(Light))]
public class LocalEmissiveLight : MonoBehaviour
{
    [Header("光照设置")]
    public Color lightColor = new Color(1f, 0.45f, 0.12f);
    [Min(0f)] public float dayIntensity = 1.5f;
    [Min(0f)] public float nightIntensity = 4f;
    [Min(0.1f)] public float lightRange = 7f;
    [Range(0f, 1f)] public float shadowStrength = 0f;

    [Header("明暗呼吸")]
    public bool flicker = true;
    [Range(0f, 0.3f)] public float flickerAmount = 0.08f;
    [Min(0f)] public float flickerSpeed = 2f;

    Light localLight;
    float ambientIntensity = 1f;
    float randomOffset;

    void OnEnable()
    {
        CacheLight();
        if (Application.isPlaying)
            randomOffset = Random.value * 100f;
        ApplyLightSettings();
        UpdateLightIntensity();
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

        CacheLight();
        ApplyLightSettings();
        UpdateLightIntensity();
    }

    void CacheLight()
    {
        if (localLight == null)
            localLight = GetComponent<Light>();
    }

    void ApplyLightSettings()
    {
        if (localLight == null)
            return;

        localLight.type = LightType.Point;
        localLight.color = lightColor;
        localLight.range = lightRange;
        localLight.shadows = shadowStrength > 0f ? LightShadows.Soft : LightShadows.None;
        localLight.shadowStrength = shadowStrength;
    }

    void UpdateLightIntensity()
    {
        CacheLight();
        if (localLight == null)
            return;

        float nightFactor = 1f - Mathf.Clamp01(ambientIntensity / 2f);
        float targetIntensity = Mathf.Lerp(dayIntensity, nightIntensity, nightFactor);
        float flickerOffset = Application.isPlaying && flicker
            ? Mathf.Sin((Time.time + randomOffset) * flickerSpeed) * flickerAmount
            : 0f;

        localLight.intensity = Mathf.Max(0f, targetIntensity + flickerOffset);
    }

    public void SetAmbientIntensity(float intensity)
    {
        ambientIntensity = Mathf.Max(0f, intensity);
        UpdateLightIntensity();
    }
}
