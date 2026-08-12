Shader "Custom/TopOutline"
{
    Properties
    {
        _MainTex("Texture", 2D) = "white" {}  // 方块原始贴图
        _Color("Color", Color) = (1,1,1,1)    // 方块颜色
        _OutlineColor("Outline Color", Color) = (1, 1, 1, 1)  // 轮廓颜色
        _OutlineWidth("Outline Width", Range(0, 0.5)) = 0.1  // 轮廓宽度
    }

        SubShader
        {
            Tags { "Queue" = "Overlay" "RenderType" = "Transparent" }
            LOD 200

            Pass
            {
                Cull Off
                ZWrite On
                ZTest LEqual
                Blend SrcAlpha OneMinusSrcAlpha

                CGPROGRAM
                #pragma vertex vert
                #pragma fragment frag
                #include "UnityCG.cginc"

                struct appdata
                {
                    float4 vertex : POSITION;
                    float3 normal : NORMAL;
                    float2 uv : TEXCOORD0;
                };

                struct v2f
                {
                    float4 pos : SV_POSITION;
                    float2 uv : TEXCOORD0;
                    float3 normal : NORMAL;
                };

                sampler2D _MainTex;
                float4 _Color;
                float4 _OutlineColor;
                float _OutlineWidth;

                v2f vert(appdata v)
                {
                    v2f o;
                    o.uv = v.uv;
                    o.normal = UnityObjectToWorldNormal(v.normal);
                    o.pos = UnityObjectToClipPos(v.vertex);
                    return o;
                }

                fixed4 frag(v2f i) : SV_Target
                {
                    fixed4 texColor = tex2D(_MainTex, i.uv) * _Color;

                // 只作用于顶部的面
                if (i.normal.y > 0.9)
                {
                    // 计算 UV 坐标是否接近边缘
                    float edgeX = step(i.uv.x, _OutlineWidth) + step(1.0 - _OutlineWidth, i.uv.x);
                    float edgeY = step(i.uv.y, _OutlineWidth) + step(1.0 - _OutlineWidth, i.uv.y);

                    float isEdge = edgeX + edgeY;
                    isEdge = clamp(isEdge, 0.0, 1.0); // 限制值在 0~1 之间

                    // 插值：边缘部分变成描边色，中间保持原贴图
                    texColor.rgb = lerp(texColor.rgb, _OutlineColor.rgb, isEdge);
                }

                return texColor;
            }
            ENDCG
        }
        }
            FallBack "Diffuse"
}
