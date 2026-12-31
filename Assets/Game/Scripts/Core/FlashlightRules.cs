using UnityEngine;

namespace Game.Core
{
    public static class FlashlightRules
    {
        public const float Range = 15f;
        public const float OuterAngle = 55f;
        public const float InnerAngle = 30f;
        public const float Kelvin = 4000f;
        public const float Intensity = 5f;
        public const float AuraRange = 3f;
        public const float AuraIntensity = 0.3f;
        public const float PitchStep = 2f;

        public static bool CanShine(bool wantsOn, bool isHere) => wantsOn && isHere;

        public static bool ShowsAura(bool isOwner, bool isGhost) => isOwner;

        public static LightShadows Shadows(bool isOwner) => isOwner ? LightShadows.Soft : LightShadows.None;

        /// <summary>How long the torches take to go dark and come back while the traitor changes.</summary>
        public const float DipSeconds = 0.5f;

        /// <summary>The share of its light that a torch has left so long after the dip began: none halfway through.</summary>
        public static float Dip(float seconds) => Mathf.SmoothStep(0f, 1f, Mathf.Abs(seconds / DipSeconds * 2f - 1f));

        const float PitchFollows = 18f;

        /// <summary>The look shown for somebody else, on its way to the one that was sent.</summary>
        public static float EasedPitch(float shown, float sent, float deltaTime) => Mathf.Lerp(shown, sent, 1f - Mathf.Exp(-PitchFollows * deltaTime));

        public static bool ShouldSendPitch(float sent, float now) => Mathf.Abs(now - sent) > PitchStep;
    }
}
