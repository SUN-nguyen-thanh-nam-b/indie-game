using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Core
{
    public sealed class RoomFurnisher
    {
        const float Step = 0.05f;
        const float RowGap = 0.1f;
        const float GridStep = 0.4f;
        const float ScatterInset = 0.3f;
        const float WebInset = 0.3f;
        const float WebDrop = 0.75f;
        const float WindowHeight = 0.9f;
        const float WindowStandoff = 0.05f;
        const float PaintingHeight = 1.4f;
        const float Epsilon = 1e-3f;

        readonly RoomPlan plan;
        readonly RoomFurnisherSpace space;
        readonly List<PropPlacement> props = new();
        readonly List<string> unplaced = new();

        public RoomFurnisher(string roomId)
        {
            plan = RoomPlans.For(roomId);
            space = new RoomFurnisherSpace(roomId, plan);
        }

        public IReadOnlyList<PropPlacement> Props => props;

        public IReadOnlyList<string> Unplaced => unplaced;

        public RoomFurnisher Add(PropPlacement prop, params string[] tops)
        {
            props.Add(prop);
            var size = RoomDressing.Size(prop.Prop);
            var radians = prop.Yaw * Mathf.Deg2Rad;
            var across = new Vector2(Mathf.Cos(radians), -Mathf.Sin(radians));
            var facing = new Vector2(Mathf.Sin(radians), Mathf.Cos(radians));
            for (var i = 0; i < tops.Length; i++)
            {
                var offset = size.x * ((i + 0.5f) / tops.Length - 0.5f);
                var forward = Mathf.Max(0f, (RoomDressing.Size(tops[i]).z - size.z) / 2f);
                var at = prop.Position + across * offset + facing * forward;
                props.Add(RoomDressing.At(tops[i], at, prop.Yaw, prop.Elevation + prop.Height, false));
            }

            return this;
        }

        public RoomFurnisher Row(string area, DoorSide wall, params string[] items) => Line(area, wall, items, false);

        public RoomFurnisher RowFromEnd(string area, DoorSide wall, params string[] items) => Line(area, wall, items, true);

        public RoomFurnisher Painting(string area, DoorSide wall) => Hang(area, wall, "painting_frame", PaintingHeight, 0f);

        public RoomFurnisher Window(string area, DoorSide wall, bool boarded = false) =>
            Hang(area, wall, boarded ? "boarded_window" : "fake_window", WindowHeight, WindowStandoff);

        public RoomFurnisher Scatter(string area, params string[] items)
        {
            var usable = RoomPlanWalls.Usable(plan, area);
            var spots = Grid(usable).OrderBy(p => Edge(usable, p)).ThenBy(Noise).ToList();
            for (var k = 0; k < items.Length; k++)
            {
                var yaw = k * 53 % 360;
                var item = items[k];
                Try($"{item}@{area}", spots.Select(p => RoomDressing.At(item, p, yaw, 0f, Solid(item))), usable);
            }

            return this;
        }

        public RoomFurnisher Webs(string area, int count)
        {
            var usable = RoomPlanWalls.Usable(plan, area);
            var height = HouseGrid.RoomHeight - WebDrop;
            var corners = new[]
            {
                (new Vector2(usable.xMax - WebInset, usable.yMax - WebInset), 180f),
                (new Vector2(usable.xMin + WebInset, usable.yMin + WebInset), 0f),
                (new Vector2(usable.xMin + WebInset, usable.yMax - WebInset), 90f),
                (new Vector2(usable.xMax - WebInset, usable.yMin + WebInset), 270f),
            };
            var placed = 0;
            foreach (var (at, yaw) in corners)
            {
                var web = RoomDressing.At("cobweb", at, yaw, height, false);
                if (placed < count && space.Fits(web, usable, props))
                {
                    props.Add(web);
                    placed++;
                }
            }

            unplaced.AddRange(Enumerable.Repeat($"cobweb@{area}", count - placed));
            return this;
        }

        RoomFurnisher Line(string area, DoorSide wall, string[] items, bool packed)
        {
            var usable = RoomPlanWalls.Usable(plan, area);
            var alongX = wall is DoorSide.North or DoorSide.South;
            var (lo, hi, middle) = alongX ? (usable.xMin, usable.xMax, usable.center.x) : (usable.yMin, usable.yMax, usable.center.y);
            var cursor = hi;
            for (var i = 0; i < items.Length; i++)
            {
                var parts = items[i].Split('+');
                var half = RoomDressing.Size(parts[0]).x / 2f;
                var centers = packed
                    ? Around(cursor - half, hi - lo, false)
                    : Around(lo + (hi - lo) * (i + 0.5f) / items.Length, hi - lo, true);
                var fit = centers.Where(c => c - half > lo - Epsilon && c + half < hi + Epsilon)
                    .Select(c => RoomDressing.OnWall(parts[0], usable, wall, c - middle, 0f, Solid(parts[0])))
                    .FirstOrDefault(prop => space.Fits(prop, usable, props));
                if (fit.Prop == null)
                {
                    unplaced.Add($"{items[i]}@{area}");
                    continue;
                }

                Add(fit, parts.Skip(1).ToArray());
                cursor = (alongX ? fit.Position.x : fit.Position.y) - half - RowGap;
            }

            return this;
        }

        static IEnumerable<float> Around(float from, float reach, bool bothWays)
        {
            for (var k = 0; k * Step <= reach; k++)
            {
                yield return from - k * Step;
                if (bothWays && k > 0)
                {
                    yield return from + k * Step;
                }
            }
        }

        RoomFurnisher Hang(string area, DoorSide wall, string prop, float elevation, float standoff)
        {
            var usable = RoomPlanWalls.Usable(plan, area);
            var alongX = wall is DoorSide.North or DoorSide.South;
            var reach = (alongX ? usable.width : usable.height) / 2f;
            var inset = Inset(usable, wall, standoff);
            var offsets = Enumerable.Range(0, Mathf.CeilToInt(reach / Step) * 2 + 1)
                .Select(i => (i + 1) / 2 * Step * (i % 2 == 0 ? -1f : 1f))
                .Where(offset => Mathf.Abs(offset) <= reach);
            Try($"{prop}@{area}", offsets.Select(offset => RoomDressing.OnWall(prop, inset, wall, offset, elevation, false)), usable);
            return this;
        }

        void Try(string label, IEnumerable<PropPlacement> candidates, Rect usable)
        {
            foreach (var candidate in candidates)
            {
                if (space.Fits(candidate, usable, props))
                {
                    props.Add(candidate);
                    return;
                }
            }

            unplaced.Add(label);
        }

        static bool Solid(string prop) => !PropSizes.IsClutter(prop);

        static Rect Inset(Rect usable, DoorSide wall, float by) => wall switch
        {
            DoorSide.South => Rect.MinMaxRect(usable.xMin, usable.yMin + by, usable.xMax, usable.yMax),
            DoorSide.North => Rect.MinMaxRect(usable.xMin, usable.yMin, usable.xMax, usable.yMax - by),
            DoorSide.West => Rect.MinMaxRect(usable.xMin + by, usable.yMin, usable.xMax, usable.yMax),
            _ => Rect.MinMaxRect(usable.xMin, usable.yMin, usable.xMax - by, usable.yMax),
        };

        static IEnumerable<Vector2> Grid(Rect usable)
        {
            for (var x = usable.xMin + ScatterInset; x < usable.xMax - ScatterInset + Epsilon; x += GridStep)
            {
                for (var z = usable.yMin + ScatterInset; z < usable.yMax - ScatterInset + Epsilon; z += GridStep)
                {
                    yield return new Vector2(x, z);
                }
            }
        }

        static float Edge(Rect usable, Vector2 p) =>
            Mathf.Round(Mathf.Min(Mathf.Min(p.x - usable.xMin, usable.xMax - p.x), Mathf.Min(p.y - usable.yMin, usable.yMax - p.y)) / GridStep);

        static float Noise(Vector2 p) => Mathf.Repeat(Mathf.Sin(p.x * 12.9898f + p.y * 78.233f) * 43758.5453f, 1f);
    }
}
