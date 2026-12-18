using UnityEngine;

namespace Game.Core
{
    public static class PlayerMotion
    {
        public const float WalkSpeed = 3f;
        public const float MaxPitch = 85f;

        public static Vector3 PlanarVelocity(Vector2 moveInput, float speed, float yawDegrees)
        {
            var input = Vector2.ClampMagnitude(moveInput, 1f);
            var local = new Vector3(input.x, 0f, input.y) * speed;
            return Quaternion.Euler(0f, yawDegrees, 0f) * local;
        }

        public static float MoveSpeed(bool sprint, int speedLevel)
        {
            return sprint ? SprintSpeedFor(speedLevel) : WalkSpeed;
        }

        public static float SprintSpeedFor(int speedLevel)
        {
            return 4f + 0.25f * speedLevel;
        }

        public static float ClampPitch(float pitch)
        {
            return Mathf.Clamp(pitch, -MaxPitch, MaxPitch);
        }
    }
}
