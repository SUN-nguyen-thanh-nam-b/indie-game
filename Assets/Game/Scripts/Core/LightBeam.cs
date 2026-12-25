using UnityEngine;

namespace Game.Core
{
    public static class LightBeam
    {
        public static bool Contains(Vector3 origin, Vector3 forward, Vector3 point, float range, float outerAngle)
        {
            var offset = point - origin;
            return offset.magnitude <= range && (offset == Vector3.zero || Vector3.Angle(forward, offset) <= outerAngle / 2f);
        }
    }
}
