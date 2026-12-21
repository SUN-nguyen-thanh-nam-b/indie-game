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
        const string StoneRole = "stone";

        public static readonly RoomTheme Parlour = new(Wood, Paper, Plaster);
        public static readonly RoomTheme Service = new(Wood, Plaster, Plaster);
        public static readonly RoomTheme Tiled = new(Tiles, Plaster, Plaster);
        public static readonly RoomTheme Stone = new(StoneRole, StoneRole, Plaster);

        public static IReadOnlyList<RoomTheme> All { get; } = new[] { Parlour, Service, Tiled, Stone };
    }
}
