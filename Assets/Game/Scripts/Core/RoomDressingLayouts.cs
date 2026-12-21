using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    static class RoomDressingLayouts
    {
        const float PaintingHeight = 1.4f;
        const float CounterAt = 2.76f;
        const DoorSide N = DoorSide.North;
        const DoorSide E = DoorSide.East;
        const DoorSide S = DoorSide.South;
        const DoorSide W = DoorSide.West;

        public static readonly Dictionary<string, PropPlacement[]> ByRoom = new()
        {
            ["hall"] = new[]
            {
                Wall("armchair", "hall", "waiting_room", S, -1.4f), Wall("side_table", "hall", "waiting_room", S, -0.2f),
                Lamp("hall", "waiting_room", S, -0.2f, 0.6f), Wall("floor_lamp", "hall", "cloakroom", W, 2.6f),
                Painting("hall", "hall", W, 4.5f), Painting("hall", "porter_room", N, 0f),
            },
            ["stairs_lower"] = new[]
            {
                Wall("floor_lamp", "stairs_lower", "under_stair_store", W, -5f), Wall("side_table", "stairs_lower", "lamp_room", E, 0f),
                Lamp("stairs_lower", "lamp_room", E, 0f, 0.6f), Painting("stairs_lower", "stair_hall", W, 2f),
                Painting("stairs_lower", "stair_hall", E, 2f),
            },
            ["stairs_upper"] = new[]
            {
                Wall("rocking_chair", "stairs_upper", "landing", S, -2f), Wall("floor_lamp", "stairs_upper", "landing", S, -2.9f),
                Wall("side_table", "stairs_upper", "landing", S, 2.8f), Painting("stairs_upper", "landing", S, 0f),
            },
            ["parlor"] = new[]
            {
                Wall("fireplace", "parlor", "bay_alcove", E, 0f), Rug(5.6f, 3.94f, 90f), At("armchair", 6.95f, 2.5f, 0f),
                At("armchair", 6.95f, 5.4f, 180f), Wall("floor_lamp", "parlor", "parlor", W, 4.56f), Painting("parlor", "parlor", E, -3.94f),
            },
            ["kitchen"] = new[]
            {
                Wrap("kitchen_counter", "kitchen", "kitchen", W, CounterAt), Wall("stove", "kitchen", "kitchen", N, 2.2f),
                At("dining_table", -5.4f, 4.5f, 90f), At("chair", -4.45f, 3.75f, 270f), At("chair", -4.45f, 5.25f, 270f),
            },
            ["dining_room"] = new[]
            {
                At("dining_table", -2.6f, 6.1f, 90f), At("chair", -3.55f, 5.35f, 90f), At("chair", -3.55f, 7f, 90f),
                At("chair", -1.65f, 5.35f, 270f), At("chair", -1.65f, 7f, 270f),
                Painting("dining_room", "dining_room", E, 4.16f), Wall("floor_lamp", "dining_room", "dining_room", N, 3.7f),
            },
            ["pantry"] = new[]
            {
                Wall("side_table", "pantry", "pantry", S, 2.3f), Lamp("pantry", "pantry", S, 2.3f, 0.6f),
                Wall("floor_lamp", "pantry", "west_store", S, 1.9f), Painting("pantry", "pantry", W, 2.44f),
            },
            ["library"] = new[]
            {
                Wrap("bookshelf", "library", "manuscript_room", W, 0f), At("armchair", -3.8f, 7.4f, 180f),
                At("floor_lamp", -2.95f, 7.6f, 0f), Rug(6f, -5f, 90f), Painting("library", "library", E, 5.31f),
            },
            ["study"] = new[]
            {
                Wall("armchair", "study", "anteroom", N, -1.7f), Wall("floor_lamp", "study", "anteroom", N, -0.6f),
                Wall("side_table", "study", "anteroom", N, 1.6f), Lamp("study", "anteroom", N, 1.6f, 0.6f),
                Rug(3.94f, 5.94f, 0f), Painting("study", "study", W, -2.75f),
            },
            ["bathroom"] = new[]
            {
                Wall("bathtub", "bathroom", "bathroom", E, 2f), Wall("side_table", "bathroom", "dressing_room", S, 0f),
                Painting("bathroom", "water_closet", N, 0f),
            },
            ["chapel"] = new[]
            {
                Wall("altar", "chapel", "side_chapel", N, 0f), At("pew", -1.9f, 3.5f, 0f), At("pew", 1.9f, 3.5f, 0f),
                At("pew", -1.9f, -3.5f, 0f), At("pew", 1.9f, -3.5f, 0f), Painting("chapel", "nave", W, 0f),
            },
            ["gallery"] = new[]
            {
                Painting("gallery", "long_gallery", W, 2.5f), Painting("gallery", "long_gallery", W, -2.5f),
                Painting("gallery", "long_gallery", E, 2.5f), Painting("gallery", "long_gallery", E, -2.5f),
                Wall("floor_lamp", "gallery", "portrait_room", N, 1f), Wall("floor_lamp", "gallery", "print_room", S, -1f),
            },
            ["bedroom"] = new[]
            {
                At("bed", 2.925f, -2.875f, 0f), Lamp("bedroom", "bedroom", S, 1.25f, 0.7f), Lamp("bedroom", "dressing_room", N, -0.99f, 0.7f),
                Rug(-5.69f, -3f, 90f), Wall("armchair", "bedroom", "sitting_room", W, -2f), Wall("floor_lamp", "bedroom", "sitting_room", W, -3f),
            },
            ["nursery"] = new[]
            {
                Wall("crib", "nursery", "night_nursery", N, 0f), At("rocking_chair", -5.69f, 5f, 180f), Rug(5.69f, -4.5f, 0f),
                Painting("nursery", "nursery", W, 2.5f), Wall("floor_lamp", "nursery", "toy_store", N, 5.4f),
            },
            ["sewing_room"] = new[]
            {
                Wall("sewing_table", "sewing_room", "sewing_room", N, 5f), At("chair", 5f, 1.9f, 0f),
                Wall("floor_lamp", "sewing_room", "sewing_room", N, 7.5f), Painting("sewing_room", "sewing_room", S, 4f),
                At("rocking_chair", -6f, 2.2f, 180f),
            },
        };

        static PropPlacement Wall(string prop, string room, string area, DoorSide wall, float along) =>
            RoomDressing.OnWall(prop, RoomPlans.Usable(room, area), wall, along);

        static PropPlacement Wrap(string prop, string room, string area, DoorSide wall, float along) =>
            RoomDressing.OnWall(prop, RoomPlans.Usable(room, area), wall, along, 0f, false);

        static PropPlacement Lamp(string room, string area, DoorSide wall, float along, float on) =>
            RoomDressing.OnWall("table_lamp", RoomPlans.Usable(room, area), wall, along, on, false);

        static PropPlacement Painting(string room, string area, DoorSide wall, float along) =>
            RoomDressing.OnWall("painting_frame", RoomPlans.Usable(room, area), wall, along, PaintingHeight, false);

        static PropPlacement Rug(float x, float z, float yaw) => RoomDressing.At("rug", new Vector2(x, z), yaw, 0f, false);

        static PropPlacement At(string prop, float x, float z, float yaw) => RoomDressing.At(prop, new Vector2(x, z), yaw);
    }
}
