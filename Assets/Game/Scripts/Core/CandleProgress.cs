namespace Game.Core
{
    public static class CandleProgress
    {
        public static float Advance(float progress, float deltaSeconds, int bestKnowledgeInside)
        {
            if (progress >= 1f)
            {
                return 1f;
            }

            return bestKnowledgeInside <= 0 ? 0f : SealProgress.Advance(progress, deltaSeconds, bestKnowledgeInside);
        }
    }
}
