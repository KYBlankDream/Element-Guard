using UnityEngine;

public class Rain : SingleMono<Rain>
{
    private GameObject rainObj;

    private void Start()
    {
        EventEnterMgr.Instance().AddListener("水羁绊", Fun);
    }

    public void Fun()
    {
        if (rainObj != null)
            return;

        ResMgr.Instance().LoadResAsync<GameObject>(Consts.Res_Environment + "雨", (o) =>
        {
            if (o == null)
                return;

            rainObj = o;
            LevelInfo lI = LevelMgr.Instance().levelInfo;
            float width = lI != null ? lI.gridX : 40f;
            float depth = lI != null ? lI.gridZ : 25f;

            // 放置在地图正上方(y=11)，覆盖整个 3D 地图空间并自然落向地面(y=1.0)
            o.transform.position = new Vector3(width * 0.5f, 11f, depth * 0.5f);
            o.transform.rotation = Quaternion.identity;

            ConfigureRainParticles(o, width, depth);
            LoadGroundSplashParticles(o, width, depth);
        });
    }

    private static void ConfigureRainParticles(GameObject root, float width, float depth)
    {
        ParticleSystem ps = root.GetComponentInChildren<ParticleSystem>();
        if (ps == null)
            return;

        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.loop = true;
        main.prewarm = true;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startSpeed = 0f;
        // 从 y≈11 落到地面 y=1.0 以下（由地面深度缓冲自然裁剪，呈现真正落入地面的 3D 观感）
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.60f, 0.78f);
        // rain.png 为 MC 原版 64x256 (1:4) 半透明竖向雨幕贴图，配合透明混合材质保留全部雨丝
        main.startSize3D = true;
        main.startSizeX = new ParticleSystem.MinMaxCurve(2.6f, 3.5f);
        main.startSizeY = new ParticleSystem.MinMaxCurve(10.4f, 14.0f);
        main.startSizeZ = 1f;
        main.startColor = new Color(0.88f, 0.95f, 1f, 0.85f);
        main.maxParticles = 400;

        var emission = ps.emission;
        emission.rateOverTime = 200f;

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        // 关键修复：原预制体 ShapeModule.m_Rotation=(90,0,0)，导致 Y 和 Z 互换变成一道窄竖墙！
        shape.position = Vector3.zero;
        shape.rotation = Vector3.zero;
        shape.scale = new Vector3(width + 14f, 2.5f, depth + 14f);

        var velocity = ps.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        velocity.x = new ParticleSystem.MinMaxCurve(-0.5f, -0.1f);
        velocity.y = new ParticleSystem.MinMaxCurve(-18f, -14f);
        velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        if (renderer != null)
        {
            // VerticalBillboard 让 MC 竖向雨幕在 3D 空间内始终垂直下落并水平朝向相机（不侧翻、不糊屏）
            renderer.renderMode = ParticleSystemRenderMode.VerticalBillboard;
            ApplyUnlitAlphaMaterial(renderer);
        }

        ps.Play();
    }

    /// <summary>
    /// 使用项目自带的 MC 落地水花素材 (Resources/Effect/雨落地.prefab) 在全图地面播放溅水动画
    /// </summary>
    private static void LoadGroundSplashParticles(GameObject root, float width, float depth)
    {
        ResMgr.Instance().LoadResAsync<GameObject>("Effect/雨落地", (splashObj) =>
        {
            if (splashObj == null)
                return;

            if (root == null)
            {
                Destroy(splashObj);
                return;
            }

            splashObj.name = "RainGroundSplash";
            splashObj.transform.SetParent(root.transform, false);
            // splash_0~3.png 的水花像素集中在 8x8 贴图底部 25%，按 0.55~0.75 尺寸将中心放在 y=1.30，水花刚好贴在 y=1.0 地面上
            splashObj.transform.position = new Vector3(width * 0.5f, 1.30f, depth * 0.5f);
            splashObj.transform.rotation = Quaternion.identity;

            ParticleSystem ps = splashObj.GetComponentInChildren<ParticleSystem>();
            if (ps == null)
                return;

            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.duration = 5f;
            main.loop = true;
            main.prewarm = true;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.22f, 0.36f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.12f);
            main.startSize3D = false;
            main.startSize = new ParticleSystem.MinMaxCurve(0.55f, 0.75f);
            main.startRotation = 0f;
            main.startColor = new Color(0.85f, 0.94f, 1f, 0.85f);
            main.gravityModifier = 0f;
            main.maxParticles = 450;

            var emission = ps.emission;
            emission.rateOverTime = 260f;
            emission.SetBursts(new ParticleSystem.Burst[0]);

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.position = Vector3.zero;
            shape.rotation = Vector3.zero;
            shape.scale = new Vector3(width + 4f, 0.04f, depth + 4f);

            var uv = ps.textureSheetAnimation;
            if (uv.enabled)
            {
                uv.timeMode = ParticleSystemAnimationTimeMode.Lifetime;
                uv.cycleCount = 1;
            }

            var psRenderer = ps.GetComponent<ParticleSystemRenderer>();
            if (psRenderer != null)
            {
                psRenderer.renderMode = ParticleSystemRenderMode.Billboard;
                psRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                psRenderer.receiveShadows = false;
                ApplyUnlitAlphaMaterial(psRenderer);
            }

            ps.Play();
        });
    }

    /// <summary>
    /// 原材质使用 Cutout(_Cutoff=0.5)+光照着色，会把 MC rain.png 80% 的半透明雨丝裁剪掉且水花发暗；
    /// 改为 Sprites/Default 无光照透明混合，完整保留原贴图半透明层次和清晰像素感
    /// </summary>
    private static void ApplyUnlitAlphaMaterial(ParticleSystemRenderer psRenderer)
    {
        if (psRenderer == null || psRenderer.sharedMaterial == null)
            return;

        Shader unlitShader = Shader.Find("Sprites/Default");
        if (unlitShader == null)
            return;

        Material mat = new Material(unlitShader);
        if (psRenderer.sharedMaterial.HasProperty("_MainTex"))
        {
            mat.mainTexture = psRenderer.sharedMaterial.mainTexture;
        }
        psRenderer.material = mat;
    }

    private void OnDestroy()
    {
        EventEnterMgr.Instance().RemoveListener("水羁绊", Fun);
    }
}