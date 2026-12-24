namespace Game.Core
{
    public enum CradleState : byte
    {
        Awake,
        Lulling,
        Asleep,
    }

    public static class CradleStep
    {
        public const float LullSeconds = 10f;
        public const float WakeSeconds = 3f;
        public const float Radius = 2f;

        public static (CradleState, float) Advance(CradleState state, float progress, float deltaSeconds, bool traitorNear, bool heroNear)
        {
            if (state == CradleState.Asleep)
            {
                if (!heroNear)
                {
                    return (CradleState.Asleep, 0f);
                }

                var waking = progress + deltaSeconds;
                return waking >= WakeSeconds ? (CradleState.Awake, 0f) : (CradleState.Asleep, waking);
            }

            if (!traitorNear)
            {
                return (CradleState.Awake, 0f);
            }

            var lulling = progress + deltaSeconds;
            return lulling >= LullSeconds ? (CradleState.Asleep, 0f) : (CradleState.Lulling, lulling);
        }

        public static (CradleState, float) Interrupt(CradleState state, float progress) =>
            state == CradleState.Lulling ? (CradleState.Awake, 0f) : (state, progress);
    }
}
