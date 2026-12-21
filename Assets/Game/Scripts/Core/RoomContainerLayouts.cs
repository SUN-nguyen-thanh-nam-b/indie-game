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
        const DoorSide S = DoorSide.South;
        const float CounterAt = 2.76f;
        const float ShelfAt = 0f;

        public static readonly Dictionary<string, ContainerSpot[]> ByRoom = new()
        {
            ["kitchen"] = Row(Drawer, "kitchen", "kitchen", W, 0.8f, CounterAt - 1.5f, CounterAt - 0.9f, CounterAt - 0.3f, CounterAt + 0.3f, CounterAt + 0.9f, CounterAt + 1.5f)
                .Concat(Row(Cupboard, "kitchen", "kitchen", W, 1.6f, CounterAt - 1.2f, CounterAt - 0.4f, CounterAt + 0.4f, CounterAt + 1.2f))
                .Concat(Row(Crate, "kitchen", "larder", S, 0f, -3f, -2.2f)).ToArray(),
            ["library"] = Row(Drawer, "library", "manuscript_room", W, 0.4f, ShelfAt - 2.4f, ShelfAt - 1.2f, ShelfAt, ShelfAt + 1.2f, ShelfAt + 2.4f)
                .Concat(Row(Drawer, "library", "manuscript_room", W, 1.2f, ShelfAt - 2.4f, ShelfAt - 1.2f, ShelfAt, ShelfAt + 1.2f, ShelfAt + 2.4f))
                .Concat(Row(Chest, "library", "archive", E, 0f, -1.5f)).Concat(Row(Crate, "library", "archive", E, 0f, 1.5f)).ToArray(),
            ["pantry"] = Row(Crate, "pantry", "root_cellar", N, 0f, -2.4f, -1.6f)
                .Concat(Row(Crate, "pantry", "wine_store", N, 0f, 1.6f, 2.4f))
                .Concat(Row(Chest, "pantry", "west_store", W, 0f, -2f, 2f))
                .Concat(Row(Chest, "pantry", "east_store", E, 0f, -2f, 2f))
                .Concat(Row(Crate, "pantry", "root_cellar", N, 0f, 1.6f)).Concat(Row(Crate, "pantry", "wine_store", N, 0f, -1.6f))
                .Concat(Row(Cupboard, "pantry", "west_store", S, 1.4f, 0f)).Concat(Row(Cupboard, "pantry", "east_store", S, 1.4f, 0f)).ToArray(),
            ["study"] = Row(Drawer, "study", "records_room", E, 0.7f, -0.6f, 0f, 0.6f)
                .Concat(Row(Cupboard, "study", "records_room", E, 1.4f, 2f, 2.8f))
                .Concat(Row(Chest, "study", "safe_room", N, 0f, 0f))
                .Concat(Row(Drawer, "study", "clerk_room", N, 0.7f, -1.5f, -0.9f)).Concat(Row(Cupboard, "study", "clerk_room", N, 1.4f, 1.5f))
                .Concat(Row(Chest, "study", "safe_room", W, 0f, 0f)).ToArray(),
            ["sewing_room"] = Row(Drawer, "sewing_room", "fabric_store", N, 0.7f, -0.6f, 0f, 0.6f)
                .Concat(Row(Cupboard, "sewing_room", "ironing_room", N, 1.4f, -0.4f, 0.4f))
                .Concat(Row(Chest, "sewing_room", "cutting_room", W, 0f, 0f))
                .Concat(Row(Wardrobe, "sewing_room", "fitting_room", E, 0f, 0f)).Concat(Row(Drawer, "sewing_room", "cutting_room", S, 0.7f, 0f, 0.6f))
                .Concat(Row(Chest, "sewing_room", "fabric_store", W, 0f, 0f)).ToArray(),
            ["bedroom"] = Row(Drawer, "bedroom", "bedroom", S, 0.5f, 1.25f)
                .Concat(Row(Wardrobe, "bedroom", "dressing_room", N, 0f, -4.79f))
                .Concat(Row(Chest, "bedroom", "dressing_room", N, 0f, -3.09f))
                .Concat(Row(Drawer, "bedroom", "dressing_room", N, 0.7f, -1.79f))
                .Concat(Row(Drawer, "bedroom", "dressing_room", N, 0.5f, -0.99f))
                .Concat(Row(Drawer, "bedroom", "sitting_room", S, 0.7f, 0f)).Concat(Row(Cupboard, "bedroom", "sitting_room", S, 1.4f, 1.2f))
                .Concat(Row(Wardrobe, "bedroom", "maids_room", E, 0f, -1f)).Concat(Row(Chest, "bedroom", "maids_room", S, 0f, 0f))
                .Concat(Row(Cupboard, "bedroom", "small_bath", W, 1.5f, 0f)).ToArray(),
            ["dining_room"] = Row(Drawer, "dining_room", "china_closet", N, 0.8f, -0.6f, 0f, 0.6f)
                .Concat(Row(Cupboard, "dining_room", "china_closet", N, 1.6f, -0.4f, 0.4f))
                .Concat(Row(Drawer, "dining_room", "butlers_pantry", E, 0.8f, 4f)).Concat(Row(Cupboard, "dining_room", "butlers_pantry", E, 1.6f, 4f))
                .Concat(Row(Chest, "dining_room", "butlers_pantry", E, 0f, -4f)).ToArray(),
            ["nursery"] = Row(Chest, "nursery", "toy_store", N, 0f, -3f)
                .Concat(Row(Wardrobe, "nursery", "nanny_room", W, 0f, -1f))
                .Concat(Row(Drawer, "nursery", "schoolroom", E, 0.6f, -0.3f, 0.3f))
                .Concat(Row(Cupboard, "nursery", "schoolroom", E, 1.4f, 2.5f)).Concat(Row(Chest, "nursery", "toy_store", N, 0f, 3f))
                .Concat(Row(Crate, "nursery", "toy_store", N, 0f, 4.5f)).Concat(Row(Drawer, "nursery", "night_nursery", W, 0.6f, 0f)).ToArray(),
            ["parlor"] = Row(Cupboard, "parlor", "smoking_room", W, 1.4f, -0.4f, 0.4f)
                .Concat(Row(Drawer, "parlor", "music_room", W, 0.7f, -0.3f, 0.3f))
                .Concat(Row(Chest, "parlor", "music_room", S, 0f, 0f)).Concat(Row(Drawer, "parlor", "east_passage", E, 0.7f, -1.5f))
                .Concat(Row(Cupboard, "parlor", "east_passage", E, 1.4f, 1.5f)).Concat(Row(Chest, "parlor", "smoking_room", N, 0f, 0f)).ToArray(),
            ["bathroom"] = Row(Cupboard, "bathroom", "linen_cupboard", N, 1.5f, -1.5f)
                .Concat(Row(Drawer, "bathroom", "dressing_room", W, 0.6f, -0.3f, 0.3f))
                .Concat(Row(Crate, "bathroom", "boiler_room", E, 0f, 3f)).Concat(Row(Chest, "bathroom", "boiler_room", E, 0f, 5f))
                .Concat(Row(Cupboard, "bathroom", "water_closet", N, 1.5f, 1.4f)).ToArray(),
            ["hall"] = Row(Chest, "hall", "cloakroom", N, 0f, 0f)
                .Concat(Row(Drawer, "hall", "porter_room", E, 0.8f, -0.3f, 0.3f))
                .Concat(Row(Chest, "hall", "boot_room", E, 0f, 0f)).Concat(Row(Crate, "hall", "boot_room", S, 0f, 0f))
                .Concat(Row(Wardrobe, "hall", "cloakroom", W, 0f, 0f)).ToArray(),
            ["gallery"] = Row(Chest, "gallery", "portrait_room", W, 0f, 0f).Concat(Row(Chest, "gallery", "print_room", E, 0f, 0f))
                .Concat(Row(Chest, "gallery", "sculpture_room", W, 0f, 0f)).Concat(Row(Drawer, "gallery", "miniature_room", E, 0.7f, 0f))
                .Concat(Row(Cupboard, "gallery", "miniature_room", E, 1.4f, 0f)).Concat(Row(Drawer, "gallery", "print_room", S, 0.7f, 0f)).ToArray(),
            ["chapel"] = Row(Chest, "chapel", "side_chapel", W, 0f, 0f).Concat(Row(Chest, "chapel", "reliquary", W, 0f, 0f))
                .Concat(Row(Wardrobe, "chapel", "vestry", N, 0f, 0f)).Concat(Row(Chest, "chapel", "vestry", E, 0f, 0f))
                .Concat(Row(Crate, "chapel", "bell_room", S, 0f, 0f)).ToArray(),
            ["stairs_lower"] = Row(Chest, "stairs_lower", "under_stair_store", W, 0f, 3f)
                .Concat(Row(Crate, "stairs_lower", "under_stair_store", W, 0f, 5f))
                .Concat(Row(Cupboard, "stairs_lower", "lamp_room", E, 1.4f, -3f)).ToArray(),
            ["stairs_upper"] = Row(Cupboard, "stairs_upper", "linen_room", W, 1.4f, 0f)
                .Concat(Row(Chest, "stairs_upper", "linen_room", S, 0f, 0f))
                .Concat(Row(Crate, "stairs_upper", "box_room", E, 0f, 0f)).ToArray(),
        };

        static ContainerSpot[] Row(ContainerKind kind, string room, string area, DoorSide wall, float height, params float[] along)
        {
            var usable = RoomPlans.Usable(room, area);
            return along.Select(at => RoomContainers.OnWall(kind, usable, wall, at, height)).ToArray();
        }
    }
}
