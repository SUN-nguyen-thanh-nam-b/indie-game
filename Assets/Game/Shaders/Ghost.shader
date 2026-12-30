// A see-through body that hides what is under it. The renderers draw the GhostDepth pass of every ghost first
// (tools/unity/AddGhostDepthFeature.cs), so only the outermost surface passes the depth test of the lit pass.
Shader "Game/Ghost"
{
    Properties
    {
        _BaseColor("Color", Color) = (1, 1, 1, 0.35)
        [HideInInspector] _BaseMap("Base Map", 2D) = "white" {}
        [HideInInspector] _SpecColor("Specular", Color) = (0, 0, 0, 0)
        [HideInInspector] _EmissionColor("Emission", Color) = (0, 0, 0, 0)
        [HideInInspector] _Cutoff("Cutoff", Float) = 0
        [HideInInspector] _Cull("Cull", Float) = 2
        [HideInInspector] _Blend("Blend", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "GhostDepth"
            Tags { "LightMode" = "GhostDepth" }
            ZWrite On
            ColorMask 0
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_local_fragment _ _ALPHATEST_ON
            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitInput.hlsl"

            struct Corner
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Corner Vert(float4 positionOS : POSITION, float2 uv : TEXCOORD0)
            {
                Corner corner;
                corner.positionCS = TransformObjectToHClip(positionOS.xyz);
                corner.uv = TRANSFORM_TEX(uv, _BaseMap);
                return corner;
            }

            half4 Frag(Corner corner) : SV_Target
            {
                #if _ALPHATEST_ON
                // Not AlphaDiscard: it softens the edge for alpha to coverage, which a pass without colour has none of.
                clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, corner.uv).a * _BaseColor.a - _Cutoff);
                #endif
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "GhostLit"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite Off
            ZTest LEqual
            Cull [_Cull]
            Blend One OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex LitPassVertexSimple
            #pragma fragment Frag
            #pragma multi_compile_local_fragment _ _ALPHATEST_ON
            #define _SURFACE_TYPE_TRANSPARENT 1
            #define _ALPHAPREMULTIPLY_ON 1
            #define _TRANSPARENT_RECEIVE_FOG 1
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #define BUMP_SCALE_NOT_SUPPORTED 1
            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitForwardPass.hlsl"

            // Thin where one looks straight at it, denser and with a cold light of its own along the outline.
            static const half2 Density = half2(0.12, 0.6);
            static const half Strands = 0.35;
            static const half3 Outline = half3(0.10, 0.16, 0.26);

            half4 Frag(Varyings input) : SV_Target
            {
                half4 color;
                LitPassFragmentSimple(input, color);
                half3 view = GetWorldSpaceNormalizeViewDir(input.positionWS);
                half edge = pow(1 - saturate(abs(dot(normalize(input.normalWS), view))), 2.5);
                #if _ALPHATEST_ON
                edge = Strands; // a flat strand has no outline of its own
                #endif
                half alpha = lerp(Density.x, Density.y, edge);
                return half4(color.rgb * alpha / _BaseColor.a + Outline * edge, alpha);
            }
            ENDHLSL
        }
    }
}
