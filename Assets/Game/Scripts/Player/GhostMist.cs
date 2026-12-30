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
            glow.intensity = 0f;
            Destroy(gameObject, GhostSignalRules.Duration + FadeSeconds);
        }

        void Update()
        {
            glow.intensity = glowIntensity * GhostSignalRules.Glow(Time.time - bornAt, FadeSeconds);
        }
    }
}
