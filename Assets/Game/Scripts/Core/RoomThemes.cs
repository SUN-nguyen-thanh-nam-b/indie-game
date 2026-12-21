using System.Collections.Generic;

namespace Game.Core
{
    public readonly struct RoomTheme
    {
        public readonly string Floor;
        public readonly string Wall;
        public readonly string Ceiling;
        public readonly bool Panelled;
        public readonly bool Coffered;

        public RoomTheme(string floor, string wall, string ceiling, bool panelled = false, bool coffered = false)
        {
            Floor = floor;
            Wall = wall;
            Ceiling = ceiling;
            Panelled = panelled;
            Coffered = coffered;
        }
    }

    public static class RoomThemes
    {
        const string Wood = "floor_wood";
        const string Tiles = "floor_tiles";
        const string Plaster = "wall_plaster";
        const string StoneRole = "stone";

        const string Parquet = "floor_parquet";

        public static readonly RoomTheme Crimson = new(Wood, "wall_damask_red", Plaster, panelled: true);
        public static readonly RoomTheme Moss = new(Wood, "wall_damask_green", Plaster, panelled: true);
        public static readonly RoomTheme Midnight = new(Wood, "wall_damask_navy", Plaster, panelled: true);
        public static readonly RoomTheme Grand = new(Parquet, "wall_damask_red", "wood_dark", panelled: true, coffered: true);
        public static readonly RoomTheme Service = new(Wood, "wall_plaster_stained", Plaster);
        public static readonly RoomTheme Tiled = new(Tiles, Plaster, Plaster);
        public static readonly RoomTheme Stone = new(StoneRole, StoneRole, Plaster);

        public static IReadOnlyList<RoomTheme> All { get; } = new[] { Crimson, Moss, Midnight, Grand, Service, Tiled, Stone };
    }
}
