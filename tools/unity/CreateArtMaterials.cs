using System.IO;
using System.Linq;
using Game.Editor;
using UnityEditor;
using UnityEngine;

public static class CreateArtMaterials
{
    const int MaxTextureSize = 1024;

    static readonly System.Collections.Generic.Dictionary<string, Color> Tints = new()
    {
        ["wall_paper"] = new Color(0.86f, 0.8f, 0.66f),
    };

    public static string Run()
    {
        Directory.CreateDirectory(ArtMaterials.MaterialFolder);
        var report = "";
        foreach (var role in ArtMaterials.Roles)
        {
            var folder = $"{ArtMaterials.TextureFolder}/{role}";
            var color = Find(folder, "_Color.jpg");
            var normal = Find(folder, "_NormalGL.jpg");
            var roughness = Find(folder, "_Roughness.jpg");
            Import(color, TextureImporterType.Default, true);
            Import(normal, TextureImporterType.NormalMap, false);
            Import(roughness, TextureImporterType.Default, false);

            var smoothness = 1f - MeanRoughness(roughness);
            var material = MaterialFor(role);
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(color));
            material.SetColor("_BaseColor", Tints.TryGetValue(role, out var tint) ? tint : Color.white);
            material.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(normal));
            material.SetFloat("_BumpScale", 1f);
            material.EnableKeyword("_NORMALMAP");
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(material);
            report += $"{role} smoothness={smoothness:F2}; ";
        }
        AssetDatabase.SaveAssets();
        return report;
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

    static Material MaterialFor(string role)
    {
        var path = ArtMaterials.PathFor(role);
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null)
        {
            return material;
        }
        material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = role };
        AssetDatabase.CreateAsset(material, path);
        return material;
    }
}
