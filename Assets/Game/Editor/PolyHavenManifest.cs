using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Game.Editor
{
    // Reads tools/art/polyhaven_assets.json and the per-model materials.json written by tools/blender/import_polyhaven.py.
    public static class PolyHavenManifest
    {
        public const string ManifestPath = "tools/art/polyhaven_assets.json";
        public const string TextureFolder = "Assets/Game/Art/Textures/polyhaven";

        [Serializable]
        public class Entry
        {
            public string id, kind, res, role, prop, group, use;
        }

        [Serializable]
        public class MaterialMaps
        {
            public string name, color, normal, mask;
            public float[] tint;
            public float alpha;
        }

        [Serializable]
        class EntryList
        {
            public Entry[] items;
        }

        [Serializable]
        class MaterialList
        {
            public MaterialMaps[] materials;
        }

        public static IReadOnlyList<Entry> All() =>
            JsonUtility.FromJson<EntryList>("{\"items\":" + File.ReadAllText(ManifestPath) + "}").items;

        public static IEnumerable<Entry> Models() => All().Where(e => e.kind == "model");

        public static string FolderOf(Entry entry) => $"{TextureFolder}/{entry.id}";

        public static IReadOnlyList<MaterialMaps> MaterialsOf(Entry entry) =>
            JsonUtility.FromJson<MaterialList>(File.ReadAllText($"{FolderOf(entry)}/materials.json")).materials;
    }
}
