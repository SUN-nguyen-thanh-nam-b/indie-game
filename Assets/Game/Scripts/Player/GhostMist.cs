using Game.Core;
using UnityEngine;

namespace Game.Player
{
    public sealed class GhostMist : MonoBehaviour
    {
        const float FadeSeconds = 1.5f;

        [SerializeField] Light glow;

        float bornAt;
        float glowIntensity;

        void Start()
        {
            bornAt = Time.time;
            glowIntensity = glow.intensity;
            Destroy(gameObject, GhostSignalRules.Duration + FadeSeconds);
        }

        void Update()
        {
            var age = Time.time - bornAt;
            var fade = Mathf.Clamp01((GhostSignalRules.Duration + FadeSeconds - age) / FadeSeconds);
            glow.intensity = glowIntensity * Mathf.Min(1f, fade);
        }
    }
}
