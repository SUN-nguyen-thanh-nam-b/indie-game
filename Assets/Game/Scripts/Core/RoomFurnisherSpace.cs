using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Core
{
    sealed class RoomFurnisherSpace
    {
        const float TooTight = 0.6f;
        const float Roomy = 1f;
        const float FrontReach = 0.8f;
        const float LaneDepth = 1f;
        const float LowItem = 1.2f;
        const float Epsilon = 1e-3f;
        const DoorMask AllDoors = DoorMask.North | DoorMask.East | DoorMask.South | DoorMask.West;

        readonly bool stairwell;
        readonly bool ramp;
        readonly IReadOnlyList<ContainerSpot> spots;
        readonly List<Rect> doorways;
        readonly List<Rect> openings;
        readonly List<Rect> walls;

        public RoomFurnisherSpace(string roomId, RoomPlan plan)
        {
            stairwell = roomId == "stairs_upper";
            ramp = roomId == "stairs_lower";
            spots = RoomContainers.For(roomId);
            doorways = RoomPlanWalls.Doorways(plan).Select(Lane).ToList();
            openings = Openings(plan).ToList();
            walls = WallBlocks(plan).ToList();
        }

        public bool Fits(PropPlacement prop, Rect usable, IReadOnlyList<PropPlacement> placed)
        {
            var min = prop.Position - prop.Footprint / 2f;
            var max = prop.Position + prop.Footprint / 2f;
            var low = prop.Elevation < LowItem;
            return Inside(min, max, usable)
                && !RoomDressing.Blocks(prop, AllDoors, stairwell, ramp)
                && !doorways.Any(lane => Hits(min, max, lane))
                && !(low && openings.Any(lane => Hits(min, max, lane)))
                && !placed.Any(other => !Ignores(prop, other) && RoomDressing.Overlap(prop, other))
                && !spots.Any(spot => RoomDressing.Covers(prop, spot))
                && !((prop.Solid || prop.Elevation < Epsilon) && spots.Any(spot => Hits(min, max, FrontZone(spot))))
                && !(prop.Solid && Squeezes(min, max, placed));
        }

        static bool Ignores(PropPlacement prop, PropPlacement other) =>
            Decor(other.Prop) || (Decor(prop.Prop) && PropSizes.IsDressing(other.Prop));

        static bool Decor(string prop) => PropSizes.Group(prop) == PropSizes.DressingGroup;

        bool Squeezes(Vector2 min, Vector2 max, IReadOnlyList<PropPlacement> placed) =>
            placed.Where(other => other.Solid).Select(other => Box(other.Position, other.Footprint))
                .Concat(spots.Select(spot => Box(spot.Position, RoomContainers.Footprint(spot))))
                .Concat(walls)
                .Any(rect =>
                {
                    var gap = Gap(min, max, rect);
                    return gap > TooTight - Epsilon && gap < Roomy;
                });

        static Rect FrontZone(ContainerSpot spot)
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

        static Rect Lane(Doorway doorway)
        {
            var half = HouseGrid.DoorWidth / 2f;
            var c = doorway.Center;
            return doorway.AlongX
                ? Rect.MinMaxRect(c.x - half, c.y - LaneDepth, c.x + half, c.y + LaneDepth)
                : Rect.MinMaxRect(c.x - LaneDepth, c.y - half, c.x + LaneDepth, c.y + half);
        }

        static IEnumerable<Rect> Openings(RoomPlan plan)
        {
            foreach (var link in plan.Links.Where(link => link.Open))
            {
                if (plan.TryGetArea(link.A, out var a) && plan.TryGetArea(link.B, out var b) && RoomPlanEdges.Shared(a.Bounds, b.Bounds, out var edge))
                {
                    yield return edge.Vertical
                        ? Rect.MinMaxRect(edge.Line - LaneDepth, edge.Lo, edge.Line + LaneDepth, edge.Hi)
                        : Rect.MinMaxRect(edge.Lo, edge.Line - LaneDepth, edge.Hi, edge.Line + LaneDepth);
                }
            }
        }

        static IEnumerable<Rect> WallBlocks(RoomPlan plan)
        {
            var half = RoomPlanWalls.Thickness / 2f;
            foreach (var run in RoomPlanWalls.Interior(plan))
            {
                yield return Rect.MinMaxRect(Mathf.Min(run.From.x, run.To.x) - half, Mathf.Min(run.From.y, run.To.y) - half,
                    Mathf.Max(run.From.x, run.To.x) + half, Mathf.Max(run.From.y, run.To.y) + half);
            }

            var inner = RoomClearance.InnerHalf;
            var outer = inner + RoomClearance.WallThickness;
            yield return Rect.MinMaxRect(-outer, inner, outer, outer);
            yield return Rect.MinMaxRect(-outer, -outer, outer, -inner);
            yield return Rect.MinMaxRect(inner, -outer, outer, outer);
            yield return Rect.MinMaxRect(-outer, -outer, -inner, outer);
        }

        static Rect Box(Vector2 center, Vector2 size) => new(center - size / 2f, size);

        static bool Inside(Vector2 min, Vector2 max, Rect usable) =>
            min.x > usable.xMin - Epsilon && min.y > usable.yMin - Epsilon && max.x < usable.xMax + Epsilon && max.y < usable.yMax + Epsilon;

        static bool Hits(Vector2 min, Vector2 max, Rect rect) => RoomClearance.Overlaps(min, max, rect);

        static float Gap(Vector2 min, Vector2 max, Rect rect)
        {
            var dx = Mathf.Max(0f, Mathf.Max(rect.xMin - max.x, min.x - rect.xMax));
            var dz = Mathf.Max(0f, Mathf.Max(rect.yMin - max.y, min.y - rect.yMax));
            return Mathf.Sqrt(dx * dx + dz * dz);
        }
    }
}
