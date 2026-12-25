using UnityEngine;

namespace Game.Player
{
    public static class SightLine
    {
        static readonly RaycastHit[] Hits = new RaycastHit[16];

        public static bool Clear(Vector3 from, Vector3 to, Transform viewer, Transform target)
        {
            var offset = to - from;
            var count = Physics.RaycastNonAlloc(from, offset.normalized, Hits, offset.magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < count; i++)
            {
                var hit = Hits[i].transform;
                if (!hit.IsChildOf(viewer) && !hit.IsChildOf(target))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
