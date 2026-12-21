using System.Collections.Generic;

namespace Game.Core
{
    public static partial class RoomPlans
    {
        static Dictionary<string, RoomPlan> UpperPlans() => new()
        {
            ["stairs_upper"] = Plan(
                    Area("landing", -3.4f, -7.8f, 3.4f, 7.8f, RoomThemes.Service),
                    Area("west_hall", -7.8f, -2.5f, -3.4f, 2.5f, RoomThemes.Service),
                    Area("east_hall", 3.4f, -2.5f, 7.8f, 2.5f, RoomThemes.Service),
                    Area("linen_room", -7.8f, -7.8f, -3.4f, -2.5f, RoomThemes.Service),
                    Area("maid_closet", -7.8f, 2.5f, -3.4f, 7.8f, RoomThemes.Service),
                    Area("washroom", 3.4f, 2.5f, 7.8f, 7.8f, RoomThemes.Tiled),
                    Area("box_room", 3.4f, -7.8f, 7.8f, -2.5f, RoomThemes.Service))
                .Open("landing", "west_hall").Open("landing", "east_hall")
                .Link("linen_room", "west_hall", -5.6f).Link("maid_closet", "west_hall", -5.6f)
                .Link("washroom", "east_hall", 5.6f).Link("box_room", "east_hall", 5.6f),
            ["gallery"] = Plan(
                    Area("long_gallery", -2.8f, -7.8f, 2.8f, 7.8f, RoomThemes.Parlour),
                    Area("west_corridor", -4.8f, -7.8f, -2.8f, 7.8f, RoomThemes.Parlour),
                    Area("east_corridor", 2.8f, -7.8f, 4.8f, 7.8f, RoomThemes.Parlour),
                    Area("portrait_room", -7.8f, 0f, -4.8f, 7.8f, RoomThemes.Parlour),
                    Area("sculpture_room", -7.8f, -7.8f, -4.8f, 0f, RoomThemes.Parlour),
                    Area("miniature_room", 4.8f, 0f, 7.8f, 7.8f, RoomThemes.Parlour),
                    Area("print_room", 4.8f, -7.8f, 7.8f, 0f, RoomThemes.Parlour))
                .Link("long_gallery", "west_corridor", 6f).Link("long_gallery", "west_corridor", -6f)
                .Link("long_gallery", "east_corridor", 6f).Link("long_gallery", "east_corridor", -6f)
                .Link("west_corridor", "portrait_room", 4f).Link("west_corridor", "sculpture_room", -4f)
                .Link("east_corridor", "miniature_room", 4f).Link("east_corridor", "print_room", -4f),
            ["bedroom"] = Plan(
                    Area("bedroom", -3.5f, -4f, 4f, 4f, RoomThemes.Parlour),
                    Area("east_landing", 4f, -2f, 7.8f, 4f, RoomThemes.Service),
                    Area("south_passage", -3.5f, -7.8f, 4f, -4f, RoomThemes.Service),
                    Area("dressing_room", -3.5f, 4f, 7.8f, 7.8f, RoomThemes.Parlour),
                    Area("small_bath", -7.8f, 2f, -3.5f, 7.8f, RoomThemes.Tiled),
                    Area("sitting_room", -7.8f, -7.8f, -3.5f, 2f, RoomThemes.Parlour),
                    Area("maids_room", 4f, -7.8f, 7.8f, -2f, RoomThemes.Service))
                .Open("bedroom", "east_landing").Link("bedroom", "south_passage", 0f)
                .Link("bedroom", "dressing_room", 1f).Link("bedroom", "sitting_room", -1f)
                .Link("sitting_room", "small_bath", -5.6f).Link("south_passage", "maids_room", -5.9f),
            ["nursery"] = Plan(
                    Area("nursery", -3.5f, -3.5f, 3.5f, 3.5f, RoomThemes.Parlour),
                    Area("entry", -3.5f, -7.8f, 3.5f, -3.5f, RoomThemes.Service),
                    Area("nanny_room", -7.8f, -7.8f, -3.5f, 1f, RoomThemes.Parlour),
                    Area("night_nursery", -7.8f, 1f, -3.5f, 7.8f, RoomThemes.Parlour),
                    Area("toy_store", -3.5f, 3.5f, 7.8f, 7.8f, RoomThemes.Service),
                    Area("schoolroom", 3.5f, -7.8f, 7.8f, 3.5f, RoomThemes.Parlour))
                .Link("nursery", "entry", 0f).Link("nursery", "nanny_room", -1.2f)
                .Link("nanny_room", "night_nursery", -5.6f).Link("nursery", "toy_store", 1.5f)
                .Link("nursery", "schoolroom", 0f),
            ["sewing_room"] = Plan(
                    Area("sewing_room", -7.8f, -3f, 7.8f, 3f, RoomThemes.Parlour),
                    Area("north_hall", -3f, 3f, 3f, 7.8f, RoomThemes.Service),
                    Area("fabric_store", -7.8f, 3f, -3f, 7.8f, RoomThemes.Service),
                    Area("ironing_room", 3f, 3f, 7.8f, 7.8f, RoomThemes.Service),
                    Area("south_passage", -3f, -7.8f, 3f, -3f, RoomThemes.Service),
                    Area("cutting_room", -7.8f, -7.8f, -3f, -3f, RoomThemes.Parlour),
                    Area("fitting_room", 3f, -7.8f, 7.8f, -3f, RoomThemes.Parlour))
                .Open("sewing_room", "north_hall").Link("north_hall", "fabric_store", 5.4f)
                .Link("north_hall", "ironing_room", 5.4f).Link("sewing_room", "south_passage", 0f)
                .Link("sewing_room", "cutting_room", -5.4f).Link("sewing_room", "fitting_room", 5.4f),
        };
    }
}
