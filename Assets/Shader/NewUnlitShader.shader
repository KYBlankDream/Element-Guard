Shader "Custom/SkillRangeAdvanced"
{
    Properties
    {
        // -------------------- 基础参数 --------------------
        [Header(Base Settings)]
        _MainColor("MainColor", Color) = (1,0,0,0.5)          // 主区域颜色（RGBA）
        _Radius("Radius", Range(0,50)) = 5               // 整体缩放半径
        [Toggle]_EnableFade("EnableFade", Float) = 1      // 是否启用中心到边缘的透明度渐变
        _FadePower("FadePower", Range(0,5)) = 2             // 透明度衰减强度，值越大中心越透明

            // -------------------- 形状参数 --------------------
            [Header(Shape Settings)]
            [Enum(Circle,0,Sector,1,Rectangle,2,Ring,3)] _ShapeType("ShapeType", Int) = 0  // 选择基础形状
            _SectorAngle("SectorAngle", Range(0,360)) = 90        // 扇形展开的角度（单位：度）
            _RectWidth("RectWidth", Range(0,50)) = 2            // 矩形短边长度
            _RectLength("RectLength", Range(0,50)) = 5            // 矩形长边长度
            _RingInnerRadius("RingInnerRadius", Range(0,1)) = 0.7      // 环形内径比例（0.7表示内径是外径的70%）

                // -------------------- 边缘效果 --------------------
                [Header(Edge Effects)]
                [Toggle(_ENABLE_EDGE)]_EnableEdge("EnableEdge", Float) = 1    // 是否显示边缘光
                _EdgeColor("EdgeColor", Color) = (1,1,0,1)                     // 边缘高光颜色
                _EdgeWidth("EdgeWidth", Range(0,1)) = 0.2                     // 边缘光宽度比例（相对于半径）
                [Toggle(_ENABLE_EDGE_GLOW)]_EnableEdgeGlow("EnableEdgeGlow", Float) = 1  // 是否让边缘光动态流动

                    // -------------------- 动态效果 --------------------
                    [Header(Dynamic Effects)]
                    [Toggle(_ENABLE_RIPPLE)]_EnableRipple("EnableRipple", Float) = 0  // 是否显示扩散波纹
                    _RippleSpeed("RippleSpeed", Range(0,5)) = 2                         // 波纹移动速度
                    _RippleDensity("RippleDensity", Range(0,20)) = 10                     // 波纹数量（值越大波纹越密集）
                    [Toggle(_ENABLE_HOVER)]_EnableHover("EnableHover", Float) = 0    // 是否启用鼠标悬停高亮
                    _HoverIntensity("HoverIntensity", Range(0,2)) = 0.5                    // 悬停时发光强度

                        // -------------------- 高级效果 --------------------
                        [Header(Advanced Effects)]
                        [Toggle(_ENABLE_PULSE)]_EnablePulse("EnablePulse", Float) = 0    // 是否启用周期性缩放脉动
                        _PulseSpeed("PulseSpeed", Range(0,5)) = 1                           // 脉动频率
                        [Toggle(_ENABLE_MULTI_EDGE)]_EnableMultiEdge("EnableMultiEdge", Float) = 0  // 是否显示第二层边缘
                        _Edge2Color("Edge2Color", Color) = (0,1,1,1)                     // 第二层边缘颜色
                        _Edge2Width("Edge2Width", Range(0,1)) = 0.1                     // 第二层边缘宽度比例

                            // -------------------- 碎格子边缘 --------------------
      [Header(Fragment Edge)]
      [Toggle(_ENABLE_GRID_EDGE)]_EnableGridEdge("EnableGridEdge", Float) = 0 // 启用碎格子边缘
      _GridColor("GridColor", Color) = (0,1,1,1)       // 格子颜色
      _GridCount("GridCount", Range(1, 60)) = 12        // 格子数量
      _GridWidth("GridWidth", Range(0, 0.5)) = 0.1      // 格子宽度（角度比例）
      _GridLength("GridLength", Range(0, 1)) = 0.3      // 格子长度（半径比例）
      _GridSpeed("GridSpeed", Range(0, 5)) = 2          // 旋转速度
    }

        SubShader
                        {
                            Tags {
                                "Queue" = "Transparent"       // 渲染队列设置为透明物体
                                "RenderType" = "Transparent"  // 渲染类型标识
                                "IgnoreProjector" = "True"    // 忽略投影器影响
                            }
                            Blend SrcAlpha OneMinusSrcAlpha // 标准透明混合模式
                            ZWrite Off                      // 关闭深度写入，防止遮挡错误
                            Cull Off                        // 双面渲染

                            Pass
                            {
                                CGPROGRAM
                                #pragma vertex vert         // 顶点着色器函数声明
                                #pragma fragment frag       // 片元着色器函数声明
                                // 功能开关宏定义（对应Properties中的Toggle）
                                #pragma shader_feature _ENABLE_EDGE
                                #pragma shader_feature _ENABLE_EDGE_GLOW
                                #pragma shader_feature _ENABLE_FADE
                                #pragma shader_feature _ENABLE_RIPPLE
                                #pragma shader_feature _ENABLE_HOVER
                                #pragma shader_feature _ENABLE_PULSE
                                #pragma shader_feature _ENABLE_MULTI_EDGE
                                #pragma shader_feature _ENABLE_GRID_EDGE

                                #include "UnityCG.cginc"    // 引入Unity内置CG函数库

                                // -------------------- 输入输出结构定义 --------------------
                                struct appdata {
                                    float4 vertex : POSITION;  // 顶点位置（模型空间）
                                    float2 uv : TEXCOORD0;     // 第一组UV坐标
                                };

                                struct v2f {
                                    float2 uv : TEXCOORD0;     // 传递处理后的UV坐标
                                    float4 pos : SV_POSITION;   // 裁剪空间位置
                                };

                                // -------------------- 属性变量声明（与Properties对应） --------------------
                                uniform fixed4 _MainColor, _EdgeColor, _Edge2Color;
                                uniform float _Radius, _FadePower, _EdgeWidth, _GlowSpeed;
                                uniform float _SectorAngle, _RectWidth, _RectLength, _RingInnerRadius;
                                uniform float _RippleSpeed, _RippleDensity, _HoverIntensity;
                                uniform float _PulseSpeed, _Edge2Width;
                                uniform int _ShapeType;
                                uniform fixed4 _GridColor;
                                uniform float _GridCount, _GridWidth, _GridLength, _GridSpeed;

                                // -------------------- 顶点着色器 --------------------
                                v2f vert(appdata v) {
                                    v2f o;
                                    // 将顶点位置从模型空间转换到裁剪空间
                                    o.pos = UnityObjectToClipPos(v.vertex);
                                    // 将UV从[0,1]映射到[-1,1]，方便计算中心距离
                                    o.uv = v.uv * 2 - 1;
                                    return o;
                                }

                                // -------------------- 形状判断函数 --------------------
                                float IsInShape(float2 uv) {
                                    float distance = length(uv);  // 计算到中心的距离
                                    float angle = atan2(uv.y, uv.x) * (180 / 3.1415926); // 计算当前UV的角度

                                    switch (_ShapeType) {
                                        case 0: // Circle（圆形）
                                            return step(distance, 1.0); // 距离<=1时返回1，否则0

                                        case 1: // Sector（扇形）
                                            float inRadius = step(distance, 1.0);
                                            float inAngle = step(abs(angle), _SectorAngle / 2);
                                            return inRadius * inAngle; // 同时满足半径和角度条件

                                        case 2: // Rectangle（矩形）
                                            // 计算是否在宽度和长度范围内
                                            float inWidth = step(abs(uv.x * _RectWidth), _RectLength);
                                            float inHeight = step(abs(uv.y), _RectWidth);
                                            return inWidth * inHeight;

                                        case 3: // Ring（环形）
                                            float outer = step(distance, 1.0);   // 外圆内
                                            float inner = 1 - step(distance, _RingInnerRadius); // 内圆外
                                            return outer * inner; // 环形区域

                                        default:
                                            return 0.0;
                                    }
                                }

                                // -------------------- 动态边缘光计算 --------------------
                                float CalculateEdge(float2 uv) {
                                    float edge = 0;
                                    #if _ENABLE_EDGE
                                    // 基础边缘计算：从(1 - EdgeWidth)到1之间的平滑过渡
                                    float baseEdge = smoothstep(1 - _EdgeWidth, 1.0, length(uv));

                                    #if _ENABLE_EDGE_GLOW
                                    // 动态流动效果：使用sin函数生成0~1波动值
                                    float glow = (sin(_Time.y * _GlowSpeed) + 1) * 0.5;
                                    edge = baseEdge * glow;
                                #else
                                    edge = baseEdge;
                                #endif

                                #if _ENABLE_MULTI_EDGE
                                    // 第二层边缘（更细）
                                    float edge2 = smoothstep(1 - _Edge2Width, 1.0, length(uv));
                                    edge += edge2 * 0.5; // 叠加第二层
                                #endif
                            #endif
                            return edge;
                        }

                                // -------------------- 波纹效果计算 --------------------
                                float CalculateRipple(float2 uv) {
                                    #if _ENABLE_RIPPLE
                                    // 生成波纹：基于距离和时间的正弦波
                                    float ripple = sin(length(uv) * _RippleDensity - _Time.y * _RippleSpeed);
                                    return ripple * 0.5 + 0.5; // 将波纹值映射到0~1
                                #else
                                    return 0;
                                #endif
                            }
                                // -------------------- 碎格子边缘计算 --------------------
                                float CalculateGridEdge(float2 uv)
                                {
                                    #if _ENABLE_GRID_EDGE
                                    float angle = atan2(uv.y, uv.x); // 原始角度（弧度）
                                    float radius = length(uv);         // 当前半径

                                    // 动态旋转角度
                                    float rotatedAngle = angle + _Time.y * _GridSpeed;

                                    // 计算每个格子的角度间隔
                                    float angleStep = 6.283185 / _GridCount; // 2π弧度对应360度

                                    // 将角度映射到单个格子区间
                                    float wrapped = (rotatedAngle % angleStep) / angleStep;

                                    // 计算格子中心线（在区间中间）
                                    float centerPos = floor(rotatedAngle / angleStep) * angleStep + angleStep / 2;

                                    // 判断是否在格子范围内
                                    float inAngle = smoothstep(centerPos - _GridWidth, centerPos, rotatedAngle) -
                                    smoothstep(centerPos, centerPos + _GridWidth, rotatedAngle);

                                    // 判断半径范围（从外向内缩短）
                                    float inRadius = smoothstep(1.0 - _GridLength - 0.05, 1.0 - _GridLength, radius);

                                    return inAngle * inRadius;
                                    #else
                                    return 0;
                                    #endif
                                }
                                // -------------------- 片元着色器主逻辑 --------------------
                                fixed4 frag(v2f i) : SV_Target {
                                    // 步骤1：形状裁剪
                                    if (IsInShape(i.uv) < 0.5) {
                                        discard; // 丢弃不在形状内的像素
                                    }

                                // 步骤2：计算渐变透明度
                                float fade = 1;
                                #if _ENABLE_FADE
                                // 基于距离的透明度衰减（距离越大越透明）
                                fade = 1 - pow(length(i.uv), _FadePower);
                                #endif

                                // 步骤3：边缘光效
                                float edge = CalculateEdge(i.uv);

                                // 步骤4：波纹效果
                                float ripple = CalculateRipple(i.uv);

                                // 步骤5：合成最终颜色
                                fixed4 color = _MainColor;
                                color.a *= fade; // 应用透明度渐变

                                #if _ENABLE_EDGE
                                // 边缘颜色混合（根据边缘强度插值）
                                color.rgb = lerp(color.rgb, _EdgeColor.rgb, edge);
                                #if _ENABLE_MULTI_EDGE
                                // 叠加第二层边缘颜色
                                color.rgb += _Edge2Color.rgb * edge * 0.5;
                            #endif
                        #endif

                        #if _ENABLE_RIPPLE
                                // 添加波纹颜色（黄色光效）
                                color.rgb += _EdgeColor.rgb * ripple * 0.3;
                            #endif

                            #if _ENABLE_HOVER
                                // 悬停高亮（需C#脚本传递强度值）
                                color.rgb *= 1 + _HoverIntensity;
                            #endif

                            #if _ENABLE_PULSE
                                // 形状脉动（整体亮度变化）
                                float pulse = sin(_Time.y * _PulseSpeed) * 0.1;
                                color.rgb *= 1 + pulse;
                            #endif

                                // 步骤3.5：计算碎格子边缘
                                float gridEdge = CalculateGridEdge(i.uv);

                            #if _ENABLE_GRID_EDGE
                            // 叠加格子颜色（加法混合）
                                color.rgb += _GridColor.rgb * gridEdge * _GridColor.a;
                            #endif

                            return color;
                        }
                        ENDCG
                    }
                        }
}