using Game.Core;
using UnityEngine;

namespace Game.House
{
    [RequireComponent(typeof(Light))]
    public sealed class LightFlicker : MonoBehaviour
    {
        const float Speed = 3f;

        Light flame;
        float baseIntensity;
        float seed;

        void Awake()
        {
            flame = GetComponent<Light>();
            baseIntensity = flame.intensity;
            seed = transform.position.x * 0.37f + transform.position.z * 0.71f;
        }

        void Update()
        {
            flame.intensity = baseIntensity * LandmarkLights.Flicker(Mathf.PerlinNoise(Time.time * Speed, seed));
        }
    }
}
