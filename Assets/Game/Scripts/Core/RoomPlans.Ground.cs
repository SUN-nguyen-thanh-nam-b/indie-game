using System.Collections.Generic;

namespace Game.Core
{
    public static partial class RoomPlans
    {
        static Dictionary<string, RoomPlan> GroundPlans() => new()
        {
            ["hall"] = Plan(
                    Area("hall", -3f, -7.8f, 3f, 7.8f, RoomThemes.Service),
                    Area("west_corridor", -7.8f, -1.6f, -3f, 1.6f, RoomThemes.Service),
                    Area("east_corridor", 3f, -1.6f, 7.8f, 1.6f, RoomThemes.Service),
                    Area("cloakroom", -7.8f, 1.6f, -3f, 7.8f, RoomThemes.Service),
                    Area("waiting_room", -7.8f, -7.8f, -3f, -1.6f, RoomThemes.Parlour),
                    Area("porter_room", 3f, 1.6f, 7.8f, 7.8f, RoomThemes.Service),
                    Area("boot_room", 3f, -7.8f, 7.8f, -1.6f, RoomThemes.Service))
                .Open("hall", "west_corridor").Open("hall", "east_corridor")
                .Link("cloakroom", "west_corridor", -5.4f).Link("waiting_room", "west_corridor", -5.4f)
                .Link("waiting_room", "hall", -4.5f)
                .Link("porter_room", "east_corridor", 5.4f).Link("boot_room", "east_corridor", 5.4f),
            ["stairs_lower"] = Plan(
                    Area("stair_hall", -3.4f, -7.8f, 3.4f, 7.8f, RoomThemes.Service),
                    Area("under_stair_store", -7.8f, -7.8f, -3.4f, 7.8f, RoomThemes.Service),
                    Area("side_passage", 3.4f, -7.8f, 5.4f, 7.8f, RoomThemes.Service),
                    Area("lamp_room", 5.4f, -7.8f, 7.8f, 7.8f, RoomThemes.Service))
                .Link("stair_hall", "under_stair_store", -5f).Link("stair_hall", "side_passage", -5f)
                .Link("side_passage", "lamp_room", 4f),
            ["parlor"] = Plan(
                    Area("parlor", -3.5f, -4f, 4f, 7.8f, RoomThemes.Parlour),
                    Area("entry_passage", -3.5f, -7.8f, 4f, -4f, RoomThemes.Service),
                    Area("smoking_room", -7.8f, 1f, -3.5f, 7.8f, RoomThemes.Parlour),
                    Area("music_room", -7.8f, -7.8f, -3.5f, 1f, RoomThemes.Parlour),
                    Area("bay_alcove", 4f, 0f, 7.8f, 7.8f, RoomThemes.Parlour),
                    Area("east_passage", 4f, -7.8f, 7.8f, 0f, RoomThemes.Service))
                .Link("parlor", "entry_passage", 0f).Link("parlor", "smoking_room", 4.4f)
                .Link("parlor", "music_room", -1.5f).Open("parlor", "bay_alcove")
                .Link("east_passage", "entry_passage", -6f),
            ["kitchen"] = Plan(
                    Area("kitchen", -3f, -3f, 3.4f, 7.8f, RoomThemes.Tiled),
                    Area("scullery", 3.4f, 2f, 7.8f, 7.8f, RoomThemes.Tiled),
                    Area("service_hall", 3.4f, -3f, 7.8f, 2f, RoomThemes.Service),
                    Area("servants_room", -7.8f, -3f, -3f, 7.8f, RoomThemes.Service),
                    Area("larder", -7.8f, -7.8f, 1f, -3f, RoomThemes.Service),
                    Area("cold_store", 1f, -7.8f, 7.8f, -3f, RoomThemes.Tiled))
                .Link("kitchen", "scullery", 5f).Open("kitchen", "service_hall")
                .Link("kitchen", "servants_room", 2f).Link("kitchen", "larder", -1f)
                .Link("service_hall", "cold_store", 5.6f).Link("cold_store", "larder", -5.4f),
            ["dining_room"] = Plan(
                    Area("dining_room", -4.2f, -4.2f, 4.2f, 7.8f, RoomThemes.Parlour),
                    Area("west_passage", -7.8f, -1.6f, -4.2f, 1.6f, RoomThemes.Service),
                    Area("south_passage", -4.2f, -7.8f, 4.2f, -4.2f, RoomThemes.Service),
                    Area("butlers_pantry", 4.2f, -7.8f, 7.8f, 7.8f, RoomThemes.Service),
                    Area("china_closet", -7.8f, 1.6f, -4.2f, 7.8f, RoomThemes.Service),
                    Area("linen_press", -7.8f, -7.8f, -4.2f, -1.6f, RoomThemes.Service))
                .Open("dining_room", "west_passage").Link("dining_room", "south_passage", 0f)
                .Link("dining_room", "butlers_pantry", 3f).Link("south_passage", "butlers_pantry", -6f)
                .Link("china_closet", "west_passage", -6f).Link("linen_press", "west_passage", -6f),
            ["pantry"] = Plan(
                    Area("pantry", -3f, -7.8f, 3f, 3f, RoomThemes.Service),
                    Area("narrow_passage", -7.8f, 3f, 7.8f, 5f, RoomThemes.Service),
                    Area("root_cellar", -7.8f, 5f, 0f, 7.8f, RoomThemes.Service),
                    Area("wine_store", 0f, 5f, 7.8f, 7.8f, RoomThemes.Service),
                    Area("west_store", -7.8f, -7.8f, -3f, 3f, RoomThemes.Service),
                    Area("east_store", 3f, -7.8f, 7.8f, 3f, RoomThemes.Service))
                .Link("pantry", "narrow_passage", 0f).Link("narrow_passage", "root_cellar", -4f)
                .Link("narrow_passage", "wine_store", 4f).Link("pantry", "west_store", -3f)
                .Link("pantry", "east_store", -3f).Link("west_store", "narrow_passage", -6f),
        };
    }
}
