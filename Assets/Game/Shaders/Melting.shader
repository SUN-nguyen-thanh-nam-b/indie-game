// A body that comes apart into mist: solid where it is left, with a cold rim along the holes. Drawn with the
// transparent things because it has no depth pre-pass; it writes depth itself.
Shader "Game/Melting"
{
    Properties
    {
        [MainColor] _BaseColor("Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        _Cutoff("Cutoff", Float) = 0
        _Left("Share left", Range(0, 1)) = 1
        _RimColor("Rim", Color) = (0.34, 0.42, 0.5, 1)
        [HideInInspector] _SpecColor("Specular", Color) = (0, 0, 0, 0)
        [HideInInspector] _EmissionColor("Emission", Color) = (0, 0, 0, 0)
        [HideInInspector] _Blend("Blend", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "MeltingLit"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma vertex LitPassVertexSimple
            #pragma fragment Frag
            #define _SURFACE_TYPE_TRANSPARENT 1
            #define _TRANSPARENT_RECEIVE_FOG 1
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #define BUMP_SCALE_NOT_SUPPORTED 1
            // The buffer of the material is closed in SimpleLitInput and ends with this macro: the only door for values of our own.
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/DebugMipmapStreamingMacros.hlsl"
            #undef UNITY_TEXTURE_STREAMING_DEBUG_VARS
            #define UNITY_TEXTURE_STREAMING_DEBUG_VARS half _Left; half4 _RimColor
            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitForwardPass.hlsl"

            float Hash(float3 p)
            {
                p = frac(p * 0.3183099 + 0.1);
                p *= 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            float Noise(float3 at)
            {
                float3 cell = floor(at), f = frac(at);
                f = f * f * (3.0 - 2.0 * f);
                float4 low = float4(Hash(cell), Hash(cell + float3(1, 0, 0)), Hash(cell + float3(0, 1, 0)), Hash(cell + float3(1, 1, 0)));
                float4 high = float4(Hash(cell + float3(0, 0, 1)), Hash(cell + float3(1, 0, 1)), Hash(cell + float3(0, 1, 1)), Hash(cell + float3(1, 1, 1)));
                float4 z = lerp(low, high, f.z);
                float2 y = lerp(z.xy, z.zw, f.y);
                return lerp(y.x, y.y, f.x);
            }

            // Mist has no side that looks away from a lamp, so only the distance and what stands between count.
            half Reaches(Varyings input)
            {
                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                half3 light = SampleSH(half3(0.0, 1.0, 0.0));
            #if defined(_ADDITIONAL_LIGHTS)
                uint count = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light lamp = GetAdditionalLight(lightIndex, input.positionWS, half4(1.0, 1.0, 1.0, 1.0));
                    light += lamp.color * (lamp.distanceAttenuation * lamp.shadowAttenuation);
                LIGHT_LOOP_END
            #endif
                return saturate(Luminance(light));
            }

            void Frag(Varyings input, bool isFront : SV_IsFrontFace, out half4 color : SV_Target0)
            {
                clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).a - _Cutoff);
                float wisps = 0.55 * Noise(input.positionWS * 11.0) + 0.33 * Noise(input.positionWS * 27.0) + 0.12 * Noise(input.positionWS * 90.0);
                float solid = _Left - saturate((wisps - 0.2) / 0.6);
                clip(solid);
                LitPassFragmentSimple(input, color);
                half rim = 1.0 - smoothstep(0.0, 0.22, solid);
                // Behind the holes lies the inside of the clothes, which no lamp reaches: mist, not black. Comes on with the melting.
                half inside = isFront ? 0.0 : 0.85 * saturate((1.0 - _Left) * 4.0);
                half3 mist = _RimColor.rgb * Reaches(input);
                color = half4(lerp(lerp(color.rgb, mist * 0.45, inside), mist, rim * 0.7), 1.0);
            }
            ENDHLSL
        }
    }
}
