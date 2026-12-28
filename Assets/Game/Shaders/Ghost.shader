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
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitInput.hlsl"

            float4 Vert(float4 positionOS : POSITION) : SV_POSITION
            {
                return TransformObjectToHClip(positionOS.xyz);
            }

            half4 Frag() : SV_Target
            {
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
            Cull Back
            Blend One OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex LitPassVertexSimple
            #pragma fragment LitPassFragmentSimple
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
            ENDHLSL
        }
    }
}
