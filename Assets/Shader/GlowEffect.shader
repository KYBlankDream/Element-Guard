Shader "Custom/GlowEffect"
{
    Properties
    {
        _GlowColor("Glow Color", Color) = (1, 1, 0, 1)
        _GlowIntensity("Glow Intensity", Float) = 1.0
    }
        SubShader
    {
        Tags { "Queue" = "Overlay" }
        Pass
        {
            Tags { "LightMode" = "Always" }
            ZWrite On
            ZTest Always  // 防止深度冲突
            Cull Off      // 禁用剔除，确保两面都渲染
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGB

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

        // 定义传递给Shader的uniform变量
        uniform float4 _GlowColor;
        uniform float _GlowIntensity;

        // 定义输入结构体
        struct appdata
        {
            float4 vertex : POSITION;
            float3 normal : NORMAL;
        };

        struct v2f
        {
            float4 pos : POSITION;
        };

        // 顶点着色器
        v2f vert(appdata v)
        {
            v2f o;
            o.pos = UnityObjectToClipPos(v.vertex);
            return o;
        }

        // 片段着色器
        half4 frag(v2f i) : SV_Target
        {
            // 计算发光颜色
            half4 glowColor = _GlowColor * _GlowIntensity;

            // 返回发光效果的颜色
            return glowColor;
        }
        ENDCG
    }
    }
        FallBack "Diffuse"
}
