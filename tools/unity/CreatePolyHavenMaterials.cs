using System.IO;
using Game.Core;
using Game.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// Builds the ph_* HauntedLit materials (light and heavy) from the materials.json files that
// tools/blender/import_polyhaven.py writes; run after CreateArtMaterials.
public static class CreatePolyHavenMaterials
{
    public static string Run()
    {
        var count = 0;
        foreach (var entry in PolyHavenManifest.Models())
        {
            var folder = PolyHavenManifest.FolderOf(entry);
            var maxSize = entry.group == "hero" ? 2048 : 1024;
            foreach (var maps in PolyHavenManifest.MaterialsOf(entry))
            {
                var light = MaterialAt(ArtMaterials.PathFor(maps.name));
                Build(light, maps, folder, maxSize);
                HauntedLook.Apply(light, Aging.Light);
                EditorUtility.SetDirty(light);
                var heavy = MaterialAt(ArtMaterials.PathFor(maps.name, Aging.Heavy));
                heavy.CopyPropertiesFromMaterial(light);
                heavy.shaderKeywords = light.shaderKeywords;
                heavy.renderQueue = light.renderQueue;
                heavy.SetOverrideTag("RenderType", light.GetTag("RenderType", false));
                heavy.SetShaderPassEnabled("ShadowCaster", light.GetShaderPassEnabled("ShadowCaster"));
                HauntedLook.Apply(heavy, Aging.Heavy);
                EditorUtility.SetDirty(heavy);
                count++;
            }
        }
        AssetDatabase.SaveAssets();
        return $"{count} Poly Haven materials";
    }

    static void Build(Material material, PolyHavenManifest.MaterialMaps maps, string folder, int maxSize)
    {
        material.shaderKeywords = new string[0];
        material.SetTexture("_BaseMap", !string.IsNullOrEmpty(maps.color) ? Import($"{folder}/{maps.color}", TextureImporterType.Default, true, maxSize) : null);
        material.SetColor("_BaseColor", maps.tint is { Length: 3 } ? new Color(maps.tint[0], maps.tint[1], maps.tint[2]) : Color.white);
        if (!string.IsNullOrEmpty(maps.normal))
        {
            material.SetTexture("_BumpMap", Import($"{folder}/{maps.normal}", TextureImporterType.NormalMap, false, maxSize));
            material.SetFloat("_BumpScale", 1f);
            material.EnableKeyword("_NORMALMAP");
        }
        var mask = Import($"{folder}/{maps.mask}", TextureImporterType.Default, false, maxSize);
        material.SetTexture("_MetallicGlossMap", mask);
        material.EnableKeyword("_METALLICSPECGLOSSMAP");
        material.SetTexture("_OcclusionMap", mask);
        material.SetFloat("_OcclusionStrength", 1f);
        material.EnableKeyword("_OCCLUSIONMAP");
        material.SetFloat("_Smoothness", 1f);
        material.SetFloat("_Metallic", 1f);
        if (maps.alpha > 0f)
        {
            Transparent(material, maps.alpha);
        }
        else
        {
            Opaque(material);
        }
    }

    static void Transparent(Material material, float alpha)
    {
        var color = material.GetColor("_BaseColor");
        material.SetColor("_BaseColor", new Color(color.r, color.g, color.b, alpha));
        material.SetFloat("_Surface", 1f);
        material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
        material.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
        material.SetFloat("_ZWrite", 0f);
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.SetOverrideTag("RenderType", "Transparent");
        material.renderQueue = (int)RenderQueue.Transparent;
        material.SetShaderPassEnabled("ShadowCaster", false);
    }

    static void Opaque(Material material)
    {
        material.SetFloat("_Surface", 0f);
        material.SetFloat("_SrcBlend", (float)BlendMode.One);
        material.SetFloat("_DstBlend", (float)BlendMode.Zero);
        material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
        material.SetFloat("_DstBlendAlpha", (float)BlendMode.Zero);
        material.SetFloat("_ZWrite", 1f);
        material.SetOverrideTag("RenderType", "Opaque");
        material.renderQueue = -1;
        material.SetShaderPassEnabled("ShadowCaster", true);
    }

    static Texture2D Import(string path, TextureImporterType type, bool srgb, int maxSize)
    {
        AssetDatabase.ImportAsset(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer == null)
        {
            throw new FileNotFoundException($"{path}: run blender -b -P tools/blender/import_polyhaven.py first");
        }
        importer.textureType = type;
        importer.sRGBTexture = srgb;
        importer.maxTextureSize = maxSize;
        importer.mipmapEnabled = true;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static Material MaterialAt(string path)
    {
        var shader = Shader.Find(ArtMaterials.HauntedShader);
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null)
        {
            material.shader = shader;
            return material;
        }
        material = new Material(shader) { name = Path.GetFileNameWithoutExtension(path) };
        AssetDatabase.CreateAsset(material, path);
        return material;
    }
}
