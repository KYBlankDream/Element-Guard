using UnityEngine;

public class Snow : SingleMono<Snow>
{
    private GameObject snowObj;

    void Start()
    {
        EventEnterMgr.Instance().AddListener("雪羁绊", Fun);
    }

    public void Fun()
    {
        if (snowObj != null)
            return;

        ResMgr.Instance().LoadResAsync<GameObject>(Consts.Res_Environment + "雪", (o) =>
        {
            if (o == null)
                return;

            snowObj = o;
            LevelInfo lI = LevelMgr.Instance().levelInfo;
            float width = lI != null ? lI.gridX : 40f;
            float depth = lI != null ? lI.gridZ : 25f;

            // 放置在地图正上方(y=11)，呈现覆盖全图的真实 3D 场景飘雪
            o.transform.position = new Vector3(width * 0.5f, 11f, depth * 0.5f);
            o.transform.rotation = Quaternion.identity;

            ConfigureSnowParticles(o, width, depth);
        });
    }

    private static void ConfigureSnowParticles(GameObject root, float width, float depth)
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
        // 从 y≈11 以 ~3 格/秒缓缓落到地面 y=1.0 以下约需 3.5 秒
        main.startLifetime = new ParticleSystem.MinMaxCurve(3.2f, 4.0f);
        // snow.png 为 MC 原版 64x256 (1:4) 竖向雪幕贴图，配合无光照透明材质与 Point 过滤呈现清晰像素雪花
        main.startSize3D = true;
        main.startSizeX = new ParticleSystem.MinMaxCurve(2.6f, 3.6f);
        main.startSizeY = new ParticleSystem.MinMaxCurve(10.4f, 14.4f);
        main.startSizeZ = 1f;
        main.startColor = new Color(0.95f, 0.98f, 1f, 0.92f);
        main.maxParticles = 320;

        var emission = ps.emission;
        emission.rateOverTime = 65f;

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        // 关键修复：原预制体 ShapeModule.m_Rotation=(90,0,0)，清零后才能平铺覆盖整个地图！
        shape.position = Vector3.zero;
        shape.rotation = Vector3.zero;
        shape.scale = new Vector3(width + 14f, 2.5f, depth + 14f);

        var velocity = ps.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        velocity.x = new ParticleSystem.MinMaxCurve(-1.0f, 1.0f);
        velocity.y = new ParticleSystem.MinMaxCurve(-3.6f, -2.6f);
        velocity.z = new ParticleSystem.MinMaxCurve(-0.6f, 0.6f);

        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.5f;
        noise.frequency = 0.45f;

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        if (renderer != null)
        {
            renderer.renderMode = ParticleSystemRenderMode.VerticalBillboard;
            Shader unlitShader = Shader.Find("Sprites/Default");
            if (unlitShader != null && renderer.sharedMaterial != null)
            {
                Material mat = new Material(unlitShader);
                if (renderer.sharedMaterial.HasProperty("_MainTex"))
                    mat.mainTexture = renderer.sharedMaterial.mainTexture;
                renderer.material = mat;
            }
        }

        ps.Play();
    }

    private void OnDestroy()
    {
        EventEnterMgr.Instance().RemoveListener("雪羁绊", Fun);
    }
}