using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public static class ArtMaterials
    {
        public const string MaterialFolder = "Assets/Game/Art/Materials";
        public const string TextureFolder = "Assets/Game/Art/Textures";
        public const string HauntedShader = "Game/HauntedLit";

        static readonly string[] roles =
        {
            "floor_wood", "floor_tiles", "wall_paper", "wall_plaster", "wood_dark",
            "fabric", "leather", "metal_old", "stone", "paper",
            "wall_plaster_stained", "window_glow",
            "wall_damask_red", "wall_damask_green", "wall_damask_navy",
            "floor_parquet", "fabric_velvet", "fabric_jacquard", "brass", "porcelain",
            "linen", "fabric_floral", "carpet_dirty", "wool_herringbone", "rug_medallion_red", "rug_medallion_green",
            "burlap", "soil", "sand", "rubble",
        };

        public static IReadOnlyList<string> Roles => roles;

        public static bool IsRole(string name) => roles.Contains(name);

        public static string PathFor(string role) => $"{MaterialFolder}/{role}.mat";

        public const string HeavySuffix = "_heavy";
        const string Glow = "window_glow";
        const string AssetPrefix = "ph_";

        public static bool IsAssetMaterial(string name) => name.StartsWith(AssetPrefix);

        public static string PathFor(string name, Aging aging) =>
            aging == Aging.Heavy && name != Glow ? $"{MaterialFolder}/{name}{HeavySuffix}.mat" : PathFor(name);

        public static Material Load(string name, Aging aging = Aging.Light)
        {
            var material = IsRole(name) || IsAssetMaterial(name) ? AssetDatabase.LoadAssetAtPath<Material>(PathFor(name, aging)) : null;
            if (material == null)
            {
                throw new ArgumentException($"No art material for '{name}' ({aging})", nameof(name));
            }
            return material;
        }

        public static Material HeavyOf(Material light)
        {
            if (light == null || light.shader.name != HauntedShader || light.name.EndsWith(HeavySuffix))
            {
                return light;
            }
            return AssetDatabase.LoadAssetAtPath<Material>(PathFor(light.name, Aging.Heavy)) ?? light;
        }

        public static void Remap(GameObject model, Aging aging = Aging.Light)
        {
            foreach (var renderer in model.GetComponentsInChildren<Renderer>(true))
            {
                var materials = renderer.sharedMaterials;
                var changed = false;
                for (var i = 0; i < materials.Length; i++)
                {
                    if (materials[i] != null && (IsRole(materials[i].name) || IsAssetMaterial(materials[i].name)))
                    {
                        materials[i] = Load(materials[i].name, aging);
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
