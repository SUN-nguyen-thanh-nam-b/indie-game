using System;
using System.Collections.Generic;

namespace Game.Core
{
    public readonly struct RoomTheme
    {
        public readonly string Floor;
        public readonly string Wall;
        public readonly string Ceiling;

        public RoomTheme(string floor, string wall, string ceiling)
        {
            Floor = floor;
            Wall = wall;
            Ceiling = ceiling;
        }
    }

    public static class RoomThemes
    {
        const string Wood = "floor_wood";
        const string Tiles = "floor_tiles";
        const string Paper = "wall_paper";
        const string Plaster = "wall_plaster";
        const string Stone = "stone";

        static readonly Dictionary<string, RoomTheme> ByRoom = new()
        {
            ["hall"] = new RoomTheme(Wood, Plaster, Plaster),
            ["stairs_lower"] = new RoomTheme(Wood, Plaster, Plaster),
            ["stairs_upper"] = new RoomTheme(Wood, Plaster, Plaster),
            ["parlor"] = new RoomTheme(Wood, Paper, Plaster),
            ["kitchen"] = new RoomTheme(Tiles, Plaster, Plaster),
            ["dining_room"] = new RoomTheme(Wood, Paper, Plaster),
            ["pantry"] = new RoomTheme(Wood, Plaster, Plaster),
            ["library"] = new RoomTheme(Wood, Paper, Plaster),
            ["study"] = new RoomTheme(Wood, Paper, Plaster),
            ["bathroom"] = new RoomTheme(Tiles, Plaster, Plaster),
            ["chapel"] = new RoomTheme(Stone, Stone, Plaster),
            ["gallery"] = new RoomTheme(Wood, Paper, Plaster),
            ["bedroom"] = new RoomTheme(Wood, Paper, Plaster),
            ["nursery"] = new RoomTheme(Wood, Paper, Plaster),
            ["sewing_room"] = new RoomTheme(Wood, Paper, Plaster),
        };

        public static RoomTheme For(string roomId) =>
            ByRoom.TryGetValue(roomId, out var theme)
                ? theme
                : throw new ArgumentException($"No theme for room '{roomId}'", nameof(roomId));
    }
}
