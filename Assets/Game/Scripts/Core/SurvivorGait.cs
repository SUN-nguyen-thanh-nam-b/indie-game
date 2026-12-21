using UnityEngine;

namespace Game.Core
{
    public static class SurvivorGait
    {
        public const float WalkThreshold = 0.2f;
        public const float StrideSpeed = 1.6f;

        public static bool Walks(float speed) => speed > WalkThreshold;

        public static float Rate(float speed) => speed / StrideSpeed;

        public static float Speed(Vector3 from, Vector3 to, float seconds)
        {
            if (seconds <= 0f)
            {
                return 0f;
            }

            var step = to - from;
            step.y = 0f;
            return step.magnitude / seconds;
        }
    }
}
