using System.IO;
using System.Linq;
using Game.Core;
using Game.Editor;
using UnityEditor;
using UnityEngine;

// Builds the characters' materials from tools/blender/characters/outfit_palette.json and hands them to every
// character model by material name. Run after build_body.py or build_wardrobe.py wrote new models.
public static class CreateCharacterMaterials
{
    const string Textures = "Assets/Game/Art/Textures/characters";
    const string Models = "Assets/Game/Art/Models/Characters";

    public static string Run()
    {
        var palette = CharacterPalette.Load();
        Directory.CreateDirectory(CharacterModels.MaterialFolder);
        foreach (var entry in palette.materials)
        {
            var fabric = palette.fabrics.Single(f => f.name == entry.fabric);
            Build(CharacterModels.MaterialPath(entry.name), entry.Of(CharacterRoster.All[0].Signature), fabric);
            foreach (var character in CharacterRoster.All.Where(_ => entry.color == CharacterPalette.Wearer))
            {
                Build(CharacterModels.MaterialPath(entry.name, character.Id), entry.Of(character.Signature), fabric);
            }
        }

        AssetDatabase.SaveAssets();
        var models = AssetDatabase.FindAssets("t:Model", new[] { $"{Models}/Bodies", $"{Models}/Items" }).Select(AssetDatabase.GUIDToAssetPath).ToList();
        var bound = models.Sum(Bind);
        return $"{palette.materials.Length} materials, {models.Count} models, {bound} new bindings";
    }

    static void Build(string path, Color color, CharacterPalette.Fabric fabric)
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }

        material.SetColor("_BaseColor", color);
        material.SetTexture("_BaseMap", Texture($"{Textures}/{fabric.map}_Color.png", false, fabric.cutout));
        material.SetFloat("_Metallic", 0f);
        material.SetFloat("_Smoothness", fabric.smoothness);
        var woven = fabric.bump > 0f;
        material.SetTexture("_BumpMap", woven ? Texture($"{Textures}/{fabric.map}_Normal.png", true, false) : null);
        material.SetFloat("_BumpScale", woven ? fabric.bump : 1f);
        Keyword(material, "_NORMALMAP", woven);
        material.SetFloat("_SmoothnessTextureChannel", woven ? 1f : 0f);
        Keyword(material, "_SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A", woven);
        material.SetFloat("_AlphaClip", fabric.cutout ? 1f : 0f);
        material.SetFloat("_Cutoff", 0.4f);
        material.SetFloat("_Cull", fabric.cutout ? 0f : 2f);
        Keyword(material, "_ALPHATEST_ON", fabric.cutout);
        material.SetOverrideTag("RenderType", fabric.cutout ? "TransparentCutout" : "Opaque");
        material.renderQueue = fabric.cutout ? 2450 : -1;
        EditorUtility.SetDirty(material);
    }

    static void Keyword(Material material, string keyword, bool on)
    {
        if (on)
        {
            material.EnableKeyword(keyword);
        }
        else
        {
            material.DisableKeyword(keyword);
        }
    }

    static Texture2D Texture(string path, bool normal, bool cutout)
    {
        var importer = AssetImporter.GetAtPath(path) as TextureImporter ?? throw new FileNotFoundException($"{path}: run outfit_textures.py and face_textures.py");
        var type = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
        if (importer.textureType != type || importer.maxTextureSize != 1024 || importer.mipMapsPreserveCoverage != cutout)
        {
            importer.textureType = type;
            importer.sRGBTexture = !normal;
            importer.maxTextureSize = 1024;
            importer.alphaIsTransparency = false;
            importer.mipMapsPreserveCoverage = cutout;
            importer.alphaTestReferenceValue = 0.4f;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static int Bind(string model)
    {
        var importer = (ModelImporter)AssetImporter.GetAtPath(model);
        var loose = AssetDatabase.LoadAllAssetsAtPath(model).OfType<Material>().ToList();
        foreach (var embedded in loose)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(CharacterModels.MaterialPath(embedded.name));
            if (material == null)
            {
                throw new InvalidDataException($"{model} uses {embedded.name}, which outfit_palette.json does not have");
            }

            importer.AddRemap(new AssetImporter.SourceAssetIdentifier(embedded), material);
        }

        if (loose.Count > 0)
        {
            importer.SaveAndReimport();
        }

        return loose.Count;
    }
}
