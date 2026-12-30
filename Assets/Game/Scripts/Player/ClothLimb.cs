using UnityEngine;

namespace Game.Player
{
    /// <summary>A stretch of a leg that cloth lies on, thicker at one end.</summary>
    public struct ClothLimb
    {
        public Vector3 From;
        public Vector3 To;
        public float FromRadius;
        public float ToRadius;
        /// <summary>Turns the way a point looks at rest to the way it looks round this leg.</summary>
        public Quaternion Outside;

        /// <summary>Asked for every point against every limb in every step, so it is written out in plain numbers.</summary>
        public readonly bool Holds(in Vector3 spot)
        {
            float alongX = To.x - From.x, alongY = To.y - From.y, alongZ = To.z - From.z;
            float x = spot.x - From.x, y = spot.y - From.y, z = spot.z - From.z;
            var share = (x * alongX + y * alongY + z * alongZ) / (alongX * alongX + alongY * alongY + alongZ * alongZ);
            share = share < 0f ? 0f : share > 1f ? 1f : share;
            x -= alongX * share;
            y -= alongY * share;
            z -= alongZ * share;
            var radius = FromRadius + (ToRadius - FromRadius) * share;
            return x * x + y * y + z * z < radius * radius;
        }

        /// <summary>The way out for cloth inside this leg, to the side it belongs to; nothing for cloth outside.</summary>
        public readonly Vector3 PushOut(Vector3 spot, Vector3 look)
        {
            if (!Holds(spot))
            {
                return Vector3.zero;
            }

            var along = To - From;
            var share = Mathf.Clamp01(Vector3.Dot(spot - From, along) / along.sqrMagnitude);
            var away = spot - From - along * share;
            var radius = Mathf.Lerp(FromRadius, ToRadius, share);
            var outside = Vector3.ProjectOnPlane(Outside * look, along).normalized;
            var side = away - outside * Mathf.Min(0f, Vector3.Dot(away, outside));
            side = side.sqrMagnitude < 1e-6f ? outside : side.normalized;
            return side * radius - away;
        }
    }
}
