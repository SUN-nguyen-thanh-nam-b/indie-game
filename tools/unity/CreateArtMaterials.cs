using System.IO;
using System.Linq;
using Game.Core;
using Game.Editor;
using UnityEditor;
using UnityEngine;

public static class CreateArtMaterials
{
    const int MaxTextureSize = 1024;

    const string Glow = "window_glow";

    static readonly System.Collections.Generic.Dictionary<string, Color> Tints = new()
    {
        ["wall_paper"] = new Color(0.86f, 0.8f, 0.66f),
        ["wall_paper_red"] = new Color(0.5f, 0.13f, 0.12f),
        ["wall_paper_green"] = new Color(0.24f, 0.33f, 0.2f),
        ["wall_paper_navy"] = new Color(0.15f, 0.19f, 0.32f),
        ["wall_plaster_stained"] = new Color(0.74f, 0.66f, 0.5f),
    };

    static readonly System.Collections.Generic.Dictionary<string, string> TextureSource = new()
    {
        ["wall_paper_red"] = "wall_paper",
        ["wall_paper_green"] = "wall_paper",
        ["wall_paper_navy"] = "wall_paper",
        ["wall_plaster_stained"] = "wall_plaster",
    };

    public static string Run()
    {
        Directory.CreateDirectory(ArtMaterials.MaterialFolder);
        var report = "";
        foreach (var role in ArtMaterials.Roles.Where(r => r != Glow))
        {
            var folder = $"{ArtMaterials.TextureFolder}/{(TextureSource.TryGetValue(role, out var source) ? source : role)}";
            var color = Find(folder, "_Color.jpg");
            var normal = Find(folder, "_NormalGL.jpg");
            var roughness = Find(folder, "_Roughness.jpg");
            Import(color, TextureImporterType.Default, true);
            Import(normal, TextureImporterType.NormalMap, false);
            Import(roughness, TextureImporterType.Default, false);

            var smoothness = 1f - MeanRoughness(roughness);
            var material = MaterialFor(role, ArtMaterials.HauntedShader);
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(color));
            material.SetColor("_BaseColor", Tints.TryGetValue(role, out var tint) ? tint : Color.white);
            material.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(normal));
            material.SetFloat("_BumpScale", 1f);
            material.EnableKeyword("_NORMALMAP");
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_Smoothness", smoothness);
            HauntedLook.Apply(material, Aging.Light);
            EditorUtility.SetDirty(material);
            Heavy(material, role);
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
            throw new FileNotFoundException($"{folder}: missing *{suffix}; run tools/art/fetch_cc0_textures.py");
        }
        return path;
    }

    static void Import(string path, TextureImporterType type, bool srgb)
    {
        AssetDatabase.ImportAsset(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = type;
        importer.sRGBTexture = srgb;
        importer.maxTextureSize = MaxTextureSize;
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

    static void Heavy(Material light, string role)
    {
        var heavy = MaterialAt(ArtMaterials.PathFor(role, Aging.Heavy), ArtMaterials.HauntedShader);
        heavy.CopyPropertiesFromMaterial(light);
        heavy.shaderKeywords = light.shaderKeywords;
        HauntedLook.Apply(heavy, Aging.Heavy);
        EditorUtility.SetDirty(heavy);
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
