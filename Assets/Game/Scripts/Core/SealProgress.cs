using UnityEngine;

namespace Game.Core
{
    public static class SealProgress
    {
        public const float Radius = 2f;
        public const int SealCount = 3;

        const float BaseSeconds = 8f;
        const float SecondsPerKnowledge = 0.5f;
        const float MinSeconds = 2f;

        public static float SecondsToBreak(int knowledge) =>
            Mathf.Max(MinSeconds, BaseSeconds - SecondsPerKnowledge * knowledge);

        public static float Advance(float progress, float deltaSeconds, int bestKnowledgeInside)
        {
            if (bestKnowledgeInside <= 0)
            {
                return progress;
            }

            return Mathf.Min(1f, progress + deltaSeconds / SecondsToBreak(bestKnowledgeInside));
        }
    }
}
