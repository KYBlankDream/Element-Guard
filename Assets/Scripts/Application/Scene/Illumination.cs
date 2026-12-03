using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Illumination : MonoBehaviour
{
    private static Illumination activeInstance;
    private static readonly List<LocalEmissiveLight> registeredLights = new List<LocalEmissiveLight>();

    Light sceneLight;      // 主太阳光（绑定天空盒，白天在天上，黑天沉到地平线以下让天空变黑）
    Light moonLight;       // 独立月光（不驱动天空盒，仅在夜晚从高空洒下柔和冷蓝月光）
    Transform sun;
    Transform moon;

    float morningLight = 0.55f;//日出/日落亮度
    float maxIntensity = 1.55f;//正午主光亮度
    float nightMoonIntensity = 0.28f;//夜晚月光亮度

    float currentAmbientFactor = 1f;// 0=纯夜, 2=正午（传递给 LocalEmissiveLight）

    public bool isStartScene;//是否是开始场景

    int nowHour = -1;

    private static readonly Color DayLightColor = new Color(1f, 0.96f, 0.88f);
    private static readonly Color SunsetLightColor = new Color(1f, 0.72f, 0.45f);
    private static readonly Color NightMoonColor = new Color(0.45f, 0.58f, 0.92f);

    private static readonly Color DayAmbientColor = new Color(0.55f, 0.57f, 0.62f);
    private static readonly Color SunsetAmbientColor = new Color(0.36f, 0.32f, 0.36f);
    private static readonly Color NightAmbientColor = new Color(0.16f, 0.20f, 0.30f);

    public static void RegisterLocalLight(LocalEmissiveLight light)
    {
        if (light == null)
            return;

        if (!registeredLights.Contains(light))
            registeredLights.Add(light);

        if (activeInstance != null)
            light.SetAmbientIntensity(activeInstance.currentAmbientFactor);
    }

    public static void UnregisterLocalLight(LocalEmissiveLight light)
    {
        if (light == null)
            return;

        registeredLights.Remove(light);
    }

    private void OnEnable()
    {
        activeInstance = this;
    }

    private void OnDisable()
    {
        if (activeInstance == this)
            activeInstance = null;
    }

    void Start()
    {
        sceneLight = GetComponentInChildren<Light>();
        if (sceneLight != null)
        {
            // -25° 倾角让光线从镜头侧斜照向场景正面，照亮史蒂夫、村民与正面建筑立面
            sceneLight.transform.localRotation = Quaternion.Euler(-25f, -90f, 0f);
            RenderSettings.sun = sceneLight;
        }
        EnsureMoonLight();

        LocalEmissiveLight[] existingLights = FindObjectsOfType<LocalEmissiveLight>(true);
        for (int i = 0; i < existingLights.Length; i++)
            RegisterLocalLight(existingLights[i]);

        sun = this.transform.Find("Sun");
        moon = this.transform.Find("Moon");

        if (isStartScene)
        {
            SetRotationByNowHour();
            return;
        }

        switch (GameMgr.Instance().dayOrNight)
        {
            case E_GameDayAndNight.Day:
                ApplyDayLighting(90f, 1f);
                SetSunMoonShowHide(true, false);
                break;

            case E_GameDayAndNight.DayAndNightCycle:
                ApplyLightingByGameTime(LevelMgr.Instance().GameTime);
                StartCoroutine(DelayRotate());
                break;

            case E_GameDayAndNight.Night:
                ApplyNightLighting(270f, 1f);
                SetSunMoonShowHide(false, true);
                break;
        }
    }

    private void EnsureMoonLight()
    {
        if (moonLight != null)
            return;

        GameObject moonObj = new GameObject("MoonDirectionalLight");
        moonObj.transform.SetParent(this.transform, false);
        // Moon 在 (-X, 0, 0)，本地朝 +X 并带 -25° 镜头侧倾角，夜晚照亮史蒂夫与正面轮廓
        moonObj.transform.localRotation = Quaternion.Euler(-25f, 90f, 0f);

        moonLight = moonObj.AddComponent<Light>();
        moonLight.type = LightType.Directional;
        moonLight.color = NightMoonColor;
        moonLight.intensity = 0f;
        moonLight.shadows = LightShadows.None;
    }

    /// <summary>
    /// 白天阶段：angle 在 [15, 165]，太阳在天空上方，天空盒保持蓝天
    /// </summary>
    private void ApplyDayLighting(float angle, float noonFactor)
    {
        float clampedAngle = Mathf.Clamp(angle, 15f, 165f);
        this.transform.rotation = Quaternion.AngleAxis(clampedAngle, Vector3.forward);

        if (sceneLight != null)
        {
            sceneLight.intensity = Mathf.Lerp(morningLight, maxIntensity, noonFactor);
            sceneLight.color = Color.Lerp(SunsetLightColor, DayLightColor, noonFactor);
        }
        if (moonLight != null)
            moonLight.intensity = 0f;

        RenderSettings.ambientLight = Color.Lerp(SunsetAmbientColor, DayAmbientColor, noonFactor);
        UpdateLocalLights(Mathf.Lerp(0.6f, 2f, noonFactor));
    }

    /// <summary>
    /// 夜晚阶段：angle 在 [195, 345]，SunLight 沉在地平线以下让天空盒真正变黑，由独立 MoonLight 提供柔和冷蓝月光
    /// </summary>
    private void ApplyNightLighting(float angle, float midnightFactor)
    {
        float clampedAngle = Mathf.Clamp(angle, 195f, 345f);
        this.transform.rotation = Quaternion.AngleAxis(clampedAngle, Vector3.forward);

        if (sceneLight != null)
            sceneLight.intensity = 0f;

        if (moonLight != null)
        {
            moonLight.color = NightMoonColor;
            moonLight.intensity = Mathf.Lerp(0.12f, nightMoonIntensity, midnightFactor);
        }

        RenderSettings.ambientLight = Color.Lerp(SunsetAmbientColor, NightAmbientColor, midnightFactor);
        UpdateLocalLights(Mathf.Lerp(0.5f, 0f, midnightFactor));
    }

    private void ApplyLightingByGameTime(float nowGameTime)
    {
        nowGameTime %= 24000f;

        // 日出 ~ 正午
        if (nowGameTime >= 22200 || nowGameTime < 6000)
        {
            float dayProgress = (nowGameTime >= 22200 ? nowGameTime - 22200 : nowGameTime + 24000 - 22200) / (6000f + 24000f - 22200f);
            float targetAngle = Mathf.Lerp(15f, 90f, dayProgress);
            ApplyDayLighting(targetAngle, dayProgress);
            SetSunMoonShowHide(true, false);
        }
        // 正午 ~ 日落
        else if (nowGameTime >= 6000 && nowGameTime < 13800)
        {
            float dayProgress = (nowGameTime - 6000f) / (13800f - 6000f);
            float targetAngle = Mathf.Lerp(90f, 165f, dayProgress);
            ApplyDayLighting(targetAngle, 1f - dayProgress);
            SetSunMoonShowHide(true, true);
        }
        // 夜晚
        else
        {
            float nightProgress = (nowGameTime - 13800f) / (22200f - 13800f);
            float targetAngle = Mathf.Lerp(195f, 345f, nightProgress);
            float midnightFactor = 1f - Mathf.Abs(nightProgress * 2f - 1f);
            ApplyNightLighting(targetAngle, midnightFactor);
            SetSunMoonShowHide(false, true);
        }
    }

    public void SetDay()
    {
        nowHour = 12;
        ApplyDayLighting(90f, 1f);
        SetSunMoonShowHide(true, false);
    }

    public void SetRotationByNowHour()
    {
        if (nowHour == DateTime.Now.Hour)
            return;

        nowHour = DateTime.Now.Hour;
        if (nowHour >= 6 && nowHour < 18)
        {
            float t = (nowHour - 6f) / 12f;
            float angle = Mathf.Lerp(20f, 160f, t);
            float noonFactor = 1f - Mathf.Abs(t * 2f - 1f);
            ApplyDayLighting(angle, noonFactor);
            SetSunMoonShowHide(true, false);
        }
        else
        {
            float nightHour = nowHour >= 18 ? (nowHour - 18f) : (nowHour + 6f);
            float t = nightHour / 12f;
            float angle = Mathf.Lerp(200f, 340f, t);
            float midnightFactor = 1f - Mathf.Abs(t * 2f - 1f);
            ApplyNightLighting(angle, midnightFactor);
            SetSunMoonShowHide(false, true);
        }
    }

    public void SetNight()
    {
        nowHour = 24;
        ApplyNightLighting(270f, 1f);
        SetSunMoonShowHide(false, true);
    }

    IEnumerator DelayRotate()
    {
        GamePanel panel = null;
        float nowGameTime = LevelMgr.Instance().GameTime;
        int timeStep = 5;
        while (true)
        {
            yield return new WaitForSeconds(0.25f);

            LevelMgr.Instance().ChangeGameTime(timeStep);
            nowGameTime = (nowGameTime + timeStep) % 24000f;

            if (panel == null)
                panel = UIMgr.Instance().GetPanel<GamePanel>("GamePanel");

            ApplyLightingByGameTime(nowGameTime);

            if (panel != null)
            {
                if ((nowGameTime >= 22200 || nowGameTime < 6000) && ((nowGameTime < 6000 && nowGameTime % 500 == 0) || (nowGameTime >= 22200 && nowGameTime % 225 == 0)))
                    panel.SetClockSprite();
                else if (nowGameTime >= 6000 && nowGameTime < 13800 && ((nowGameTime < 12000 && nowGameTime % 500 == 0) || (nowGameTime >= 12000 && nowGameTime % 225 == 0)))
                    panel.SetClockSprite();
                else if (nowGameTime >= 13800 && nowGameTime < 22200 && nowGameTime % 350 == 0)
                    panel.SetClockSprite();
            }
        }
    }

    void UpdateLocalLights(float ambientIntensity)
    {
        currentAmbientFactor = ambientIntensity;
        for (int i = registeredLights.Count - 1; i >= 0; i--)
        {
            if (registeredLights[i] == null)
            {
                registeredLights.RemoveAt(i);
                continue;
            }

            registeredLights[i].SetAmbientIntensity(ambientIntensity);
        }
    }

    void SetSunMoonShowHide(bool sunIsActive, bool moonIsActive)
    {
        if (sun != null && sunIsActive != sun.gameObject.activeSelf)
            sun.gameObject.SetActive(sunIsActive);
        if (moon != null && moonIsActive != moon.gameObject.activeSelf)
            moon.gameObject.SetActive(moonIsActive);
    }
}
