using UnityEngine;

namespace Game.Core
{
    /// <summary>How long a dead player's body stays to be seen.</summary>
    public static class FallRules
    {
        const float LiesUntil = 1f;
        const float GoneAt = 2f;

        /// <summary>The share of the body that is left this many seconds after death.</summary>
        public static float Alpha(float age) => Mathf.Clamp01(Mathf.InverseLerp(GoneAt, LiesUntil, age));
    }
}
