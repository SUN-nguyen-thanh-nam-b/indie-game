using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    static class RoomContainerLayouts
    {
        const ContainerKind Drawer = ContainerKind.Drawer;
        const ContainerKind Cupboard = ContainerKind.Cupboard;
        const ContainerKind Wardrobe = ContainerKind.Wardrobe;
        const ContainerKind Chest = ContainerKind.Chest;
        const ContainerKind Crate = ContainerKind.Crate;
        const DoorSide N = DoorSide.North;
        const DoorSide E = DoorSide.East;
        const DoorSide W = DoorSide.West;
        const float CounterAt = 2.76f;
        const float ShelfAt = 0f;

        public static readonly Dictionary<string, ContainerSpot[]> ByRoom = new()
        {
            ["kitchen"] = Row(Drawer, "kitchen", "kitchen", W, 0.8f, CounterAt - 1.5f, CounterAt - 0.9f, CounterAt - 0.3f, CounterAt + 0.3f, CounterAt + 0.9f, CounterAt + 1.5f)
                .Concat(Row(Cupboard, "kitchen", "kitchen", W, 1.6f, CounterAt - 1.2f, CounterAt - 0.4f, CounterAt + 0.4f, CounterAt + 1.2f)).ToArray(),
            ["library"] = Row(Drawer, "library", "manuscript_room", W, 0.4f, ShelfAt - 2.4f, ShelfAt - 1.2f, ShelfAt, ShelfAt + 1.2f, ShelfAt + 2.4f)
                .Concat(Row(Drawer, "library", "manuscript_room", W, 1.2f, ShelfAt - 2.4f, ShelfAt - 1.2f, ShelfAt, ShelfAt + 1.2f, ShelfAt + 2.4f)).ToArray(),
            ["pantry"] = Row(Crate, "pantry", "root_cellar", N, 0f, -2.4f, -1.6f)
                .Concat(Row(Crate, "pantry", "wine_store", N, 0f, 1.6f, 2.4f))
                .Concat(Row(Chest, "pantry", "west_store", W, 0f, -2f, 2f))
                .Concat(Row(Chest, "pantry", "east_store", E, 0f, -2f, 2f)).ToArray(),
            ["study"] = Row(Drawer, "study", "records_room", E, 0.7f, -0.6f, 0f, 0.6f)
                .Concat(Row(Cupboard, "study", "records_room", E, 1.4f, 2f, 2.8f))
                .Concat(Row(Chest, "study", "safe_room", N, 0f, 0f)).ToArray(),
            ["sewing_room"] = Row(Drawer, "sewing_room", "fabric_store", N, 0.7f, -0.6f, 0f, 0.6f)
                .Concat(Row(Cupboard, "sewing_room", "ironing_room", N, 1.4f, -0.4f, 0.4f))
                .Concat(Row(Chest, "sewing_room", "cutting_room", W, 0f, 0f)).ToArray(),
            ["bedroom"] = Row(Drawer, "bedroom", "bedroom", DoorSide.South, 0.5f, 1.25f)
                .Concat(Row(Wardrobe, "bedroom", "dressing_room", N, 0f, -4.79f))
                .Concat(Row(Chest, "bedroom", "dressing_room", N, 0f, -3.09f))
                .Concat(Row(Drawer, "bedroom", "dressing_room", N, 0.7f, -1.79f))
                .Concat(Row(Drawer, "bedroom", "dressing_room", N, 0.5f, -0.99f)).ToArray(),
            ["dining_room"] = Row(Drawer, "dining_room", "china_closet", N, 0.8f, -0.6f, 0f, 0.6f)
                .Concat(Row(Cupboard, "dining_room", "china_closet", N, 1.6f, -0.4f, 0.4f)).ToArray(),
            ["nursery"] = Row(Chest, "nursery", "toy_store", N, 0f, -3f)
                .Concat(Row(Wardrobe, "nursery", "nanny_room", W, 0f, -1f))
                .Concat(Row(Drawer, "nursery", "schoolroom", E, 0.6f, -0.3f, 0.3f)).ToArray(),
            ["parlor"] = Row(Cupboard, "parlor", "smoking_room", W, 1.4f, -0.4f, 0.4f)
                .Concat(Row(Drawer, "parlor", "music_room", W, 0.7f, -0.3f, 0.3f)).ToArray(),
            ["bathroom"] = Row(Cupboard, "bathroom", "linen_cupboard", N, 1.5f, -1.5f)
                .Concat(Row(Drawer, "bathroom", "dressing_room", W, 0.6f, -0.3f, 0.3f)).ToArray(),
            ["hall"] = Row(Chest, "hall", "cloakroom", N, 0f, 0f)
                .Concat(Row(Drawer, "hall", "porter_room", E, 0.8f, -0.3f, 0.3f)).ToArray(),
            ["gallery"] = Row(Chest, "gallery", "portrait_room", W, 0f, 0f).Concat(Row(Chest, "gallery", "print_room", E, 0f, 0f)).ToArray(),
            ["chapel"] = Row(Chest, "chapel", "side_chapel", W, 0f, 0f).Concat(Row(Chest, "chapel", "reliquary", W, 0f, 0f)).ToArray(),
        };

        static ContainerSpot[] Row(ContainerKind kind, string room, string area, DoorSide wall, float height, params float[] along)
        {
            var usable = RoomPlans.Usable(room, area);
            return along.Select(at => RoomContainers.OnWall(kind, usable, wall, at, height)).ToArray();
        }
    }
}
