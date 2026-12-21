using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Core
{
    static partial class RoomDecay
    {
        public const float WebDrop = 0.75f;
        const float SpanDrop = 0.85f;
        const float WallStandoff = 0.025f;
        const float CeilingGap = 0.03f;
        const float PatchElevation = 2.3f;
        const float Step = 0.1f;
        static readonly DoorSide[] Sides = { DoorSide.North, DoorSide.East, DoorSide.South, DoorSide.West };

        public static void Dress(RoomFurnisher furnisher, string area, Aging aging, bool mossyStone)
        {
            var heavy = aging == Aging.Heavy;
            var usable = furnisher.Usable(area);
            var seed = Seed(area);
            Corners(furnisher, area, "cobweb", heavy ? 4 : 2, HouseGrid.RoomHeight - WebDrop, false);
            if (heavy)
            {
                Corners(furnisher, area, "cobweb_span", 2, HouseGrid.RoomHeight - SpanDrop - RoomDressing.Size("cobweb_span").y, false);
            }

            Drapes(furnisher, usable, heavy ? 2 : 1);
            AroundWindows(furnisher, area, usable, heavy);

            if (heavy)
            {
                Patches(furnisher, area, usable, 3 + seed % 3, seed);
                Floor(furnisher, area, usable, "weed_tuft", 2 + seed % 3, seed);
                Root(furnisher, area, usable);
            }

            for (var i = 0; mossyStone && i < 2 + seed % 2; i++)
            {
                Hang(furnisher, $"moss_patch@{area}", "moss_patch", usable, Sides[(i * 2 + seed) % 4], (i - 0.5f) * 2f, 0f, 0f);
            }
        }

        public static void Corners(RoomFurnisher furnisher, string area, string prop, int count, float elevation, bool required = true)
        {
            var usable = furnisher.Usable(area);
            var inset = RoomDressing.Size(prop).x / 2f;
            var corners = new[]
            {
                (new Vector2(usable.xMax - inset, usable.yMax - inset), 180f),
                (new Vector2(usable.xMin + inset, usable.yMin + inset), 0f),
                (new Vector2(usable.xMin + inset, usable.yMax - inset), 90f),
                (new Vector2(usable.xMax - inset, usable.yMin + inset), 270f),
            };
            var placed = 0;
            foreach (var (at, yaw) in corners)
            {
                if (placed < count && furnisher.Try(null, new[] { RoomDressing.At(prop, at, yaw, elevation, false) }, usable))
                {
                    placed++;
                }
            }

            furnisher.Miss($"{prop}@{area}", required ? count - placed : 0);
        }

        static void Drapes(RoomFurnisher furnisher, Rect usable, int count)
        {
            var size = RoomDressing.Size("cobweb_drape");
            var tall = furnisher.Props.Where(p => p.Solid && p.Elevation < 1e-3f && usable.Contains(p.Position)
                    && p.Height + size.y < HouseGrid.RoomHeight)
                .OrderByDescending(p => p.Height).ToList();
            var placed = 0;
            foreach (var item in tall)
            {
                var radians = item.Yaw * Mathf.Deg2Rad;
                var facing = new Vector2(Mathf.Sin(radians), Mathf.Cos(radians));
                var back = Mathf.Max(0f, (RoomDressing.Size(item.Prop).z - size.z) / 2f);
                var drape = RoomDressing.At("cobweb_drape", item.Position - facing * back, item.Yaw, item.Height, false);
                if (placed < count && furnisher.Try(null, new[] { drape }, usable))
                {
                    placed++;
                }
            }
        }

        static void Patches(RoomFurnisher furnisher, string area, Rect usable, int count, int seed)
        {
            for (var i = 0; i < count; i++)
            {
                if (i % 2 == 1)
                {
                    Floor(furnisher, area, usable, "mould_patch_c", 1, seed + i * 7, HouseGrid.RoomHeight - CeilingGap - RoomDressing.Size("mould_patch_c").y);
                    continue;
                }

                var first = (i / 2 + seed) % 4;
                var walls = Enumerable.Range(0, 4).Select(k => Sides[(first + k) % 4]);
                var fraction = Mathf.Repeat(seed * 0.37f + i * 0.29f, 1f) - 0.5f;
                var elevation = PatchElevation + i % 3 * 0.15f;
                var candidates = walls.SelectMany(wall => WallOffsets(usable, wall, fraction).Select(offset =>
                    OnWall("mould_patch_b", usable, wall, offset, elevation, WallStandoff)));
                furnisher.Try($"mould_patch_b@{area}", candidates, usable);
            }
        }

        static void Root(RoomFurnisher furnisher, string area, Rect usable)
        {
            var bounds = furnisher.Bounds(area);
            var inner = Sides.Where(side => side switch
            {
                DoorSide.North => usable.yMax < bounds.yMax - 1e-3f,
                DoorSide.South => usable.yMin > bounds.yMin + 1e-3f,
                DoorSide.East => usable.xMax < bounds.xMax - 1e-3f,
                _ => usable.xMin > bounds.xMin + 1e-3f,
            }).ToList();
            var walls = inner.Concat(Sides.Except(inner)).ToList();
            var candidates = walls.SelectMany(wall => Offsets(0f, 40).Select(offset => OnWall("root", usable, wall, offset, 0f, WallStandoff)));
            furnisher.Try($"root@{area}", candidates, usable);
        }

        static void Floor(RoomFurnisher furnisher, string area, Rect usable, string prop, int count, int seed, float elevation = 0f)
        {
            var placed = 0;
            foreach (var spot in furnisher.Spots(usable).OrderBy(p => Mathf.Repeat(Mathf.Sin(p.x * 12.9898f + p.y * 78.233f + seed) * 43758.5453f, 1f)))
            {
                var yaw = (placed * 53 + seed) % 360;
                if (placed < count && furnisher.Try(null, new[] { RoomDressing.At(prop, spot, yaw, elevation, false) }, usable))
                {
                    placed++;
                }
            }

            furnisher.Miss($"{prop}@{area}", count - placed);
        }

        static void Hang(RoomFurnisher furnisher, string label, string prop, Rect usable, DoorSide wall, float start, float elevation, float standoff)
        {
            var length = wall is DoorSide.North or DoorSide.South ? usable.width : usable.height;
            var candidates = Offsets(start, Mathf.CeilToInt(length / Step)).Where(offset => Mathf.Abs(offset) <= length / 2f)
                .Select(offset => OnWall(prop, usable, wall, offset, elevation, standoff));
            furnisher.Try(label, candidates, usable);
        }

        static IEnumerable<float> WallOffsets(Rect usable, DoorSide wall, float fraction)
        {
            var length = wall is DoorSide.North or DoorSide.South ? usable.width : usable.height;
            return Offsets(fraction * length * 0.6f, Mathf.CeilToInt(length / Step)).Where(offset => Mathf.Abs(offset) <= length / 2f);
        }

        static PropPlacement OnWall(string prop, Rect usable, DoorSide wall, float along, float elevation, float standoff) =>
            RoomDressing.OnWall(prop, RoomFurnisher.Inset(usable, wall, standoff), wall, along, elevation, false);

        static IEnumerable<float> Offsets(float start, int steps) =>
            Enumerable.Range(0, steps * 2 + 1).Select(i => start + (i + 1) / 2 * Step * (i % 2 == 0 ? -1f : 1f));

        static int Seed(string area) => area.Sum(c => c);
    }
}
