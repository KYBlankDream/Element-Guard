using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// MC 场景氛围自动增强管理器：
/// 1. 自动为场景及动态生成的 MC 光源方块（火把、火焰、火炬树桩、末地传送门、南瓜灯/灯笼/荧石等）
///    挂载并配置 LocalEmissiveLight（随昼夜自动调节亮度 + 火焰摇曳 + 材质微弱自发光）；
/// 2. 自动为场景中的草、花、农作物、藤蔓、竹叶等植物材质切换为 Custom/MCFoliageSway 顶点风吹摆动着色器，
///    呈现根部锚定、顶部随风微微摆动的 MC 风格动态效果。
/// </summary>
public class MCAtmosphereMgr : MonoBehaviour
{
    private static MCAtmosphereMgr instance;
    private static Shader foliageSwayShader;
    private static readonly Dictionary<Material, Material> upgradedFoliageMats = new Dictionary<Material, Material>();

    private static readonly string[] FoliageKeywords =
    {
        "低草", "高草", "蒲公英", "虞美人", "兰花", "滨菊", "矢车菊", "绒球葱", "铃兰",
        "凋零玫瑰", "向日葵", "郁金香", "小麦生长", "胡萝卜生长", "马铃薯生长",
        "南瓜西瓜茎", "藤蔓", "缠怨藤", "竹子多叶子", "竹子少叶子"
    };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (instance != null)
            return;

        GameObject go = new GameObject("[MCAtmosphereMgr]");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<MCAtmosphereMgr>();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
        ApplyToActiveScene();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (instance == this)
            instance = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyToActiveScene();
    }

    /// <summary>
    /// 扫描当前活动场景的全部对象，补齐 MC 光源与植被微风摆动效果。
    /// </summary>
    public static void ApplyToActiveScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid())
            return;

        GameObject[] roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            ApplyToHierarchy(roots[i]);
        }
    }

    /// <summary>
    /// 对指定对象及其子节点应用 MC 光源与植被摆动效果（也供动态加载关卡/装饰物时调用）。
    /// </summary>
    public static void ApplyToHierarchy(GameObject root)
    {
        if (root == null)
            return;

        if (foliageSwayShader == null)
            foliageSwayShader = Shader.Find("Custom/MCFoliageSway");

        Transform[] transforms = root.GetComponentsInChildren<Transform>(true);
        for (int i = 0; i < transforms.Length; i++)
        {
            Transform tr = transforms[i];
            if (tr == null)
                continue;

            TrySetupMCBlockLight(tr.gameObject);
            TrySetupFoliageSway(tr.gameObject);
        }
    }

    private static void TrySetupMCBlockLight(GameObject go)
    {
        string n = go.name;
        if (string.IsNullOrEmpty(n))
            return;

        // 跳过已经是子光源节点的对象
        if (n == "_EmissiveLightPoint")
            return;

        // 已有 LocalEmissiveLight 或父节点已有（如信标、岩浆、传送门动态效果）则不重复挂
        if (go.GetComponent<LocalEmissiveLight>() != null)
            return;
        if (go.transform.parent != null && go.transform.parent.GetComponent<LocalEmissiveLight>() != null)
            return;

        if (n.Contains("火把"))
        {
            AttachEmissiveLight(go,
                color: new Color(1f, 0.72f, 0.32f),
                dayIntensity: 0.25f,
                nightIntensity: 2.0f,
                range: 7.5f,
                offset: new Vector3(0f, 0.75f, 0f),
                flicker: true,
                flickerAmp: 0.14f,
                flickerSpeed: 5.5f,
                emissionColor: new Color(0.85f, 0.55f, 0.20f));
        }
        else if (n.Contains("火炬树桩") || n.StartsWith("火焰"))
        {
            // 排除技能特效"火焰区域"与UI材质
            if (n.Contains("区域") || n.Contains("范围"))
                return;

            AttachEmissiveLight(go,
                color: new Color(1f, 0.58f, 0.20f),
                dayIntensity: 0.35f,
                nightIntensity: 2.3f,
                range: 8.5f,
                offset: new Vector3(0f, 0.75f, 0f),
                flicker: true,
                flickerAmp: 0.20f,
                flickerSpeed: 7.0f,
                emissionColor: new Color(0.90f, 0.45f, 0.12f));
        }
        else if (n.Contains("末地传送门"))
        {
            AttachEmissiveLight(go,
                color: new Color(0.22f, 0.88f, 0.72f),
                dayIntensity: 0.30f,
                nightIntensity: 2.2f,
                range: 7.5f,
                offset: new Vector3(0f, 0.70f, 0f),
                flicker: true,
                flickerAmp: 0.08f,
                flickerSpeed: 2.2f,
                emissionColor: new Color(0.15f, 0.55f, 0.45f));
        }
        else if (n.Contains("南瓜头") || n.Contains("南瓜灯") || n.Contains("荧石") || n.Contains("灯笼") || n.Contains("菌光") || n.Contains("红石灯") || n.Contains("篝火"))
        {
            AttachEmissiveLight(go,
                color: new Color(1f, 0.78f, 0.42f),
                dayIntensity: 0.25f,
                nightIntensity: 2.1f,
                range: 8.0f,
                offset: new Vector3(0f, 0.65f, 0f),
                flicker: n.Contains("灯笼") || n.Contains("篝火"),
                flickerAmp: 0.10f,
                flickerSpeed: 4.5f,
                emissionColor: new Color(0.70f, 0.50f, 0.22f));
        }
        else if (n.Contains("海晶灯"))
        {
            AttachEmissiveLight(go,
                color: new Color(0.72f, 0.95f, 1f),
                dayIntensity: 0.25f,
                nightIntensity: 2.2f,
                range: 8.5f,
                offset: new Vector3(0f, 0.65f, 0f),
                flicker: false,
                flickerAmp: 0f,
                flickerSpeed: 0f,
                emissionColor: new Color(0.45f, 0.75f, 0.85f));
        }
    }

    private static void AttachEmissiveLight(
        GameObject go,
        Color color,
        float dayIntensity,
        float nightIntensity,
        float range,
        Vector3 offset,
        bool flicker,
        float flickerAmp,
        float flickerSpeed,
        Color emissionColor)
    {
        LocalEmissiveLight lel = go.AddComponent<LocalEmissiveLight>();
        lel.lightColor = color;
        lel.dayIntensity = dayIntensity;
        lel.nightIntensity = nightIntensity;
        lel.lightRange = range;
        lel.lightOffset = offset;
        lel.flicker = flicker;
        lel.flickerAmount = flickerAmp;
        lel.flickerSpeed = flickerSpeed;
        lel.RefreshSettings();

        // 给方块自身贴图加轻微自发光，夜晚依然能看清火焰/灯体纹理
        Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer r = renderers[i];
            if (r == null || r is ParticleSystemRenderer)
                continue;

            Material[] mats = r.materials;
            for (int m = 0; m < mats.Length; m++)
            {
                Material mat = mats[m];
                if (mat == null || !mat.HasProperty("_EmissionColor"))
                    continue;

                if (mat.HasProperty("_MainTex") && mat.HasProperty("_EmissionMap"))
                    mat.SetTexture("_EmissionMap", mat.GetTexture("_MainTex"));
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emissionColor);
            }
        }
    }

    private static void TrySetupFoliageSway(GameObject go)
    {
        if (foliageSwayShader == null)
            return;

        Renderer r = go.GetComponent<Renderer>();
        if (r == null || r is ParticleSystemRenderer)
            return;

        Material[] sharedMats = r.sharedMaterials;
        if (sharedMats == null || sharedMats.Length == 0)
            return;

        bool anyChanged = false;
        Material[] updated = new Material[sharedMats.Length];

        for (int i = 0; i < sharedMats.Length; i++)
        {
            Material mat = sharedMats[i];
            updated[i] = mat;
            if (mat == null || mat.shader == foliageSwayShader)
                continue;

            if (!IsFoliageMaterial(mat.name, go.name))
                continue;

            if (!upgradedFoliageMats.TryGetValue(mat, out Material swayMat) || swayMat == null)
            {
                swayMat = CreateSwayMaterialFrom(mat);
                upgradedFoliageMats[mat] = swayMat;
            }

            updated[i] = swayMat;
            anyChanged = true;
        }

        if (anyChanged)
            r.sharedMaterials = updated;
    }

    private static bool IsFoliageMaterial(string matName, string objName)
    {
        string checkName = string.IsNullOrEmpty(matName) ? objName : matName;
        if (string.IsNullOrEmpty(checkName))
            return false;

        // 明确排除地面草方块与实心方块
        if (checkName.Contains("草方块") || checkName.Contains("泥土") || checkName.Contains("大嘴花") || checkName.Contains("尸毒花"))
            return false;

        for (int i = 0; i < FoliageKeywords.Length; i++)
        {
            if (checkName.Contains(FoliageKeywords[i]))
                return true;
        }
        return false;
    }

    private static Material CreateSwayMaterialFrom(Material src)
    {
        Material dst = new Material(foliageSwayShader);
        dst.name = src.name + "_MCFoliageSway";

        if (src.HasProperty("_MainTex"))
            dst.SetTexture("_MainTex", src.GetTexture("_MainTex"));
        if (src.HasProperty("_Color"))
            dst.SetColor("_Color", src.GetColor("_Color"));
        if (src.HasProperty("_Cutoff"))
            dst.SetFloat("_Cutoff", src.GetFloat("_Cutoff"));
        else
            dst.SetFloat("_Cutoff", 0.5f);

        // 针对高草上半截(高草头)和不同植物微调摆动幅度，保持 MC 自然微风感
        bool isTallTop = src.name.Contains("高草头") || src.name.Contains("向日葵");
        bool isCrop = src.name.Contains("小麦") || src.name.Contains("胡萝卜") || src.name.Contains("马铃薯");

        dst.SetFloat("_WindSpeed", isCrop ? 1.6f : 1.9f);
        dst.SetFloat("_WindStrength", isTallTop ? 0.085f : (isCrop ? 0.055f : 0.072f));
        dst.SetFloat("_BaseSway", isTallTop ? 0.30f : 0.0f);

        return dst;
    }
}
