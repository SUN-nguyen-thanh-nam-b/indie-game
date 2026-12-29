using System;

namespace Game.Core
{
    /// <summary>What a face does by itself: blinks, glances around and moves its mouth to a voice. Everyone keeps their own time.</summary>
    public sealed class FaceMotion
    {
        const float BlinkSeconds = 0.2f;
        const float ShortestStare = 2f;
        const float LongestStare = 5.5f;
        const float ShortestGlance = 0.7f;
        const float LongestGlance = 3f;
        const float GlanceSpeed = 22f;
        const float SyllablesPerSecond = 4.5f;
        const float MouthSpeed = 22f;
        const float Closed = 0.01f;

        static readonly (float open, float wide, float round)[] Sounds =
        {
            (1f, 0f, 0f), (0.1f, 0.9f, 0f), (0f, 0f, 1f), (0.4f, 0.6f, 0f), (0.3f, 0f, 0.7f),
        };

        readonly Random random;
        float blinkIn;
        float glanceIn;
        float wantedX;
        float wantedY;
        float syllable;
        float loudness;
        int sound;

        public FaceMotion(int seed)
        {
            random = new Random(seed);
            blinkIn = Between(ShortestStare, LongestStare);
        }

        /// <summary>1 is shut.</summary>
        public float Blink { get; private set; }

        /// <summary>-1 is far left, 1 far right.</summary>
        public float LookX { get; private set; }

        /// <summary>-1 is down, 1 up.</summary>
        public float LookY { get; private set; }

        /// <summary>The shapes of the mouth, as in "ah", "ee" and "oh"; together at most 1.</summary>
        public float Open { get; private set; }

        public float Wide { get; private set; }

        public float Round { get; private set; }

        public void Step(float deltaTime, bool talking)
        {
            StepBlink(deltaTime);
            StepGlance(deltaTime);
            StepMouth(deltaTime, talking);
        }

        void StepBlink(float deltaTime)
        {
            blinkIn -= deltaTime;
            if (blinkIn <= -BlinkSeconds)
            {
                blinkIn = Between(ShortestStare, LongestStare);
            }

            Blink = blinkIn > 0f ? 0f : Math.Min(1f, 1.5f * (float)Math.Sin(Math.PI * Math.Min(1f, -blinkIn / BlinkSeconds)));
        }

        void StepGlance(float deltaTime)
        {
            glanceIn -= deltaTime;
            if (glanceIn <= 0f)
            {
                glanceIn = Between(ShortestGlance, LongestGlance);
                wantedX = Between(-1f, 1f) * Between(0f, 1f);
                wantedY = Between(-1f, 1f) * Between(0f, 0.6f);
            }

            var share = Share(GlanceSpeed, deltaTime);
            LookX += (wantedX - LookX) * share;
            LookY += (wantedY - LookY) * share;
        }

        void StepMouth(float deltaTime, bool talking)
        {
            var strength = 0f;
            if (talking)
            {
                var before = (int)syllable;
                syllable += SyllablesPerSecond * deltaTime;
                if ((int)syllable != before || loudness <= 0f)
                {
                    loudness = Between(0.55f, 1f);
                    sound = (sound + 1 + random.Next(Sounds.Length - 1)) % Sounds.Length;
                }

                var wave = Math.Sin(Math.PI * (syllable - Math.Floor(syllable)));
                strength = loudness * (float)(wave * wave);
            }

            var share = Share(MouthSpeed, deltaTime);
            var (open, wide, round) = Sounds[sound];
            Open = Nearer(Open, open * strength, share, talking);
            Wide = Nearer(Wide, wide * strength, share, talking);
            Round = Nearer(Round, round * strength, share, talking);
        }

        static float Nearer(float now, float wanted, float share, bool talking)
        {
            var next = now + (wanted - now) * share;
            return !talking && next < Closed ? 0f : next;
        }

        static float Share(float speed, float deltaTime) => 1f - (float)Math.Exp(-speed * deltaTime);

        float Between(float low, float high) => low + (high - low) * (float)random.NextDouble();
    }
}
