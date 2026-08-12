Shader "Custom/GlowingFragmentEdge"
{
    Properties
    {
        _Color("Main Color", Color) = (1, 1, 0, 1)          // 主要显示颜色
        _Radius("Radius", Range(0,50)) = 5               // 整体缩放半径
        _Background("Background", Color) = (0, 0, 0, 0)     // 间隔透明区域颜色
        _InnerRadius("Inner Radius", Range(0, 0.9)) = 0.7 // 内圆半径比例
        _OuterRadius("Outer Radius", Range(0.1, 1)) = 1.0 // 外圆半径比例
        _SegmentCount("Segment Count", Int) = 12         // 总分段数
        _VisibleRatio("Visible Ratio", Range(0, 1)) = 0.5 // 可见部分比例
        _EdgeSmooth("Edge Smooth", Range(0, 0.1)) = 0.02 // 边缘平滑度
        _RotationSpeed("Rotation Speed", Float) = 1      // 旋转速度
    }

    SubShader
    {
        Tags 
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
        }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f {
                float2 uv : TEXCOORD0;
                float4 pos : SV_POSITION;
            };

            // 属性变量
            fixed4 _Color, _Background;
            float _Radius, _InnerRadius, _OuterRadius;
            int _SegmentCount;
            float _VisibleRatio, _EdgeSmooth, _RotationSpeed;

            v2f vert(appdata v) {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv * 2 - 1; // 转换为中心坐标系[-1,1]
                return o;
            }

            fixed4 frag(v2f i) : SV_Target 
            {
                // 极坐标计算
                float radius = length(i.uv);
                float angle = atan2(i.uv.y, i.uv.x) + _Time.y * _RotationSpeed;
                // 计算当前所在分段
                float segmentAngle = 2 * UNITY_PI / _SegmentCount;
                float currentSegment = floor((angle + UNITY_PI) / segmentAngle);

                // 间隔显示逻辑：偶数段显示颜色，奇数段透明
                float isVisible = fmod(currentSegment, 2) < 0.5 ? 1 : 0;

                // 半径过渡效果
                float radiusMask = smoothstep(
                    _InnerRadius - _EdgeSmooth,
                    _InnerRadius + _EdgeSmooth,
                    radius
                ) * (1 - smoothstep(
                    _OuterRadius - _EdgeSmooth,
                    _OuterRadius + _EdgeSmooth,
                    radius
                ));

                // 角度过渡效果
                float angleProgress = frac((angle + UNITY_PI) / segmentAngle);
                float angleMask = smoothstep(
                    0,
                    _VisibleRatio,
                    angleProgress
                ) * (1 - smoothstep(
                    _VisibleRatio,
                    _VisibleRatio + _EdgeSmooth,
                    angleProgress
                ));

                // 合成效果
                float finalAlpha = isVisible * radiusMask * angleMask;
                fixed4 col = lerp(_Background, _Color, finalAlpha);
                col.a = finalAlpha;

                return col;
            }
                ENDCG
        }
    }
}