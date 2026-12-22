using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    public static class PropCovers
    {
        static readonly Dictionary<string, (string host, Vector3 offset)> Covers = new()
        {
            ["tablecloth_square"] = ("side_table", new Vector3(-0.014f, 0.351f, 0.003f)),
            ["tablecloth_round"] = ("side_table_b", new Vector3(0f, 0.366f, 0.002f)),
            ["tablecloth_small"] = ("side_table_tall_01", new Vector3(-0.002f, 0.464f, 0.003f)),
            ["table_runner"] = ("classicconsole_01", new Vector3(-0.01f, 0.62f, 0.043f)),
            ["pillows_sofa"] = ("sofa_01", new Vector3(-0.009f, 0.366f, -0.114f)),
            ["throw_armchair"] = ("armchair_01", new Vector3(0.167f, 0.442f, -0.237f)),
            ["throw_rockingchair"] = ("rockingchair_01", new Vector3(-0.104f, 0.496f, -0.188f)),
        };

        public static bool Has(string cover) => Covers.ContainsKey(cover);

        public static (string host, Vector3 offset) Of(string cover) => Covers[cover];
    }
}
