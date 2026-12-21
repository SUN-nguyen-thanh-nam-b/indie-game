#ifndef GAME_HAUNTED_SURFACE_INCLUDED
#define GAME_HAUNTED_SURFACE_INCLUDED

#define HAUNTED_STOREY_HEIGHT 4.0
#define HAUNTED_DUST_COLOR half3(0.42, 0.4, 0.37)
#define HAUNTED_GRIME_COLOR half3(0.16, 0.13, 0.1)
#define HAUNTED_STAIN_COLOR half3(0.5, 0.44, 0.32)

float HauntedHash(float3 p)
{
    p = frac(p * 0.3183099 + 0.1);
    p *= 17.0;
    return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
}

float HauntedValueNoise(float3 p)
{
    float3 i = floor(p);
    float3 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = lerp(HauntedHash(i), HauntedHash(i + float3(1, 0, 0)), f.x);
    float b = lerp(HauntedHash(i + float3(0, 1, 0)), HauntedHash(i + float3(1, 1, 0)), f.x);
    float c = lerp(HauntedHash(i + float3(0, 0, 1)), HauntedHash(i + float3(1, 0, 1)), f.x);
    float d = lerp(HauntedHash(i + float3(0, 1, 1)), HauntedHash(i + float3(1, 1, 1)), f.x);
    return lerp(lerp(a, b, f.y), lerp(c, d, f.y), f.z);
}

float HauntedFbm(float3 p)
{
    return HauntedValueNoise(p) * 0.55 + HauntedValueNoise(p * 2.13) * 0.3 + HauntedValueNoise(p * 4.37) * 0.15;
}

void ApplyHaunting(inout SurfaceData surface, float3 positionWS, half3 normalWS, half4 wear)
{
    half luma = dot(surface.albedo, half3(0.299, 0.587, 0.114));
    surface.albedo = lerp(surface.albedo, luma.xxx, _Desaturate) * _GradeTint.rgb;

    float fine = HauntedFbm(positionWS * 1.9);
    float broad = HauntedFbm(positionWS * 0.37 + 11.0);

    half stain = _Stain * smoothstep(0.52, 0.78, broad) * (1.0 - abs(normalWS.y));
    surface.albedo = lerp(surface.albedo, surface.albedo * HAUNTED_STAIN_COLOR, stain);

    float aboveFloor = frac(positionWS.y / HAUNTED_STOREY_HEIGHT) * HAUNTED_STOREY_HEIGHT;
    half low = 1.0 - smoothstep(0.0, 0.7, aboveFloor);
    half grime = saturate(_Grime * (low * (0.4 + 0.6 * fine) + wear.g * 0.8 + broad * 0.25));
    surface.albedo = lerp(surface.albedo, surface.albedo * HAUNTED_GRIME_COLOR * 2.0, grime);

    float chips = HauntedValueNoise(positionWS * 23.0) * 0.6 + fine * 0.4;
    half edge = saturate(wear.r * _Wear * smoothstep(0.3, 0.75, chips) * 1.3);
    surface.albedo = lerp(surface.albedo, surface.albedo * 1.5 + 0.03, edge);

    half up = smoothstep(0.45, 0.95, normalWS.y);
    half dust = saturate(_Dust * up * (0.45 + 0.75 * fine));
    surface.albedo = lerp(surface.albedo, HAUNTED_DUST_COLOR, dust);

    surface.smoothness *= (1.0 - dust) * (1.0 - grime * 0.6);
    surface.smoothness = lerp(surface.smoothness, surface.smoothness * 0.5 + 0.1, edge);
    surface.occlusion *= 1.0 - wear.g * _Grime * 0.5;
}

#endif
