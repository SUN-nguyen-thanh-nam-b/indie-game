using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Core
{
    public static partial class PropSizes
    {
        static readonly Dictionary<string, Vector3> Sizes = new()
        {
            ["bed"] = new Vector3(1.61f, 1.06f, 2.1f),
            ["dining_table"] = new Vector3(2.4f, 0.763f, 1f),
            ["chair"] = new Vector3(0.45f, 0.959f, 0.446f),
            ["side_table"] = new Vector3(0.5f, 0.601f, 0.5f),
            ["floor_lamp"] = new Vector3(0.416f, 1.629f, 0.416f),
            ["stove"] = new Vector3(0.8f, 1.056f, 0.652f),
            ["bathtub"] = new Vector3(1.7f, 0.783f, 0.79f),
            ["pew"] = new Vector3(2.415f, 1.06f, 0.66f),
            ["altar"] = new Vector3(1.62f, 0.972f, 0.726f),
            ["crib"] = new Vector3(1.299f, 1.031f, 0.7f),
            ["sewing_table"] = new Vector3(1f, 1.075f, 0.55f),
            ["painting_frame"] = new Vector3(1f, 0.856f, 0.068f),
            ["fireplace"] = new Vector3(1.6f, 1.295f, 0.5f),
            ["rug_medallion_red"] = new Vector3(3.18f, 0.047f, 2.003f),
            ["rug_medallion_green"] = new Vector3(2.38f, 0.047f, 1.501f),
            ["runner_carpet"] = new Vector3(2.979f, 0.048f, 0.801f),
            ["tablecloth_square"] = new Vector3(0.577f, 0.261f, 0.553f),
            ["tablecloth_round"] = new Vector3(0.554f, 0.307f, 0.562f),
            ["tablecloth_small"] = new Vector3(0.38f, 0.309f, 0.395f),
            ["table_runner"] = new Vector3(1.393f, 0.349f, 0.373f),
            ["pillows_sofa"] = new Vector3(1.337f, 0.402f, 0.24f),
            ["throw_armchair"] = new Vector3(0.492f, 0.616f, 0.336f),
            ["throw_rockingchair"] = new Vector3(0.334f, 0.509f, 0.162f),
            ["sheeted_sofa"] = new Vector3(2.178f, 0.799f, 0.859f),
            ["sheeted_armchair"] = new Vector3(1.154f, 1.071f, 1.108f),
            ["sheeted_piano"] = new Vector3(1.821f, 1.344f, 0.847f),
            ["sheeted_mirror"] = new Vector3(0.822f, 0.954f, 0.063f),
            ["kitchen_counter"] = new Vector3(3.68f, 1.04f, 0.52f),
            ["bookshelf"] = new Vector3(5.5f, 2f, 0.53f),
            ["wingback_chair"] = new Vector3(0.824f, 1.204f, 0.796f),
            ["upright_piano"] = new Vector3(1.5f, 1.322f, 0.601f),
            ["bookcase"] = new Vector3(1.2f, 1.988f, 0.446f),
            ["standing_mirror"] = new Vector3(0.717f, 1.781f, 0.46f),
            ["coat_rack"] = new Vector3(0.494f, 1.865f, 0.483f),
            ["washstand"] = new Vector3(0.928f, 0.942f, 0.485f),
            ["vanity"] = new Vector3(1.1f, 1.489f, 0.48f),
            ["toilet"] = new Vector3(0.46f, 0.98f, 0.66f),
            ["rocking_horse"] = new Vector3(1.153f, 1.032f, 0.33f),
            ["dress_form"] = new Vector3(0.394f, 1.601f, 0.376f),
            ["ironing_board"] = new Vector3(1.3f, 0.989f, 0.36f),
            ["shelf_unit"] = new Vector3(1f, 1.802f, 0.422f),
            ["crate_stack"] = new Vector3(1.008f, 1.175f, 0.71f),
            ["pedestal"] = new Vector3(0.36f, 1.1f, 0.36f),
            ["potted_palm"] = new Vector3(0.841f, 1.278f, 0.651f),
            ["sheeted_chair"] = new Vector3(0.68f, 0.951f, 0.672f),
            ["book_stack"] = new Vector3(0.324f, 0.25f, 0.257f),
            ["books_row"] = new Vector3(0.56f, 0.26f, 0.19f),
            ["scattered_papers"] = new Vector3(0.838f, 0.066f, 0.647f),
            ["candles"] = new Vector3(0.244f, 0.267f, 0.173f),
            ["candelabra"] = new Vector3(0.297f, 0.488f, 0.13f),
            ["bottles"] = new Vector3(0.303f, 0.32f, 0.153f),
            ["plate_stack"] = new Vector3(0.286f, 0.154f, 0.28f),
            ["fabric_rolls"] = new Vector3(0.92f, 0.3f, 0.45f),
            ["toy_blocks"] = new Vector3(0.476f, 0.15f, 0.376f),
            ["cobweb"] = new Vector3(0.583f, 0.552f, 0.583f),
            ["broken_frame"] = new Vector3(0.752f, 0.042f, 0.643f),
            ["letters"] = new Vector3(0.371f, 0.048f, 0.382f),
            ["jars"] = new Vector3(0.355f, 0.244f, 0.205f),
            ["fake_window"] = new Vector3(1.265f, 1.915f, 0.168f),
            ["fake_window_torn"] = new Vector3(1.243f, 1.915f, 0.203f),
            ["boarded_window"] = new Vector3(1.1f, 1.8f, 0.138f),
            ["porcelain_doll"] = new Vector3(0.2f, 0.35f, 0.34f),
            ["music_box"] = new Vector3(0.23f, 0.23f, 0.18f),
            ["doll_pram"] = new Vector3(0.93f, 0.86f, 0.43f),
            ["pull_horse"] = new Vector3(0.4f, 0.44f, 0.17f),
            ["dollhouse"] = new Vector3(0.82f, 1.02f, 0.46f),
            ["toy_drum"] = new Vector3(0.24f, 0.15f, 0.24f),
            ["spinning_top"] = new Vector3(0.1f, 0.12f, 0.1f),
            ["child_chair"] = new Vector3(0.3f, 0.6f, 0.29f),
            ["fire_screen"] = new Vector3(0.71f, 0.87f, 0.24f),
            ["coal_scuttle"] = new Vector3(0.34f, 0.47f, 0.34f),
            ["fire_irons"] = new Vector3(0.23f, 0.73f, 0.2f),
            ["gramophone"] = new Vector3(0.4f, 0.55f, 0.51f),
            ["chair_b"] = new Vector3(0.45f, 0.95f, 0.45f),
            ["chair_c"] = new Vector3(0.45f, 1.01f, 0.44f),
            ["side_table_b"] = new Vector3(0.51f, 0.66f, 0.51f),
            ["painting_frame_b"] = new Vector3(0.47f, 0.67f, 0.06f),
            ["painting_frame_c"] = new Vector3(1.2f, 0.6f, 0.06f),
            ["candles_b"] = new Vector3(0.17f, 0.22f, 0.14f),
            ["candles_c"] = new Vector3(0.3f, 0.16f, 0.24f),
            ["birdcage_stand"] = new Vector3(0.41f, 1.67f, 0.4f),
            ["cobweb_span"] = new Vector3(1.2f, 0.71f, 1.2f),
            ["cobweb_drape"] = new Vector3(0.57f, 0.5f, 0.44f),
            ["mould_patch_a"] = new Vector3(0.56f, 0.64f, 0.01f),
            ["mould_patch_b"] = new Vector3(1.01f, 0.81f, 0.01f),
            ["mould_patch_c"] = new Vector3(1.18f, 0.01f, 0.89f),
            ["vine"] = new Vector3(0.95f, 1.19f, 0.07f),
            ["weed_tuft"] = new Vector3(0.23f, 0.34f, 0.18f),
            ["root"] = new Vector3(0.5f, 0.82f, 0.3f),
            ["moss_patch"] = new Vector3(1.04f, 0.06f, 0.21f),
            ["dirt_pile"] = new Vector3(0.899f, 0.206f, 0.817f),
            ["sand_pile"] = new Vector3(0.84f, 0.206f, 0.84f),
            ["dirt_patch"] = new Vector3(1.072f, 0.042f, 1.1f),
            ["coal_spill"] = new Vector3(0.659f, 0.068f, 0.728f),
            ["sack_torn"] = new Vector3(0.622f, 0.244f, 0.751f),
            ["plaster_chunks"] = new Vector3(0.647f, 0.044f, 0.64f),
            ["broken_planks"] = new Vector3(1.061f, 0.092f, 0.8f),
            ["broken_crockery"] = new Vector3(0.432f, 0.06f, 0.375f),
            ["dead_leaves"] = new Vector3(0.714f, 0.037f, 0.617f),
            ["sack_full"] = new Vector3(0.498f, 0.74f, 0.397f),
            ["sack_slumped"] = new Vector3(0.626f, 0.43f, 0.459f),
            ["sack_stack"] = new Vector3(1.242f, 0.59f, 0.474f),
            ["rubble_pile"] = new Vector3(1.033f, 0.301f, 1f),
            ["fallen_beam"] = new Vector3(2.444f, 1.257f, 0.365f),
            ["chair_toppled"] = new Vector3(0.959f, 0.45f, 0.446f),
            ["stool_toppled"] = new Vector3(0.52f, 0.357f, 0.34f),
        };

        static readonly HashSet<string> Clutter = new()
        {
            "book_stack",
            "books_row",
            "scattered_papers",
            "candles",
            "candelabra",
            "bottles",
            "plate_stack",
            "fabric_rolls",
            "toy_blocks",
            "broken_frame",
            "letters",
            "jars",
            "porcelain_doll",
            "music_box",
            "pull_horse",
            "toy_drum",
            "spinning_top",
            "coal_scuttle",
            "fire_irons",
            "gramophone",
            "candles_b",
            "candles_c",
            "dirt_pile", "sand_pile", "dirt_patch", "coal_spill", "sack_torn",
            "plaster_chunks", "broken_planks", "broken_crockery", "dead_leaves",
        };

        public const string DressingGroup = "dressing";

        static readonly HashSet<string> Dressing = new()
        {
            "cobweb", "cobweb_span", "cobweb_drape", "mould_patch_a", "mould_patch_b", "mould_patch_c", "vine", "weed_tuft", "root", "moss_patch",
        };

        static readonly HashSet<string> Windows = new() { "fake_window", "fake_window_torn", "boarded_window" };

        public const string CoverGroup = "cover";

        static readonly HashSet<string> Covers = new()
        {
            "tablecloth_square", "tablecloth_round", "tablecloth_small", "table_runner", "pillows_sofa",
            "throw_armchair", "throw_rockingchair",
        };

        public static bool IsWindow(string prop) => Windows.Contains(prop);

        public static bool IsDressing(string prop) => Has(prop) && (Group(prop) == DressingGroup || IsWindow(prop));

        public static IEnumerable<string> Names => Sizes.Keys.Concat(PolyHaven.Keys);

        public static bool Has(string prop) => prop != null && (Sizes.ContainsKey(prop) || PolyHaven.ContainsKey(prop));

        public static bool IsPolyHaven(string prop) => prop != null && PolyHaven.ContainsKey(prop);

        public static string Group(string prop) =>
            IsPolyHaven(prop) ? PolyHaven[prop].group
            : Clutter.Contains(prop) ? "clutter"
            : Dressing.Contains(prop) ? DressingGroup
            : Covers.Contains(prop) ? CoverGroup
            : Has(prop) ? "solid" : throw Unknown(prop);

        public static bool IsClutter(string prop) => Has(prop) && Group(prop) == "clutter";

        public static Vector3 Of(string prop) =>
            Sizes.TryGetValue(prop ?? "", out var size) ? size : IsPolyHaven(prop) ? PolyHaven[prop].size : throw Unknown(prop);

        static ArgumentException Unknown(string prop) => new($"Unknown prop '{prop}'", nameof(prop));
    }
}
