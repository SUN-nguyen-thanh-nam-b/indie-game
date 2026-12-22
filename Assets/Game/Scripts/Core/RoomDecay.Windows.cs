using System.Linq;
using UnityEngine;

namespace Game.Core
{
    static partial class RoomDecay
    {
        const float StainElevation = 0.2f;
        const float BesideElevation = 1.3f;
        const int VineSteps = 10;
        static void AroundWindows(RoomFurnisher furnisher, Rect usable, bool heavy)
        {
            foreach (var window in furnisher.Props.Where(p => PropSizes.IsWindow(p.Prop) && usable.Contains(p.Position)).ToList())
            {
                if (heavy)
                {
                    Vine(furnisher, usable, window);
                    continue;
                }

                Stain(furnisher, usable, window);
                if (window.Prop == "boarded_window")
                {
                    Hang(furnisher, "weed_tuft", usable, Side(window.Yaw), Along(usable, window), 0f, 0f);
                }
            }
        }

        static void Stain(RoomFurnisher furnisher, Rect usable, PropPlacement window)
        {
            var wall = Side(window.Yaw);
            var along = Along(usable, window);
            var beside = (RoomDressing.Size(window.Prop).x + RoomDressing.Size("mould_patch_a").x) / 2f + Step;
            var above = window.Elevation + window.Height;
            var candidates = Offsets(along, 2).Select(offset => OnWall("mould_patch_a", usable, wall, offset, StainElevation, WallStandoff))
                .Concat(new[] { along - beside, along + beside }.Select(offset => OnWall("mould_patch_a", usable, wall, offset, BesideElevation, WallStandoff)))
                .Concat(Offsets(along, 2).Select(offset => OnWall("mould_patch_a", usable, wall, offset, above, WallStandoff)));
            furnisher.Try(null, candidates, usable);
        }

        static void Vine(RoomFurnisher furnisher, Rect usable, PropPlacement window)
        {
            var wall = Side(window.Yaw);
            var along = Along(usable, window);
            var half = RoomDressing.Size(window.Prop).x / 2f;
            var candidates = Enumerable.Range(0, VineSteps).SelectMany(k => new[] { along - half - k * Step, along + half + k * Step })
                .Select(offset => OnWall("vine", usable, wall, offset, window.Elevation, WallStandoff));
            furnisher.Try(null, candidates, usable);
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
