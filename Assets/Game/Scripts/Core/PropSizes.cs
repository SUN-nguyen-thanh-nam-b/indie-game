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
            ["bed"] = new Vector3(1.6f, 1f, 2.1f),
            ["armchair"] = new Vector3(0.8f, 0.95f, 0.8f),
            ["dining_table"] = new Vector3(2.4f, 0.76f, 1f),
            ["chair"] = new Vector3(0.45f, 0.95f, 0.45f),
            ["side_table"] = new Vector3(0.5f, 0.6f, 0.5f),
            ["floor_lamp"] = new Vector3(0.4f, 1.6f, 0.4f),
            ["table_lamp"] = new Vector3(0.25f, 0.45f, 0.25f),
            ["stove"] = new Vector3(0.8f, 0.9f, 0.65f),
            ["bathtub"] = new Vector3(1.7f, 0.6f, 0.8f),
            ["pew"] = new Vector3(2.4f, 0.95f, 0.6f),
            ["altar"] = new Vector3(1.6f, 1f, 0.7f),
            ["crib"] = new Vector3(1.3f, 1f, 0.7f),
            ["rocking_chair"] = new Vector3(0.6f, 1.05f, 0.9f),
            ["sewing_table"] = new Vector3(1f, 1.06f, 0.55f),
            ["painting_frame"] = new Vector3(1f, 0.8f, 0.05f),
            ["fireplace"] = new Vector3(1.6f, 1.3f, 0.5f),
            ["rug"] = new Vector3(3f, 0.01f, 2f),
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
            ["sheeted_piano"] = new Vector3(1.926f, 1.312f, 0.887f),
            ["sheeted_mirror"] = new Vector3(0.822f, 0.954f, 0.063f),
            ["kitchen_counter"] = new Vector3(3.68f, 1.04f, 0.52f),
            ["bookshelf"] = new Vector3(5.48f, 2f, 0.5f),
            ["sofa"] = new Vector3(1.9f, 0.9f, 0.85f),
            ["wingback_chair"] = new Vector3(0.85f, 1.2f, 0.85f),
            ["grandfather_clock"] = new Vector3(0.55f, 2.1f, 0.35f),
            ["upright_piano"] = new Vector3(1.5f, 1.3f, 0.6f),
            ["bookcase"] = new Vector3(1.2f, 2f, 0.4f),
            ["standing_mirror"] = new Vector3(0.71f, 1.8f, 0.5f),
            ["coat_rack"] = new Vector3(0.5f, 1.85f, 0.5f),
            ["washstand"] = new Vector3(0.9f, 0.95f, 0.5f),
            ["vanity"] = new Vector3(1.1f, 1.5f, 0.5f),
            ["toilet"] = new Vector3(0.5f, 1f, 0.65f),
            ["rocking_horse"] = new Vector3(1.1f, 0.9f, 0.4f),
            ["dress_form"] = new Vector3(0.45f, 1.6f, 0.45f),
            ["ironing_board"] = new Vector3(1.3f, 0.86f, 0.4f),
            ["shelf_unit"] = new Vector3(1f, 1.8f, 0.4f),
            ["crate_stack"] = new Vector3(1f, 1.2f, 0.71f),
            ["pedestal_bust"] = new Vector3(0.4f, 1.6f, 0.4f),
            ["potted_palm"] = new Vector3(0.8f, 1.7f, 0.8f),
            ["covered_chair"] = new Vector3(0.75f, 1f, 0.75f),
            ["book_stack"] = new Vector3(0.3f, 0.25f, 0.22f),
            ["books_row"] = new Vector3(0.58f, 0.28f, 0.2f),
            ["scattered_papers"] = new Vector3(0.8f, 0.02f, 0.61f),
            ["candles"] = new Vector3(0.25f, 0.25f, 0.18f),
            ["candelabra"] = new Vector3(0.35f, 0.5f, 0.12f),
            ["bottles"] = new Vector3(0.3f, 0.32f, 0.15f),
            ["tea_set"] = new Vector3(0.45f, 0.18f, 0.3f),
            ["plate_stack"] = new Vector3(0.28f, 0.12f, 0.28f),
            ["fabric_rolls"] = new Vector3(0.9f, 0.3f, 0.45f),
            ["toy_blocks"] = new Vector3(0.46f, 0.15f, 0.36f),
            ["cobweb"] = new Vector3(0.6f, 0.6f, 0.6f),
            ["broken_frame"] = new Vector3(0.7f, 0.05f, 0.55f),
            ["letters"] = new Vector3(0.35f, 0.03f, 0.37f),
            ["jars"] = new Vector3(0.35f, 0.25f, 0.2f),
            ["fake_window"] = new Vector3(1.265f, 1.915f, 0.168f),
            ["fake_window_torn"] = new Vector3(1.243f, 1.915f, 0.203f),
            ["boarded_window"] = new Vector3(1.11f, 1.8f, 0.12f),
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
        };

        static readonly HashSet<string> Clutter = new()
        {
            "book_stack",
            "books_row",
            "scattered_papers",
            "candles",
            "candelabra",
            "bottles",
            "tea_set",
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
