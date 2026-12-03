Shader "Custom/EnergyShield"
{
    Properties
    {
        _Color ("Shield Color", Color) = (0.3, 0.88, 1.0, 1.0)
        _RimPower ("Rim Power", Range(0.5, 6.0)) = 2.2
        _RimIntensity ("Rim Intensity", Range(0.5, 4.0)) = 2.0
        _BaseAlpha ("Center Alpha", Range(0.0, 0.5)) = 0.08
        _ScanSpeed ("Scan Speed", Float) = 1.8
        _ScanDensity ("Scan Density", Float) = 8.0
        _HitFlash ("Hit Flash", Range(0.0, 1.0)) = 0.0
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        LOD 100

        Pass
        {
            Cull Back
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                float3 localPos : TEXCOORD2;
            };

            fixed4 _Color;
            float _RimPower;
            float _RimIntensity;
            float _BaseAlpha;
            float _ScanSpeed;
            float _ScanDensity;
            float _HitFlash;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.localPos = v.vertex.xyz;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 viewDir = normalize(_WorldSpaceCameraPos - i.worldPos);
                float3 normal = normalize(i.worldNormal);

                // 菲涅尔边缘发光：中心通透、边缘高亮
                float ndotv = saturate(abs(dot(normal, viewDir)));
                float fresnel = pow(1.0 - ndotv, _RimPower);

                // 柔和上下流动的能量扫描波纹
                float scanWave = sin(i.localPos.y * _ScanDensity - _Time.y * _ScanSpeed) * 0.5 + 0.5;
                scanWave = pow(scanWave, 4.0) * 0.25;

                // 轻微呼吸脉动
                float pulse = 0.9 + 0.1 * sin(_Time.y * 3.5);

                float alpha = saturate(_BaseAlpha + fresnel * 0.78 + scanWave + _HitFlash * 0.45);
                fixed3 baseCol = _Color.rgb * (0.85 + fresnel * _RimIntensity + scanWave) * pulse;
                fixed3 finalCol = lerp(baseCol, fixed3(1.0, 1.0, 1.0), _HitFlash * 0.75);

                return fixed4(finalCol, alpha * _Color.a);
            }
            ENDCG
        }
    }
}
