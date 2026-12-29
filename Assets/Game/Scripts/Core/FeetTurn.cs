using System;

namespace Game.Core
{
    /// <summary>
    /// People turn their head and chest first: the feet stay until the body is twisted too far or for too long, then
    /// step after it. Walking straightens the body by itself.
    /// </summary>
    public sealed class FeetTurn
    {
        public const float MostTwist = 60f;

        const float TooFar = 45f;
        const float Noticeable = 12f;
        const float Patience = 0.9f;
        const float Straightening = 10f;
        const float Eagerness = 5f;
        const float Slowest = 110f;
        const float Fastest = 330f;

        float? lastYaw;
        float twisted;
        bool stepping;

        /// <summary>Degrees the chest is turned from the feet; right is positive.</summary>
        public float Twist { get; private set; }

        /// <summary>Degrees per second the feet step around at, right is positive; 0 when they stand or walk.</summary>
        public float Speed { get; private set; }

        public void Reset()
        {
            lastYaw = null;
            stepping = false;
            Twist = Speed = twisted = 0f;
        }

        public void Step(float deltaTime, float yaw, bool moving)
        {
            var turned = (yaw - (lastYaw ?? yaw)) % 360f;
            lastYaw = yaw;
            Twist += turned > 180f ? turned - 360f : turned < -180f ? turned + 360f : turned;
            Twist = Math.Clamp(Twist, -MostTwist, MostTwist);
            if (moving)
            {
                stepping = false;
                twisted = Speed = 0f;
                Twist *= (float)Math.Exp(-Straightening * deltaTime);
                return;
            }

            var size = Math.Abs(Twist);
            twisted = size > Noticeable ? twisted + deltaTime : 0f;
            stepping = size > 0f && (stepping || size > TooFar || twisted > Patience);
            if (!stepping)
            {
                Speed = 0f;
                return;
            }

            var speed = Math.Clamp(size * Eagerness, Slowest, Fastest);
            var left = Math.Max(0f, size - speed * deltaTime);
            Speed = left > 0f ? Math.Sign(Twist) * speed : 0f;
            Twist = Math.Sign(Twist) * left;
        }
    }
}
