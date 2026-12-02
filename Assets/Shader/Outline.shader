Shader "Unlit/Outline"
{
    Properties
    {
        _Color("Color", Color) = (1,1,1,1)
        _MainTex("Texture", 2D) = "white" {}
        _Glossiness("Smoothness", Range(0,1)) = 0.5
        _Metallic("Metallic", Range(0,1)) = 0.0

        _OutlineColor("Line Color", Color) = (0, 1, 0, 1)
        _OutlineWidth("Line Width", Float) = 1

        _Mode("Rendering Mode", Float) = 0 // 0: Opaque, 1: Cutout, 2: Transparent, 3: Fade
        _Cutoff("Alpha Cutoff", Range(0, 1)) = 0.5
    }
        SubShader
        {
            Tags { "RenderType" = "Opaque" }
            LOD 200
            Stencil
            {
                Ref 1
                Comp GEqual // 当缓冲区中的值大于或等于 Ref 值时通过
                Pass Replace
            }
            CGPROGRAM
            #pragma surface surf Standard fullforwardshadows addshadow

            struct Input
            {
                float2 uv_MainTex;
            };

            sampler2D _MainTex;
            float4 _Color;
            float _Glossiness, _Metallic;
            float _Cutoff;
            float _Mode;

            UNITY_INSTANCING_BUFFER_START(Props)
            UNITY_INSTANCING_BUFFER_END(Props)

            void surf(Input IN, inout SurfaceOutputStandard o)
            {
                fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;

                if (_Mode == 1) // Cutout
                {
                    clip(c.a - _Cutoff);
                }
                else if (_Mode == 3) // Fade
                {
                    o.Albedo = c.rgb;
                    o.Alpha = c.a; // Keep alpha for fading
                }
                else if (_Mode == 2) // Transparent
                {
                    o.Albedo = c.rgb;
                    o.Alpha = c.a;
                }
                else // Opaque
                {
                    o.Albedo = c.rgb;
                    o.Alpha = 1;
                }

                o.Metallic = _Metallic;
                o.Smoothness = _Glossiness;
            }
            ENDCG

                //outline pass
                Tags { "Queue" = "Transparent+10" }
                Cull Off
                Stencil
                {
                    Ref 0
                    Comp Equal
                    Pass Keep
                }
                CGPROGRAM
                #pragma surface surf Standard fullforwardshadows vertex:vert 

                struct Input
                {
                    float2 uv_MainTex;
                };

                float4 _OutlineColor;
                float _OutlineWidth;

                UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_INSTANCING_BUFFER_END(Props)

                void vert(inout appdata_full v)
                {
                    float3 t = v.tangent.xyz;
                    float3 n = v.normal;
                    float3 b = cross(n, t) * v.tangent.w;
                    float3x3 TBN_Line = float3x3(t, b, n);//tangent to obj

                    float3 dir = mul((v.color.xyz * 2 - 1), TBN_Line);

                    v.vertex.xyz += dir * _OutlineWidth * 0.1;
                }

                void surf(Input IN, inout SurfaceOutputStandard o)
                {
                    o.Albedo = 0;
                    o.Metallic = 0;
                    o.Smoothness = 0;
                    o.Alpha = 1;
                    o.Emission = _OutlineColor;
                }
                ENDCG
        }
            FallBack "Diffuse"
}
