using UnityEngine;

/// <summary>
/// 3D 能量护盾视觉控制器：自动替换材质为菲涅尔能量罩，支持开启弹出、缓慢旋转与受击闪白反馈
/// </summary>
public class ShieldVisualEffect : MonoBehaviour
{
    private Renderer[] renderers;
    private Material shieldMat;
    private Vector3 originalScale;
    private float hitFlash;
    private float popTimer;
    private bool initialized;

    private static readonly int HitFlashId = Shader.PropertyToID("_HitFlash");

    public void Init()
    {
        if (initialized)
            return;
        initialized = true;

        originalScale = transform.localScale;
        renderers = GetComponentsInChildren<Renderer>(true);

        Shader shader = Shader.Find("Custom/EnergyShield");
        if (shader == null || renderers == null || renderers.Length == 0)
            return;

        shieldMat = new Material(shader);
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null)
                continue;
            renderers[i].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderers[i].receiveShadows = false;
            Material[] mats = new Material[renderers[i].sharedMaterials.Length];
            for (int m = 0; m < mats.Length; m++)
                mats[m] = shieldMat;
            renderers[i].sharedMaterials = mats;
        }
    }

    public void OnShieldGain()
    {
        Init();
        popTimer = 0.2f;
        hitFlash = 0.5f;
    }

    public void OnShieldHit()
    {
        Init();
        hitFlash = 1.0f;
    }

    private void Update()
    {
        if (!initialized || shieldMat == null)
            return;

        // 缓慢自转增加能量流动感
        transform.Rotate(Vector3.up, 35f * Time.deltaTime, Space.Self);

        // 护盾开启时的柔和弹性放大
        if (popTimer > 0f)
        {
            popTimer = Mathf.Max(0f, popTimer - Time.deltaTime);
            float t = 1f - (popTimer / 0.2f);
            float scaleMul = Mathf.Lerp(0.75f, 1f, t);
            transform.localScale = originalScale * scaleMul;
        }
        else
        {
            transform.localScale = originalScale;
        }

        // 受击闪白衰减
        if (hitFlash > 0f)
        {
            hitFlash = Mathf.Max(0f, hitFlash - Time.deltaTime * 5f);
            shieldMat.SetFloat(HitFlashId, hitFlash);
        }
    }

    private void OnDestroy()
    {
        if (shieldMat != null)
            Destroy(shieldMat);
    }
}
