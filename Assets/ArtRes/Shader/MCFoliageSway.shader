Shader "Custom/MCFoliageSway"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _Cutoff ("Alpha Cutoff", Range(0,1)) = 0.5
        _WindSpeed ("Wind Speed", Float) = 1.9
        _WindStrength ("Wind Strength", Float) = 0.075
        _BaseSway ("Base Sway (Tall Grass Top)", Range(0,1)) = 0.0
    }

    SubShader
    {
        Tags { "Queue"="AlphaTest" "IgnoreProjector"="True" "RenderType"="TransparentCutout" }
        LOD 200
        Cull Off

        CGPROGRAM
        #pragma surface surf Lambert alphatest:_Cutoff vertex:vert addshadow
        #pragma target 3.0

        sampler2D _MainTex;
        fixed4 _Color;
        float _WindSpeed;
        float _WindStrength;
        float _BaseSway;

        struct Input
        {
            float2 uv_MainTex;
        };

        void vert(inout appdata_full v)
        {
            float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;

            // uv.y = 0 为根部（锚定在方块上），uv.y = 1 为顶部（随风微微弯曲）
            float h = saturate(v.texcoord.y);
            float bend = lerp(_BaseSway, 1.0, h * h);

            // 世界空间行进波，让草地与花丛呈现自然的微风吹拂层次感
            float phase = worldPos.x * 0.65 + worldPos.z * 0.45;
            float t = _Time.y * _WindSpeed;

            float gust = sin(t + phase) * 0.70 + sin(t * 1.85 + phase * 1.65) * 0.30;
            float crossWave = cos(t * 0.85 + phase * 0.90) * 0.55;

            float dx = gust * _WindStrength * bend;
            float dz = crossWave * _WindStrength * bend;

            worldPos.x += dx;
            worldPos.z += dz;
            worldPos.y -= (abs(dx) + abs(dz)) * 0.12;

            v.vertex = mul(unity_WorldToObject, float4(worldPos, 1.0));
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
            o.Albedo = c.rgb;
            o.Alpha = c.a;
        }
        ENDCG
    }

    FallBack "Transparent/Cutout/Diffuse"
}
