using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Core
{
    public static class RoomPlanRules
    {
        public const float MinWidth = 1.6f;
        public const float CornerMargin = 0.3f;

        public static bool Reachable(RoomPlan plan)
        {
            if (plan.Areas.Count == 0)
            {
                return false;
            }

            var seen = new HashSet<string> { plan.Areas[0].Id };
            var queue = new Queue<string>(seen);
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                foreach (var link in plan.Links.Where(link => (link.A == current || link.B == current) && LinkFits(plan, link)))
                {
                    var next = link.A == current ? link.B : link.A;
                    if (seen.Add(next))
                    {
                        queue.Enqueue(next);
                    }
                }
            }

            return seen.Count == plan.Areas.Count;
        }

        public static bool LinkFits(RoomPlan plan, AreaLink link)
        {
            if (!plan.TryGetArea(link.A, out var a) || !plan.TryGetArea(link.B, out var b) || !RoomPlanEdges.Shared(a.Bounds, b.Bounds, out var edge))
            {
                return false;
            }

            var half = HouseGrid.DoorWidth / 2f;
            return link.Open
                || (link.Along - half >= edge.Lo + CornerMargin - RoomPlanEdges.Epsilon
                    && link.Along + half <= edge.Hi - CornerMargin + RoomPlanEdges.Epsilon);
        }

        public static bool HoldsCenterClearing(RoomPlan plan)
        {
            if (!plan.Areas.Any(area => area.Bounds.Contains(Vector2.zero)))
            {
                return false;
            }

            var radius = RoomClearance.CenterClearRadius;
            return RoomPlanEdges.Contains(RoomPlanWalls.Usable(plan, plan.Main.Id), Rect.MinMaxRect(-radius, -radius, radius, radius));
        }

        public static bool HoldsDoorLanes(RoomPlan plan, DoorMask doors)
        {
            for (var side = DoorSide.North; side <= DoorSide.West; side++)
            {
                if ((doors & Doors.ToMask(side)) != 0 && !InOneArea(plan, RoomClearance.DoorLane(side)))
                {
                    return false;
                }
            }

            return true;
        }

        public static bool HoldsStairZone(RoomPlan plan) => InOneArea(plan, RoomDressing.StairZone);

        static bool InOneArea(RoomPlan plan, Rect zone) =>
            plan.Areas.Any(area => RoomPlanEdges.Contains(RoomPlanWalls.Usable(plan, area.Id), zone));
    }
}
