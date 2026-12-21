using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    public static class RoomPlanWalls
    {
        public const float Thickness = 0.15f;
        const float Inner = RoomClearance.InnerHalf;

        public static IReadOnlyList<WallRun> Interior(RoomPlan plan)
        {
            var runs = new List<WallRun>();
            for (var i = 0; i < plan.Areas.Count; i++)
            {
                for (var j = i + 1; j < plan.Areas.Count; j++)
                {
                    var a = plan.Areas[i].Id;
                    var b = plan.Areas[j].Id;
                    if (!RoomPlanEdges.Shared(plan.Areas[i].Bounds, plan.Areas[j].Bounds, out var edge) || RoomPlanEdges.OpenBetween(plan, a, b))
                    {
                        continue;
                    }

                    foreach (var (lo, hi) in RoomPlanEdges.Cut(edge.Lo, edge.Hi, RoomPlanEdges.DoorsBetween(plan, a, b)))
                    {
                        runs.Add(new WallRun(edge.At(lo), edge.At(hi)));
                    }
                }
            }

            return runs;
        }

        public static IReadOnlyList<Doorway> Doorways(RoomPlan plan)
        {
            var doorways = new List<Doorway>();
            foreach (var link in plan.Links)
            {
                if (!link.Open && plan.TryGetArea(link.A, out var a) && plan.TryGetArea(link.B, out var b)
                    && RoomPlanEdges.Shared(a.Bounds, b.Bounds, out var edge))
                {
                    doorways.Add(new Doorway(edge.At(link.Along), !edge.Vertical));
                }
            }

            return doorways;
        }

        public static IReadOnlyList<WallFace> Faces(RoomPlan plan, DoorMask outerDoors)
        {
            var faces = new List<WallFace>();
            foreach (var area in plan.Areas)
            {
                var usable = Usable(plan, area.Id);
                for (var side = DoorSide.North; side <= DoorSide.West; side++)
                {
                    AddSideFaces(faces, plan, area, usable, side, outerDoors);
                }
            }

            return faces;
        }

        public static Rect Usable(RoomPlan plan, string areaId)
        {
            var bounds = plan.Area(areaId).Bounds;
            var shrink = Thickness / 2f;
            float xMin = bounds.xMin, xMax = bounds.xMax, yMin = bounds.yMin, yMax = bounds.yMax;
            foreach (var other in plan.Areas)
            {
                if (other.Id == areaId || !RoomPlanEdges.Shared(bounds, other.Bounds, out var edge) || RoomPlanEdges.OpenBetween(plan, areaId, other.Id))
                {
                    continue;
                }

                if (edge.Vertical && RoomPlanEdges.Near(edge.Line, bounds.xMin)) xMin = bounds.xMin + shrink;
                else if (edge.Vertical) xMax = bounds.xMax - shrink;
                else if (RoomPlanEdges.Near(edge.Line, bounds.yMin)) yMin = bounds.yMin + shrink;
                else yMax = bounds.yMax - shrink;
            }

            return Rect.MinMaxRect(xMin, yMin, xMax, yMax);
        }

        static void AddSideFaces(List<WallFace> faces, RoomPlan plan, RoomArea area, Rect usable, DoorSide side, DoorMask outerDoors)
        {
            var bounds = area.Bounds;
            var vertical = side is DoorSide.East or DoorSide.West;
            var (line, faceLine, normal) = side switch
            {
                DoorSide.North => (bounds.yMax, usable.yMax, Vector2.down),
                DoorSide.South => (bounds.yMin, usable.yMin, Vector2.up),
                DoorSide.East => (bounds.xMax, usable.xMax, Vector2.left),
                _ => (bounds.xMin, usable.xMin, Vector2.right),
            };
            var lo = vertical ? usable.yMin : usable.xMin;
            var hi = vertical ? usable.yMax : usable.xMax;
            var face = new PlanEdge(vertical, faceLine, lo, hi);

            if (RoomPlanEdges.Near(Mathf.Abs(line), Inner))
            {
                var doors = (outerDoors & Doors.ToMask(side)) != 0 ? new[] { 0f } : new float[0];
                AddPieces(faces, area.Id, face, lo, hi, doors, normal);
                return;
            }

            foreach (var other in plan.Areas)
            {
                if (other.Id != area.Id && RoomPlanEdges.Shared(bounds, other.Bounds, out var edge)
                    && edge.Vertical == vertical && RoomPlanEdges.Near(edge.Line, line) && !RoomPlanEdges.OpenBetween(plan, area.Id, other.Id))
                {
                    var doors = RoomPlanEdges.DoorsBetween(plan, area.Id, other.Id);
                    AddPieces(faces, area.Id, face, Mathf.Max(edge.Lo, lo), Mathf.Min(edge.Hi, hi), doors, normal);
                }
            }
        }

        static void AddPieces(List<WallFace> faces, string areaId, PlanEdge face, float lo, float hi, IEnumerable<float> doors, Vector2 normal)
        {
            foreach (var (from, to) in RoomPlanEdges.Cut(lo, hi, doors))
            {
                faces.Add(new WallFace(areaId, face.At(from), face.At(to), normal));
            }
        }
    }
}
