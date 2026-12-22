using System.IO;
using System.Linq;
using Game.Core;
using Game.Editor;
using UnityEditor;
using UnityEngine;

public static class CreateArtMaterials
{
    const int MaxTextureSize = 1024;
    const int LargeTextureSize = 2048;
    const string Peeling = "_peeling";

    static readonly string[] LargeSurfaces = { "wall_damask_red", "wall_damask_green", "wall_damask_navy", "floor_parquet", "rug_medallion_red", "rug_medallion_green" };

    static readonly System.Collections.Generic.Dictionary<string, float> Metallic = new() { ["brass"] = 0.9f };

    const string Glow = "window_glow";

    static readonly System.Collections.Generic.Dictionary<string, float> DustScale = new()
    {
        ["rug_medallion_red"] = 0.35f, ["rug_medallion_green"] = 0.35f, ["carpet_dirty"] = 0.35f,
    };

    static readonly System.Collections.Generic.Dictionary<string, Color> Tints = new()
    {
        ["wall_paper"] = new Color(0.86f, 0.8f, 0.66f),
        ["wall_plaster_stained"] = new Color(0.74f, 0.66f, 0.5f),
        ["brass"] = new Color(0.78f, 0.6f, 0.3f),
        ["fabric_floral"] = new Color(1f, 0.62f, 0.55f),
        ["linen"] = new Color(0.74f, 0.68f, 0.56f),
    };

    static readonly System.Collections.Generic.Dictionary<string, string> TextureSource = new()
    {
        ["wall_plaster_stained"] = "wall_plaster",
        ["brass"] = "metal_old",
    };

    public static string Run()
    {
        Directory.CreateDirectory(ArtMaterials.MaterialFolder);
        var report = "";
        foreach (var role in ArtMaterials.Roles.Where(r => r != Glow))
        {
            var folder = $"{ArtMaterials.TextureFolder}/{(TextureSource.TryGetValue(role, out var source) ? source : role)}";
            var maxSize = LargeSurfaces.Contains(role) ? LargeTextureSize : MaxTextureSize;
            var material = MaterialFor(role, ArtMaterials.HauntedShader);
            var smoothness = SetTextures(material, folder, maxSize);
            material.SetColor("_BaseColor", Tints.TryGetValue(role, out var tint) ? tint : Color.white);
            material.SetFloat("_BumpScale", 1f);
            material.EnableKeyword("_NORMALMAP");
            material.EnableKeyword("_WEAR_VERTEX");
            material.SetFloat("_WearVertex", 1f);
            material.SetFloat("_Metallic", Metallic.TryGetValue(role, out var metallic) ? metallic : 0f);
            Look(material, role, Aging.Light);
            EditorUtility.SetDirty(material);
            Heavy(material, role, Directory.Exists(folder + Peeling) ? folder + Peeling : null, maxSize);
            report += $"{role} smoothness={smoothness:F2}; ";
        }
        WindowGlow();
        AssetDatabase.SaveAssets();
        return report;
    }

    static void WindowGlow()
    {
        var material = MaterialFor(Glow, "Universal Render Pipeline/Lit");
        material.SetColor("_BaseColor", new Color(0.05f, 0.07f, 0.1f));
        material.SetFloat("_Smoothness", 0.85f);
        material.SetFloat("_Metallic", 0f);
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", new Color(0.22f, 0.34f, 0.5f));
        material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeDirectEmission;
        EditorUtility.SetDirty(material);
    }

    static string Find(string folder, string suffix)
    {
        var path = Directory.GetFiles(folder).Select(p => p.Replace('\\', '/')).FirstOrDefault(p => p.EndsWith(suffix));
        if (path == null)
        {
            throw new FileNotFoundException($"{folder}: missing *{suffix}; run tools/art/fetch_cc0_textures.py, fetch_polyhaven.py, tools/blender/paint_damask.py or paint_decay.py");
        }
        return path;
    }

    static void Import(string path, TextureImporterType type, bool srgb, int maxSize)
    {
        AssetDatabase.ImportAsset(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = type;
        importer.sRGBTexture = srgb;
        importer.maxTextureSize = maxSize;
        importer.mipmapEnabled = true;
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.SaveAndReimport();
    }

    static float MeanRoughness(string path)
    {
        var texture = new Texture2D(2, 2);
        texture.LoadImage(File.ReadAllBytes(path));
        var pixels = texture.GetPixels32();
        Object.DestroyImmediate(texture);
        var sum = 0L;
        for (var i = 0; i < pixels.Length; i++)
        {
            sum += pixels[i].r;
        }
        return sum / (pixels.Length * 255f);
    }

    static float SetTextures(Material material, string folder, int maxSize)
    {
        var color = Find(folder, "_Color.jpg");
        var normal = Find(folder, "_NormalGL.jpg");
        var roughness = Find(folder, "_Roughness.jpg");
        Import(color, TextureImporterType.Default, true, maxSize);
        Import(normal, TextureImporterType.NormalMap, false, maxSize);
        Import(roughness, TextureImporterType.Default, false, maxSize);
        var smoothness = 1f - MeanRoughness(roughness);
        material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(color));
        material.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(normal));
        material.SetFloat("_Smoothness", smoothness);
        return smoothness;
    }

    static void Heavy(Material light, string role, string peelingFolder, int maxSize)
    {
        var heavy = MaterialAt(ArtMaterials.PathFor(role, Aging.Heavy), ArtMaterials.HauntedShader);
        heavy.CopyPropertiesFromMaterial(light);
        heavy.shaderKeywords = light.shaderKeywords;
        if (peelingFolder != null)
        {
            SetTextures(heavy, peelingFolder, maxSize);
        }
        Look(heavy, role, Aging.Heavy);
        EditorUtility.SetDirty(heavy);
    }

    static void Look(Material material, string role, Aging aging)
    {
        HauntedLook.Apply(material, aging);
        if (DustScale.TryGetValue(role, out var scale))
        {
            material.SetFloat("_Dust", material.GetFloat("_Dust") * scale);
        }
    }

    static Material MaterialFor(string role, string shader) => MaterialAt(ArtMaterials.PathFor(role), shader);

    static Material MaterialAt(string path, string shaderName)
    {
        var shader = Shader.Find(shaderName);
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null)
        {
            material.shader = shader;
            return material;
        }
        material = new Material(shader) { name = System.IO.Path.GetFileNameWithoutExtension(path) };
        AssetDatabase.CreateAsset(material, path);
        return material;
    }
}
