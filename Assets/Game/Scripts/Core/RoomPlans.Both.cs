using System.Collections.Generic;

namespace Game.Core
{
    public static partial class RoomPlans
    {
        static Dictionary<string, RoomPlan> BothFloorPlans() => new()
        {
            ["library"] = Plan(
                    Area("library", -4.5f, -4.5f, 4f, 7.8f, RoomThemes.Parlour),
                    Area("south_stacks", -4.5f, -7.8f, 4f, -4.5f, RoomThemes.Parlour),
                    Area("east_nook", 4f, -2f, 7.8f, 2f, RoomThemes.Parlour),
                    Area("archive", 4f, 2f, 7.8f, 7.8f, RoomThemes.Service),
                    Area("map_room", 4f, -7.8f, 7.8f, -2f, RoomThemes.Parlour),
                    Area("manuscript_room", -7.8f, 0f, -4.5f, 7.8f, RoomThemes.Parlour),
                    Area("west_nook", -7.8f, -7.8f, -4.5f, 0f, RoomThemes.Parlour))
                .Link("library", "south_stacks", -2f).Open("library", "east_nook")
                .Link("library", "archive", 5f).Link("library", "manuscript_room", 4f)
                .Link("library", "west_nook", -2.2f).Link("map_room", "south_stacks", -6.1f)
                .Link("map_room", "east_nook", 6f),
            ["study"] = Plan(
                    Area("study", -3.5f, -3.5f, 3.5f, 4f, RoomThemes.Parlour),
                    Area("anteroom", -7.8f, -3.5f, -3.5f, 4f, RoomThemes.Parlour),
                    Area("south_hall", -7.8f, -7.8f, 3.5f, -3.5f, RoomThemes.Service),
                    Area("records_room", 3.5f, -7.8f, 7.8f, 4f, RoomThemes.Service),
                    Area("safe_room", -7.8f, 4f, 0f, 7.8f, RoomThemes.Service),
                    Area("clerk_room", 0f, 4f, 7.8f, 7.8f, RoomThemes.Parlour))
                .Link("study", "anteroom", 0.5f).Link("study", "south_hall", 0f)
                .Link("study", "records_room", 1f).Link("study", "safe_room", -1.75f)
                .Link("study", "clerk_room", 1.75f).Link("south_hall", "anteroom", -5.6f)
                .Link("records_room", "south_hall", -5.6f),
            ["bathroom"] = Plan(
                    Area("bathroom", -3f, -3f, 3.6f, 4f, RoomThemes.Tiled),
                    Area("passage", -3f, -7.8f, 3.6f, -3f, RoomThemes.Service),
                    Area("dressing_room", -7.8f, -7.8f, -3f, 2f, RoomThemes.Parlour),
                    Area("water_closet", -7.8f, 2f, -3f, 7.8f, RoomThemes.Tiled),
                    Area("linen_cupboard", -3f, 4f, 3.6f, 7.8f, RoomThemes.Service),
                    Area("boiler_room", 3.6f, -7.8f, 7.8f, 7.8f, RoomThemes.Service))
                .Link("bathroom", "passage", 0.3f).Link("bathroom", "dressing_room", -0.5f)
                .Link("dressing_room", "water_closet", -5.4f).Link("bathroom", "linen_cupboard", 0f)
                .Link("boiler_room", "passage", -5.4f),
            ["chapel"] = Plan(
                    Area("nave", -3.2f, -7.8f, 3.2f, 7.8f, RoomThemes.Stone),
                    Area("east_porch", 3.2f, -1.6f, 7.8f, 1.6f, RoomThemes.Stone),
                    Area("vestry", 3.2f, 1.6f, 7.8f, 7.8f, RoomThemes.Parlour),
                    Area("bell_room", 3.2f, -7.8f, 7.8f, -1.6f, RoomThemes.Service),
                    Area("candle_passage", -5.2f, -7.8f, -3.2f, 7.8f, RoomThemes.Stone),
                    Area("side_chapel", -7.8f, 0f, -5.2f, 7.8f, RoomThemes.Stone),
                    Area("reliquary", -7.8f, -7.8f, -5.2f, 0f, RoomThemes.Stone))
                .Open("nave", "east_porch").Link("vestry", "east_porch", 5.5f)
                .Link("bell_room", "east_porch", 5.5f).Link("nave", "candle_passage", 5f)
                .Link("nave", "candle_passage", -5f).Link("candle_passage", "side_chapel", 4f)
                .Link("candle_passage", "reliquary", -4f),
        };
    }
}
