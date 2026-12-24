using UnityEngine;

namespace Game.Core
{
    public static class SightProjection
    {
        public static (Vector3 position, float scale) Clamp(Vector3 eye, Vector3 position, float maxDistance)
        {
            var offset = position - eye;
            var distance = offset.magnitude;
            if (distance <= maxDistance)
            {
                return (position, 1f);
            }

            var scale = maxDistance / distance;
            return (eye + offset * scale, scale);
        }
    }
}
