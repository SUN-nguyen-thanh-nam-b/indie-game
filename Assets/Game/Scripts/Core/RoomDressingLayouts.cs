using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    static partial class RoomDressingLayouts
    {
        const float PaintingHeight = 1.4f;
        const float CounterAt = 2.76f;
        const DoorSide N = DoorSide.North;
        const DoorSide E = DoorSide.East;
        const DoorSide S = DoorSide.South;
        const DoorSide W = DoorSide.West;

        static Dictionary<string, RoomFurnisher> byRoom;

        public static Dictionary<string, RoomFurnisher> ByRoom => byRoom ??= Merge(GroundRooms(), UpperRooms(), BothFloorRooms());

        static Dictionary<string, RoomFurnisher> Merge(params Dictionary<string, RoomFurnisher>[] groups)
        {
            var merged = new Dictionary<string, RoomFurnisher>();
            foreach (var group in groups)
            {
                foreach (var pair in group)
                {
                    merged.Add(pair.Key, pair.Value);
                }
            }

            return merged;
        }

        static RoomFurnisher Room(string id) => new(id);

        static PropPlacement Wall(string prop, string room, string area, DoorSide wall, float along) =>
            RoomDressing.OnWall(prop, RoomPlans.Usable(room, area), wall, along);

        static PropPlacement Wrap(string prop, string room, string area, DoorSide wall, float along) =>
            RoomDressing.OnWall(prop, RoomPlans.Usable(room, area), wall, along, 0f, false);

        static PropPlacement Lamp(string room, string area, DoorSide wall, float along, float on) =>
            RoomDressing.OnWall("vintage_oil_lamp", RoomPlans.Usable(room, area), wall, along, on, false);

        static PropPlacement Painting(string room, string area, DoorSide wall, float along) =>
            RoomDressing.OnWall("painting_frame", RoomPlans.Usable(room, area), wall, along, PaintingHeight, false);

        static PropPlacement Rug(float x, float z, float yaw, string prop = "rug_medallion_red") => RoomDressing.At(prop, new Vector2(x, z), yaw, 0f, false);

        static PropPlacement At(string prop, float x, float z, float yaw) => RoomDressing.At(prop, new Vector2(x, z), yaw);
    }
}
