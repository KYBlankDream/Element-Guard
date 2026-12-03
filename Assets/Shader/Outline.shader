Shader "Unlit/Outline"
{
    Properties
    {
        _Color("Color", Color) = (1,1,1,1)
        _MainTex("Texture", 2D) = "white" {}
        _Glossiness("Smoothness", Range(0,1)) = 0.5
        _Metallic("Metallic", Range(0,1)) = 0.0

        _OutlineColor("Line Color", Color) = (1, 1, 1, 1)
        _OutlineWidth("Line Width (Pixels)", Float) = 3.5
        _UseSmoothNormal("Use Smooth Normal", Float) = 0

        _Mode("Rendering Mode", Float) = 0 // 0: Opaque, 1: Cutout, 2: Transparent, 3: Fade
        _Cutoff("Alpha Cutoff", Range(0, 1)) = 0.5
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }
        LOD 200

        // 本体渲染：正常光照贴图，同时写入 Stencil = 1 防止描边覆盖内部
        Stencil
        {
            Ref 1
            Comp Always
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
                o.Albedo = c.rgb;
                o.Alpha = 1;
            }
            else if (_Mode == 2 || _Mode == 3) // Fade / Transparent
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

        // 屏幕空间等像素宽度 Unlit 描边 Pass
        // 1. Stencil != 1 保证绝不覆盖本体内部
        // 2. ZTest Always 配合 Stencil != 1 消除硬边方块单侧被地面/自身背面深度裁切的问题
        Pass
        {
            Name "OUTLINE"
            Tags { "LightMode" = "Always" }
            Cull Off
            ZWrite Off
            ZTest LEqual
            Offset -10, -10

            Stencil
            {
                Ref 1
                Comp NotEqual
                Pass Keep
            }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 tangent : TANGENT;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
            };

            fixed4 _OutlineColor;
            float _OutlineWidth;
            float _UseSmoothNormal;

            v2f vert(appdata v)
            {
                v2f o;
                float3 extrudeDir;

                if (_UseSmoothNormal > 0.5 && length(v.tangent.xyz) > 0.1)
                {
                    float3 t = normalize(v.tangent.xyz);
                    float3 n = normalize(v.normal);
                    float3 b = cross(n, t) * v.tangent.w;
                    float3x3 TBN_Line = float3x3(t, b, n);
                    extrudeDir = normalize(mul((v.color.xyz * 2.0 - 1.0), TBN_Line));
                }
                else
                {
                    // 硬边方块/体素模型：把面法线与顶点相对中心的外扩方向混合，闭合四角缝隙，不随摄像机角度单侧偏移
                    float3 n = normalize(v.normal);
                    float3 radial = length(v.vertex.xyz) > 0.0001 ? normalize(v.vertex.xyz) : n;
                    extrudeDir = normalize(n + radial * 0.65);
                }

                float4 clipPos = UnityObjectToClipPos(v.vertex);
                float3 viewNormal = mul((float3x3)UNITY_MATRIX_IT_MV, extrudeDir);
                float2 clipNormal = TransformViewToProjection(viewNormal.xy);
                float cnLen = length(clipNormal);
                if (cnLen > 0.0001)
                {
                    clipNormal /= cnLen;
                    clipPos.xy += clipNormal * (_OutlineWidth * 2.0 / _ScreenParams.xy) * clipPos.w;
                }

                o.pos = clipPos;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                return _OutlineColor;
            }
            ENDCG
        }
    }

    FallBack "Diffuse"
}
