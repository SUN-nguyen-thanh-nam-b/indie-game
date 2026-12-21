using System.Linq;
using UnityEngine;

namespace Game.Core
{
    static partial class RoomDecay
    {
        const float StainElevation = 0.2f;
        const float BesideElevation = 1.3f;
        const int VineSteps = 10;
        static readonly string[] Windows = { "fake_window", "boarded_window" };

        static void AroundWindows(RoomFurnisher furnisher, string area, Rect usable, bool heavy)
        {
            foreach (var window in furnisher.Props.Where(p => Windows.Contains(p.Prop) && usable.Contains(p.Position)).ToList())
            {
                if (heavy)
                {
                    Vine(furnisher, area, usable, window);
                    continue;
                }

                Stain(furnisher, area, usable, window);
                if (window.Prop == "boarded_window")
                {
                    Hang(furnisher, $"weed_tuft@{area}", "weed_tuft", usable, Side(window.Yaw), Along(usable, window), 0f, 0f);
                }
            }
        }

        static void Stain(RoomFurnisher furnisher, string area, Rect usable, PropPlacement window)
        {
            var wall = Side(window.Yaw);
            var along = Along(usable, window);
            var beside = (RoomDressing.Size(window.Prop).x + RoomDressing.Size("mould_patch_a").x) / 2f + Step;
            var above = window.Elevation + window.Height;
            var candidates = Offsets(along, 2).Select(offset => OnWall("mould_patch_a", usable, wall, offset, StainElevation, WallStandoff))
                .Concat(new[] { along - beside, along + beside }.Select(offset => OnWall("mould_patch_a", usable, wall, offset, BesideElevation, WallStandoff)))
                .Concat(Offsets(along, 2).Select(offset => OnWall("mould_patch_a", usable, wall, offset, above, WallStandoff)));
            furnisher.Try($"mould_patch_a@{area}", candidates, usable);
        }

        static void Vine(RoomFurnisher furnisher, string area, Rect usable, PropPlacement window)
        {
            var wall = Side(window.Yaw);
            var along = Along(usable, window);
            var half = RoomDressing.Size(window.Prop).x / 2f;
            var candidates = Enumerable.Range(0, VineSteps).SelectMany(k => new[] { along - half - k * Step, along + half + k * Step })
                .Select(offset => OnWall("vine", usable, wall, offset, window.Elevation, WallStandoff));
            furnisher.Try($"vine@{area}", candidates, usable);
        }

        static DoorSide Side(float yaw) => Mathf.RoundToInt(Mathf.Repeat(yaw, 360f)) switch
        {
            0 => DoorSide.South,
            180 => DoorSide.North,
            90 => DoorSide.West,
            _ => DoorSide.East,
        };

        static float Along(Rect usable, PropPlacement prop) =>
            Side(prop.Yaw) is DoorSide.North or DoorSide.South ? prop.Position.x - usable.center.x : prop.Position.y - usable.center.y;
    }
}
