using UnityEngine;

namespace Game.Core
{
    public static class MonsterLook
    {
        const float MaxLean = 12f;
        const float FullLeanSpeed = 3.5f;

        public static float Bob(float time, MonsterKind kind)
        {
            var (amplitude, period) = kind == MonsterKind.Boss ? (0.03f, 1f) : (0.08f, 2f);
            return amplitude * Mathf.Sin(2f * Mathf.PI * time / period);
        }

        public static float Lean(Vector3 velocity)
        {
            var speed = new Vector2(velocity.x, velocity.z).magnitude;
            return MaxLean * Mathf.Min(speed / FullLeanSpeed, 1f);
        }
    }
}
