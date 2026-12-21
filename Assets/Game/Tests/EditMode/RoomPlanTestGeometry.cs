using System.Collections.Generic;
using System.Linq;
using Game.Core;
using UnityEngine;

namespace Game.Tests.EditMode
{
    static class RoomPlanTestGeometry
    {
        public const float DoorwayDepth = 1f;
        public const float FrontReach = 0.6f;

        public static IReadOnlyList<Rect> WallBlocks(RoomPlan plan)
        {
            var half = RoomPlanWalls.Thickness / 2f;
            return RoomPlanWalls.Interior(plan).Select(run => Rect.MinMaxRect(
                Mathf.Min(run.From.x, run.To.x) - half, Mathf.Min(run.From.y, run.To.y) - half,
                Mathf.Max(run.From.x, run.To.x) + half, Mathf.Max(run.From.y, run.To.y) + half)).ToList();
        }

        public static IReadOnlyList<Rect> DoorwayLanes(RoomPlan plan)
        {
            var half = HouseGrid.DoorWidth / 2f;
            return RoomPlanWalls.Doorways(plan).Select(doorway => doorway.AlongX
                ? Rect.MinMaxRect(doorway.Center.x - half, doorway.Center.y - DoorwayDepth, doorway.Center.x + half, doorway.Center.y + DoorwayDepth)
                : Rect.MinMaxRect(doorway.Center.x - DoorwayDepth, doorway.Center.y - half, doorway.Center.x + DoorwayDepth, doorway.Center.y + half)).ToList();
        }

        public static bool Hits(Vector2 position, Vector2 footprint, IEnumerable<Rect> blocks) =>
            blocks.Any(block => RoomClearance.Overlaps(position - footprint / 2f, position + footprint / 2f, block));

        public static Vector2 Front(ContainerSpot spot)
        {
            var radians = spot.Yaw * Mathf.Deg2Rad;
            var facing = new Vector2(Mathf.Sin(radians), Mathf.Cos(radians));
            return spot.Position + facing * (RoomContainers.Size(spot.Kind).z / 2f + FrontReach);
        }

        public static Rect FrontZone(ContainerSpot spot)
        {
            var radians = spot.Yaw * Mathf.Deg2Rad;
            var facing = new Vector2(Mathf.Sin(radians), Mathf.Cos(radians));
            var across = new Vector2(facing.y, -facing.x);
            var size = RoomContainers.Size(spot.Kind);
            var face = spot.Position + facing * (size.z / 2f);
            var a = face + across * (size.x / 2f);
            var b = face - across * (size.x / 2f) + facing * FrontReach;
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        }

        public static bool InsideAnyArea(RoomPlan plan, Vector2 point, out string areaId)
        {
            foreach (var area in plan.Areas)
            {
                if (RoomPlanWalls.Usable(plan, area.Id).Contains(point))
                {
                    areaId = area.Id;
                    return true;
                }
            }

            areaId = null;
            return false;
        }
    }
}
