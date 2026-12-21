using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public static class ArtMaterials
    {
        public const string MaterialFolder = "Assets/Game/Art/Materials";
        public const string TextureFolder = "Assets/Game/Art/Textures";

        static readonly string[] roles =
        {
            "floor_wood", "floor_tiles", "wall_paper", "wall_plaster", "wood_dark",
            "fabric", "leather", "metal_old", "stone", "paper",
            "wall_paper_red", "wall_paper_green", "wall_paper_navy", "wall_plaster_stained", "window_glow",
        };

        public static IReadOnlyList<string> Roles => roles;

        public static bool IsRole(string name) => roles.Contains(name);

        public static string PathFor(string role) => $"{MaterialFolder}/{role}.mat";

        public static Material Load(string role)
        {
            var material = IsRole(role) ? AssetDatabase.LoadAssetAtPath<Material>(PathFor(role)) : null;
            if (material == null)
            {
                throw new ArgumentException($"No art material for role '{role}'", nameof(role));
            }
            return material;
        }

        public static void Remap(GameObject model)
        {
            foreach (var renderer in model.GetComponentsInChildren<Renderer>(true))
            {
                var materials = renderer.sharedMaterials;
                var changed = false;
                for (var i = 0; i < materials.Length; i++)
                {
                    if (materials[i] != null && IsRole(materials[i].name))
                    {
                        materials[i] = Load(materials[i].name);
                        changed = true;
                    }
                }
                if (changed)
                {
                    renderer.sharedMaterials = materials;
                }
            }
        }
    }
}
