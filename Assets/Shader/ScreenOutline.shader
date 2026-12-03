Shader "Hidden/ScreenOutline"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _OutlineMaskTex ("Mask Texture", 2D) = "black" {}
        _OutlineColor ("Outline Color", Color) = (1, 1, 1, 1)
        _OutlineWidth ("Outline Width (Pixels)", Float) = 3.0
    }

    SubShader
    {
        // Pass 0: 将目标物体的所有 Renderer 绘制成纯白剪影 Mask
        Pass
        {
            Name "MASK"
            Cull Off
            ZWrite Off
            ZTest Always

            CGPROGRAM
            #pragma vertex vertMask
            #pragma fragment fragMask
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
            };

            v2f vertMask(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                return o;
            }

            fixed4 fragMask(v2f i) : SV_Target
            {
                return fixed4(1, 1, 1, 1);
            }
            ENDCG
        }

        // Pass 1: 屏幕空间 8 方向边缘扩张，扣掉内部剪影，叠加平滑 360° 外轮廓
        Pass
        {
            Name "COMPOSITE"
            Cull Off
            ZWrite Off
            ZTest Always

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            sampler2D _OutlineMaskTex;
            float4 _OutlineMaskTex_TexelSize;
            fixed4 _OutlineColor;
            float _OutlineWidth;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 sceneCol = tex2D(_MainTex, i.uv);
                float center = tex2D(_OutlineMaskTex, i.uv).r;

                // 剪影内部保持原画面 100% 不变，绝不发黑也不影响受击闪红
                if (center > 0.5)
                    return sceneCol;

                float2 stepUV = _OutlineMaskTex_TexelSize.xy * _OutlineWidth;
                float2 diagUV = stepUV * 0.7071;

                float m = 0;
                m = max(m, tex2D(_OutlineMaskTex, i.uv + float2( stepUV.x, 0)).r);
                m = max(m, tex2D(_OutlineMaskTex, i.uv + float2(-stepUV.x, 0)).r);
                m = max(m, tex2D(_OutlineMaskTex, i.uv + float2(0,  stepUV.y)).r);
                m = max(m, tex2D(_OutlineMaskTex, i.uv + float2(0, -stepUV.y)).r);
                m = max(m, tex2D(_OutlineMaskTex, i.uv + float2( diagUV.x,  diagUV.y)).r);
                m = max(m, tex2D(_OutlineMaskTex, i.uv + float2(-diagUV.x,  diagUV.y)).r);
                m = max(m, tex2D(_OutlineMaskTex, i.uv + float2( diagUV.x, -diagUV.y)).r);
                m = max(m, tex2D(_OutlineMaskTex, i.uv + float2(-diagUV.x, -diagUV.y)).r);

                // 中间再采样一圈防止大宽度出现断层
                float2 halfStep = stepUV * 0.5;
                m = max(m, tex2D(_OutlineMaskTex, i.uv + float2( halfStep.x, 0)).r);
                m = max(m, tex2D(_OutlineMaskTex, i.uv + float2(-halfStep.x, 0)).r);
                m = max(m, tex2D(_OutlineMaskTex, i.uv + float2(0,  halfStep.y)).r);
                m = max(m, tex2D(_OutlineMaskTex, i.uv + float2(0, -halfStep.y)).r);

                return lerp(sceneCol, _OutlineColor, saturate(m * _OutlineColor.a));
            }
            ENDCG
        }
    }
}
