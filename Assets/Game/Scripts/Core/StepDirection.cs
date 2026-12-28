using UnityEngine;

namespace Game.Core
{
    /// <summary>How a body moved since last time, seen from the way it faces. Drives the walking clips.</summary>
    public static class StepDirection
    {
        const float TeleportSpeed = 12f;

        /// <summary>Metres per second: x to the right, y forward. Zero when the body was moved somewhere else.</summary>
        public static Vector2 Local(Vector3 from, Vector3 to, float yawDegrees, float seconds)
        {
            if (seconds <= 0f)
            {
                return Vector2.zero;
            }

            var step = Quaternion.Euler(0f, -yawDegrees, 0f) * (to - from) / seconds;
            var flat = new Vector2(step.x, step.z);
            return flat.magnitude > TeleportSpeed ? Vector2.zero : flat;
        }
    }
}
