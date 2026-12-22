using System.Collections.Generic;

namespace Game.Core
{
    static partial class RoomDressingLayouts
    {
        static Dictionary<string, RoomFurnisher> BothFloorRooms() => new()
        {
            ["library"] = Room("library")
                .Add(Wrap("bookshelf", "library", "manuscript_room", W, 0f)).Add(At("armchair_01", -3.8f, 7.4f, 180f))
                .Add(At("floor_lamp", -3.05f, 7.55f, 0f)).Add(Rug(6f, -5f, 90f, "rug_medallion_green")).Add(Painting("library", "library", E, 5.31f))
                .RowFromEnd("library", N, "bookcase", "bookcase").Row("library", W, "bookcase", "bookcase", "vintage_grandfather_clock_01")
                .RowFromEnd("library", E, "bookcase", "bookcase").Row("library", S, "bookcase", "pedestal+marble_bust_01", "side_table+book_stack")
                .Webs("library", 2).Scatter("library", "book_stack", "book_stack", "scattered_papers", "letters")
                .Row("south_stacks", S, "bookcase").RowFromEnd("south_stacks", S, "bookcase").Webs("south_stacks", 1).Scatter("south_stacks", "book_stack")
                .Webs("east_nook", 2).Painting("east_nook", N)
                .Row("archive", N, "shelf_unit+book_stack").Window("archive", N).Webs("archive", 1)
                .Scatter("archive", "scattered_papers", "book_stack")
                .Row("map_room", E, "shelf_unit+letters").Row("map_room", S, "bookcase").Window("map_room", E).Webs("map_room", 1)
                .Scatter("map_room", "scattered_papers")
                .Row("manuscript_room", N, "side_table+candles").Window("manuscript_room", N)
                .Webs("manuscript_room", 1).Scatter("manuscript_room", "scattered_papers", "letters")
                .Row("west_nook", W, "bookcase", "wingback_chair").Row("west_nook", S, "bookcase").Window("west_nook", W)
                .Webs("west_nook", 1).Scatter("west_nook", "book_stack"),
            ["study"] = Room("study")
                .Add(Wall("armchair_01", "study", "anteroom", N, -1.55f)).Add(Wall("floor_lamp", "study", "anteroom", N, -0.6f))
                .Add(Wall("side_table", "study", "anteroom", N, 1.6f)).Add(Lamp("study", "anteroom", N, 1.6f, 0.6f))
                .Add(Rug(3.94f, 5.94f, 0f)).Add(Painting("study", "study", W, -2.75f))
                .Row("study", W, "bookcase").Row("study", E, "bookcase").Row("study", N, "bookcase")
                .Row("study", S, "side_table+letters", "pedestal+antique_ceramic_vase_01").Webs("study", 2).Scatter("study", "scattered_papers", "letters", "book_stack", "sheeted_chair")
                .Row("anteroom", S, "coat_rack").Row("anteroom", W, "vintage_grandfather_clock_01").Window("anteroom", W)
                .Webs("anteroom", 1).Scatter("anteroom", "letters")
                .Row("south_hall", S, "bookcase", "shelf_unit+letters").Row("south_hall", N, "pedestal+marble_bust_01").Window("south_hall", S)
                .Webs("south_hall", 2).Scatter("south_hall", "scattered_papers")
                .Row("records_room", S, "shelf_unit+letters", "shelf_unit+book_stack").RowFromEnd("records_room", N, "shelf_unit")
                .Window("records_room", E).Webs("records_room", 2).Scatter("records_room", "scattered_papers", "letters")
                .Row("safe_room", N, "shelf_unit+letters", "crate_stack").Window("safe_room", N, true).Webs("safe_room", 1)
                .Scatter("safe_room", "letters", "broken_frame")
                .Row("clerk_room", E, "shelf_unit+letters").Window("clerk_room", E).Webs("clerk_room", 1).Scatter("clerk_room", "scattered_papers"),
            ["bathroom"] = Room("bathroom")
                .Add(Wall("bathtub", "bathroom", "bathroom", E, 2f)).Add(Wall("side_table", "bathroom", "dressing_room", S, 0f), "bottles")
                .Add(Painting("bathroom", "water_closet", N, 0f))
                .Row("bathroom", N, "washstand", "vanity").Row("bathroom", S, "standing_mirror").Webs("bathroom", 2)
                .Scatter("bathroom", "bottles", "jars", "fabric_rolls")
                .Row("passage", W, "coat_rack", "shelf_unit+bottles").Window("passage", S).Painting("passage", N).Webs("passage", 1)
                .Row("dressing_room", W, "vanity", "standing_mirror").Row("dressing_room", S, "dress_form", "coat_rack")
                .Window("dressing_room", W).Webs("dressing_room", 1).Scatter("dressing_room", "fabric_rolls", "letters")
                .Row("water_closet", W, "toilet", "washstand").Window("water_closet", W).Webs("water_closet", 1).Scatter("water_closet", "bottles")
                .Row("linen_cupboard", E, "shelf_unit+fabric_rolls").Row("linen_cupboard", W, "shelf_unit+fabric_rolls")
                .Webs("linen_cupboard", 1).Scatter("linen_cupboard", "fabric_rolls")
                .RowFromEnd("boiler_room", E, "crate_stack", "shelf_unit+bottles").Row("boiler_room", W, "crate_stack", "sheeted_chair")
                .Row("boiler_room", N, "shelf_unit+jars").Window("boiler_room", E, true).Webs("boiler_room", 2)
                .Scatter("boiler_room", "broken_frame", "bottles", "fabric_rolls"),
            ["chapel"] = Room("chapel")
                .Add(Wall("altar", "chapel", "side_chapel", N, 0f), "candles", "candelabra", "candles")
                .Add(At("pew", -1.9f, 3.5f, 0f)).Add(At("pew", 1.9f, 3.5f, 0f)).Add(At("pew", -1.9f, -3.5f, 0f)).Add(At("pew", 1.9f, -3.5f, 0f))
                .Add(Painting("chapel", "nave", W, 0f))
                .Row("nave", N, "pedestal+brass_vase_02").RowFromEnd("nave", N, "pedestal+marble_bust_01").Row("nave", S, "pedestal+antique_ceramic_vase_01").RowFromEnd("nave", S, "pedestal+marble_bust_01")
                .Window("nave", N).Window("nave", S, true).Webs("nave", 2).Scatter("nave", "candles", "candles", "candelabra", "scattered_papers")
                .Webs("east_porch", 2).Painting("east_porch", N)
                .Row("vestry", W, "coat_rack", "standing_mirror", "shelf_unit+candles").Window("vestry", E).Webs("vestry", 1).Scatter("vestry", "letters")
                .Row("bell_room", W, "crate_stack", "shelf_unit+candles").Row("bell_room", E, "sheeted_chair").Window("bell_room", S, true)
                .Webs("bell_room", 1).Scatter("bell_room", "broken_frame")
                .Painting("candle_passage", W).Webs("candle_passage", 2).Scatter("candle_passage", "candles", "candles", "candelabra")
                .Window("side_chapel", W).Webs("side_chapel", 1).Scatter("side_chapel", "candles")
                .Row("reliquary", S, "shelf_unit+jars").Window("reliquary", W, true).Webs("reliquary", 1).Scatter("reliquary", "candles", "broken_frame"),
        };
    }
}
