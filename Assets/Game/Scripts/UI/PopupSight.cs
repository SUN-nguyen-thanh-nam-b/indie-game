using UnityEngine;

namespace Game.UI
{
    public static class PopupSight
    {
        public const float BodyAllowance = 0.6f;

        public static bool Clear(Vector3 eye, Vector3 point)
        {
            if (!Physics.Linecast(eye, point, out var hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                return true;
            }

            return Vector3.Distance(hit.point, point) <= BodyAllowance;
        }
    }
}
