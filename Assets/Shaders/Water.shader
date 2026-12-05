Shader "NinjaWorld/Water"
{
    Properties
    {
        _ShallowColor ("Shallow", Color) = (0.08, 0.28, 0.3, 0.8)
        _DeepColor ("Deep", Color) = (0.02, 0.12, 0.18, 0.95)
        _WaveScale ("Wave Scale", Float) = 0.35
        _WaveSpeed ("Wave Speed", Float) = 0.6
        _Gloss ("Gloss", Float) = 400
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _ShallowColor, _DeepColor;
            float _WaveScale, _WaveSpeed, _Gloss;
            CBUFFER_END
            struct A { float4 pos : POSITION; };
            struct V { float4 pos : SV_POSITION; float3 wpos : TEXCOORD0; float fog : TEXCOORD1; };
            V vert(A i)
            {
                V o; float3 w = TransformObjectToWorld(i.pos.xyz);
                float t = _Time.y * _WaveSpeed;
                w.y += (sin(w.x * 0.35 + t) + cos(w.z * 0.27 + t * 1.3)) * 0.04;
                o.wpos = w; o.pos = TransformWorldToHClip(w); o.fog = ComputeFogFactor(o.pos.z); return o;
            }
            float2 grad(float2 p, float t)
            {
                float2 g = 0;
                g += float2(cos(p.x * 1.1 + t), 0) * 0.5;
                g += float2(0, cos(p.y * 1.3 - t * 1.2)) * 0.5;
                g += float2(cos((p.x + p.y) * 2.3 + t * 1.7), cos((p.x + p.y) * 2.3 + t * 1.7)) * 0.25;
                g += float2(cos((p.x - p.y) * 4.1 - t * 2.1), -cos((p.x - p.y) * 4.1 - t * 2.1)) * 0.12;
                g += float2(cos(p.x * 7.7 + p.y * 3.1 + t * 2.9), cos(p.y * 8.3 - p.x * 2.7 + t * 3.1)) * 0.06;
                return g;
            }
            half4 frag(V i) : SV_Target
            {
                float t = _Time.y * _WaveSpeed;
                float2 g = grad(i.wpos.xz * 0.6, t) * _WaveScale;
                float3 n = normalize(float3(-g.x, 1, -g.y));
                float3 v = normalize(GetCameraPositionWS() - i.wpos);
                Light L = GetMainLight();
                float fres = pow(1 - saturate(dot(n, v)), 4);
                float3 r = reflect(-v, n);
                half3 refl = GlossyEnvironmentReflection(r, 0.05, 1);
                half3 col = lerp(_ShallowColor.rgb, _DeepColor.rgb, saturate(1 - v.y * 1.5));
                col = col * (L.color * saturate(L.direction.y) * 0.6 + SampleSH(n) * 0.6);
                col = lerp(col, refl * 0.85, saturate(0.12 + fres * 0.75));
                float3 h = normalize(L.direction + v);
                col += L.color * pow(saturate(dot(n, h)), _Gloss) * 3;
                col = MixFog(col, i.fog);
                return half4(col, lerp(_ShallowColor.a, 1, fres));
            }
            ENDHLSL
        }
    }
}
