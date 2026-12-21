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
        const DoorSide S = DoorSide.South;
        const DoorSide W = DoorSide.West;

        public static readonly Dictionary<string, ContainerSpot[]> ByRoom = new()
        {
            ["kitchen"] = Row(Drawer, S, 0.8f, -1.5f, -0.9f, -0.3f, 0.3f, 0.9f, 1.5f)
                .Concat(Row(Cupboard, S, 1.6f, -1.2f, -0.4f, 0.4f, 1.2f)).ToArray(),
            ["library"] = Row(Drawer, W, 0.4f, -2.4f, -1.2f, 0f, 1.2f, 2.4f)
                .Concat(Row(Drawer, W, 1.2f, -2.4f, -1.2f, 0f, 1.2f, 2.4f)).ToArray(),
            ["pantry"] = Row(Crate, N, 0f, -3f, -2.2f, 2.2f, 3f)
                .Concat(Row(Chest, W, 0f, -2f, 2f)).Concat(Row(Chest, E, 0f, -2f, 2f)).ToArray(),
            ["study"] = Row(Drawer, N, 0.7f, -0.6f, 0f, 0.6f)
                .Concat(Row(Cupboard, E, 1.4f, -0.4f, 0.4f)).Concat(Row(Chest, E, 0f, -3f)).ToArray(),
            ["sewing_room"] = Row(Drawer, N, 0.7f, -5f, -4.4f, -3.8f)
                .Concat(Row(Cupboard, S, 1.4f, 4f, 4.8f)).Concat(Row(Chest, W, 0f, 5f)).ToArray(),
            ["bedroom"] = Row(Drawer, N, 0.5f, -2.5f, 2.5f)
                .Concat(Row(Drawer, W, 0.7f, 3f)).Concat(Row(Wardrobe, W, 0f, -3f)).Concat(Row(Chest, W, 0f, 0f)).ToArray(),
            ["dining_room"] = Row(Drawer, N, 0.8f, -5.6f, -5f, -4.4f)
                .Concat(Row(Cupboard, N, 1.6f, -5.4f, -4.6f)).ToArray(),
            ["nursery"] = Row(Chest, N, 0f, -3f)
                .Concat(Row(Wardrobe, W, 0f, 0f)).Concat(Row(Drawer, E, 0.6f, -0.3f, 0.3f)).ToArray(),
            ["parlor"] = Row(Cupboard, W, 1.4f, -0.4f, 0.4f)
                .Concat(Row(Drawer, E, 0.7f, -0.3f, 0.3f)).ToArray(),
            ["bathroom"] = Row(Cupboard, N, 1.5f, 0f)
                .Concat(Row(Drawer, W, 0.6f, -0.3f, 0.3f)).ToArray(),
            ["hall"] = Row(Chest, N, 0f, -5f)
                .Concat(Row(Drawer, E, 0.8f, 5f, 5.6f)).ToArray(),
            ["gallery"] = Row(Chest, W, 0f, -3f).Concat(Row(Chest, E, 0f, 3f)).ToArray(),
            ["chapel"] = Row(Chest, W, 0f, -3f, 3f),
        };

        static ContainerSpot[] Row(ContainerKind kind, DoorSide wall, float height, params float[] along) =>
            along.Select(at => RoomContainers.OnWall(kind, wall, at, height)).ToArray();
    }
}
