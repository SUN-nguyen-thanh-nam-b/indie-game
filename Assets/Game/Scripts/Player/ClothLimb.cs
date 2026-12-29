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

        /// <summary>The way out for cloth inside this leg, to the side it belongs to; nothing for cloth outside.</summary>
        public readonly Vector3 PushOut(Vector3 spot, Vector3 look)
        {
            var along = To - From;
            var share = Mathf.Clamp01(Vector3.Dot(spot - From, along) / along.sqrMagnitude);
            var away = spot - From - along * share;
            var radius = Mathf.Lerp(FromRadius, ToRadius, share);
            if (away.sqrMagnitude >= radius * radius)
            {
                return Vector3.zero;
            }

            var outside = Vector3.ProjectOnPlane(Outside * look, along).normalized;
            var side = away - outside * Mathf.Min(0f, Vector3.Dot(away, outside));
            side = side.sqrMagnitude < 1e-6f ? outside : side.normalized;
            return side * radius - away;
        }
    }
}
