using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    static class RoomDressingLayouts
    {
        const float PaintingHeight = 1.4f;
        const DoorSide N = DoorSide.North;
        const DoorSide E = DoorSide.East;
        const DoorSide S = DoorSide.South;
        const DoorSide W = DoorSide.West;

        public static readonly Dictionary<string, PropPlacement[]> ByRoom = new()
        {
            ["hall"] = new[]
            {
                Wall("armchair", S, -5f), Wall("side_table", S, -3.9f), Lamp(S, -3.9f, 0.6f),
                Wall("floor_lamp", W, 5f), Painting(W, -4f), Painting(N, 4f),
            },
            ["stairs_lower"] = new[]
            {
                Wall("floor_lamp", W, -5f), Wall("side_table", E, -5f), Lamp(E, -5f, 0.6f), Painting(W, 2f), Painting(E, 2f),
            },
            ["stairs_upper"] = new[]
            {
                Wall("rocking_chair", S, -4f), Wall("floor_lamp", S, -4.9f), Wall("side_table", S, 4f), Painting(S, 0f),
            },
            ["parlor"] = new[]
            {
                Wall("fireplace", W, 0f), Rug(-5.4f, 0f, 90f), At("armchair", -4.2f, 2f, 270f), At("armchair", -4.2f, -2f, 270f),
                Wall("floor_lamp", N, -4f), Painting(E, 3f),
            },
            ["kitchen"] = new[]
            {
                Wrap("kitchen_counter", S, 0f), Wall("stove", S, -2.2f), At("dining_table", -4.5f, 0f, 90f),
                At("chair", -3.55f, 0.75f, 270f), At("chair", -3.55f, -0.75f, 270f),
            },
            ["dining_room"] = new[]
            {
                At("dining_table", 4f, -4.5f, 0f), At("chair", 3.2f, -3.6f, 180f), At("chair", 4.8f, -3.6f, 180f),
                At("chair", 3.2f, -5.4f, 0f), At("chair", 4.8f, -5.4f, 0f), Painting(W, 4f), Wall("floor_lamp", S, 6f),
            },
            ["pantry"] = new[]
            {
                Wall("side_table", N, 0f), Lamp(N, 0f, 0.6f), Wall("floor_lamp", S, -4f), Painting(S, 4f),
            },
            ["library"] = new[]
            {
                Wrap("bookshelf", W, 0f), At("armchair", -5f, 6.8f, 180f), Wall("floor_lamp", N, -5.8f), Rug(-4.6f, 0f, 90f), Painting(E, 4f),
            },
            ["study"] = new[]
            {
                Wall("armchair", N, -4f), Wall("floor_lamp", N, -5.2f), Wall("side_table", N, 3f), Lamp(N, 3f, 0.6f),
                Rug(0f, 4.4f, 0f), Painting(W, 4f),
            },
            ["bathroom"] = new[]
            {
                Wall("bathtub", E, 3f), Wall("side_table", S, -4f), Painting(N, -3f),
            },
            ["chapel"] = new[]
            {
                Wall("altar", W, 0f), At("pew", -4.8f, 3.6f, 270f), At("pew", -3.2f, 3.6f, 270f),
                At("pew", -4.8f, -3.6f, 270f), At("pew", -3.2f, -3.6f, 270f), Painting(E, 4f),
            },
            ["gallery"] = new[]
            {
                Painting(W, 0f), Painting(W, 4f), Painting(E, 0f), Painting(E, -4f), Wall("floor_lamp", W, 6f), Wall("floor_lamp", E, -6f),
            },
            ["bedroom"] = new[]
            {
                Wall("bed", N, 0f), Lamp(N, 2.5f, 0.7f), Lamp(N, -2.5f, 0.7f), Rug(0f, 4.3f, 0f),
                Wall("armchair", N, 5.2f), Wall("floor_lamp", N, 6.3f),
            },
            ["nursery"] = new[]
            {
                Wall("crib", N, 3f), At("rocking_chair", 3.5f, 4.4f, 180f), Rug(4f, -4f, 0f), Painting(W, 4f), Wall("floor_lamp", N, 5f),
            },
            ["sewing_room"] = new[]
            {
                Wall("sewing_table", E, 4f), At("chair", 6.9f, 4f, 90f), Wall("floor_lamp", E, 6f), Painting(N, 4f),
                Wall("rocking_chair", W, -4f),
            },
        };

        static PropPlacement Wall(string prop, DoorSide wall, float along) => RoomDressing.OnWall(prop, wall, along);

        static PropPlacement Wrap(string prop, DoorSide wall, float along) => RoomDressing.OnWall(prop, wall, along, 0f, false);

        static PropPlacement Lamp(DoorSide wall, float along, float on) => RoomDressing.OnWall("table_lamp", wall, along, on, false);

        static PropPlacement Painting(DoorSide wall, float along) => RoomDressing.OnWall("painting_frame", wall, along, PaintingHeight, false);

        static PropPlacement Rug(float x, float z, float yaw) => RoomDressing.At("rug", new Vector2(x, z), yaw, 0f, false);

        static PropPlacement At(string prop, float x, float z, float yaw) => RoomDressing.At(prop, new Vector2(x, z), yaw);
    }
}
