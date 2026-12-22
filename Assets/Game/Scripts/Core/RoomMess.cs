using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Core
{
    public static class RoomMess
    {
        const float FloorPerPiece = 4f;
        const float HeavyFactor = 1.5f;
        const float NarrowSide = 1.6f;
        const float MinStandoff = 0.05f;
        const float MaxStandoff = 0.3f;
        const float Step = 0.4f;
        static readonly DoorSide[] Sides = { DoorSide.North, DoorSide.East, DoorSide.South, DoorSide.West };
        static readonly string[] Debris = { "dirt_patch", "plaster_chunks", "broken_planks", "broken_crockery", "dead_leaves", "rubble_pile" };
        static readonly string[] Stores = { "sack_full", "dirt_pile", "sack_slumped", "sand_pile", "sack_stack", "coal_spill", "sack_torn" };
        static readonly string[] Toppled = { "chair_toppled", "stool_toppled" };
        const string LeaningPiece = "fallen_beam";

        public static readonly IReadOnlyCollection<string> SackAndDirt = new HashSet<string>(Stores);

        public static readonly IReadOnlyCollection<string> Pieces = new HashSet<string>(Debris.Concat(Stores).Concat(Toppled).Append("fallen_beam"));

        public static readonly IReadOnlyCollection<string> StorageAreas = new HashSet<string>
        {
            "kitchen", "scullery", "service_hall", "servants_room", "larder", "cold_store",
            "pantry", "narrow_passage", "root_cellar", "wine_store", "west_store", "east_store",
            "under_stair_store", "box_room",
        };

        public static void Dress(RoomFurnisher furnisher, RoomPlan plan, string area, Aging aging)
        {
            var usable = furnisher.Usable(area);
            var seed = Seed(area);
            var pool = Pool(area, aging);
            for (var i = 0; i < Count(usable, aging); i++)
            {
                furnisher.Try(null, AlongWalls(pool[(seed + i * 5) % pool.Length], usable, seed + i * 37, (seed + i) % 4), usable);
            }

            if (area == plan.Areas[^1].Id)
            {
                Topple(furnisher, plan);
            }
        }

        public static int Count(Rect usable, Aging aging)
        {
            if (Mathf.Min(usable.width, usable.height) < NarrowSide)
            {
                return 1;
            }

            var factor = aging == Aging.Heavy ? HeavyFactor : 1f;
            return Mathf.Max(1, Mathf.FloorToInt(usable.width * usable.height / FloorPerPiece * factor));
        }

        static string[] Pool(string area, Aging aging)
        {
            var pool = StorageAreas.Contains(area) ? Stores.Concat(Debris) : Debris.AsEnumerable();
            return (aging == Aging.Heavy ? pool.Append("fallen_beam") : pool).ToArray();
        }

        public static IEnumerable<string> ToppleAreas(RoomPlan plan) =>
            plan.Areas.Where(area => area.Id != plan.Main.Id)
                .OrderByDescending(area =>
                {
                    var usable = RoomPlanWalls.Usable(plan, area.Id);
                    return usable.width * usable.height;
                }).Select(area => area.Id);

        static void Topple(RoomFurnisher furnisher, RoomPlan plan)
        {
            var placed = 0;
            foreach (var area in ToppleAreas(plan))
            {
                var usable = furnisher.Usable(area);
                var seed = Seed(area);
                var spots = furnisher.Spots(usable).OrderBy(p => Mathf.Repeat(Mathf.Sin(p.x * 12.9898f + p.y * 78.233f + seed) * 43758.5453f, 1f)).ToList();
                var wanted = 1 + seed % 2;
                for (var i = 0; placed < wanted && i < wanted; i++)
                {
                    var prop = Toppled[(seed + i) % Toppled.Length];
                    var yaw = (seed * 31 + i * 97) % 360;
                    placed += furnisher.Try(null, spots.Select(p => RoomDressing.At(prop, p, yaw)), usable) ? 1 : 0;
                }

                if (placed > 0)
                {
                    return;
                }
            }

            furnisher.Miss("toppled", 1);
        }

        static IEnumerable<PropPlacement> AlongWalls(string prop, Rect usable, int salt, int firstWall)
        {
            var solid = !PropSizes.IsClutter(prop);
            var leaning = prop == LeaningPiece;
            var standoff = leaning ? MinStandoff : Mathf.Lerp(MinStandoff, MaxStandoff, Mathf.Repeat(salt * 0.618f, 1f));
            for (var k = 0; k < Sides.Length; k++)
            {
                var wall = Sides[(firstWall + k) % Sides.Length];
                var yaw = solid ? WallYaw(wall) + (leaning ? 90f : 0f) : salt * 53 % 360;
                var footprint = RoomDressing.At(prop, Vector2.zero, yaw, 0f, solid).Footprint;
                var alongX = wall is DoorSide.North or DoorSide.South;
                var half = (alongX ? footprint.x : footprint.y) / 2f;
                var depth = (alongX ? footprint.y : footprint.x) / 2f + standoff;
                var (lo, hi) = alongX ? (usable.xMin + half, usable.xMax - half) : (usable.yMin + half, usable.yMax - half);
                var line = wall switch
                {
                    DoorSide.North => usable.yMax - depth,
                    DoorSide.South => usable.yMin + depth,
                    DoorSide.East => usable.xMax - depth,
                    _ => usable.xMin + depth,
                };
                for (var j = 0; hi >= lo && j <= 2 * Mathf.FloorToInt((hi - lo) / Step) + 1; j++)
                {
                    var along = j % 2 == 0 ? lo + j / 2 * Step : hi - j / 2 * Step;
                    yield return RoomDressing.At(prop, alongX ? new Vector2(along, line) : new Vector2(line, along), yaw, 0f, solid);
                }
            }
        }

        static float WallYaw(DoorSide wall) => wall switch
        {
            DoorSide.South => 0f,
            DoorSide.North => 180f,
            DoorSide.West => 90f,
            _ => 270f,
        };

        static int Seed(string area) => area.Sum(c => c);
    }
}
