using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Game.Core;
using Game.Player;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public static class CharacterAssets
    {
        public const string CatalogPath = "Assets/Game/Art/CharacterCatalog.asset";
        const string TraitorPath = "Assets/Game/Materials/TraitorBody.mat";
        const string GhostPath = "Assets/Game/Materials/GhostBody.mat";
        const float GhostAlpha = 0.35f;

        static readonly Regex ItemFile = new($"^(?<item>.+)_(?<build>[fm])(_(?<variant>{Outfit.UnderHat}|{Outfit.Tucked}))?$");

        public static CharacterCatalog BuildCatalog()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<CharacterCatalog>(CatalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<CharacterCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }

            var serialized = new SerializedObject(catalog);
            Fill(serialized.FindProperty("bodies"), CharacterModels.BodyFolder, (entry, name) =>
                entry.FindPropertyRelative("character").stringValue = name);
            Fill(serialized.FindProperty("items"), CharacterModels.ItemFolder, (entry, name) =>
            {
                var parts = ItemFile.Match(name).Groups;
                entry.FindPropertyRelative("item").stringValue = parts["item"].Value;
                entry.FindPropertyRelative("build").enumValueIndex = (int)(parts["build"].Value == "f" ? BodyBuild.Female : BodyBuild.Male);
                entry.FindPropertyRelative("variant").stringValue = parts["variant"].Value;
            });
            var palette = CharacterPalette.Load();
            Fill(serialized.FindProperty("recolours"), palette.recolours, (entry, recolour) =>
            {
                entry.FindPropertyRelative("item").stringValue = recolour.name;
                entry.FindPropertyRelative("shape").stringValue = recolour.shape;
                Swap(entry, recolour.swaps.Select(swap => (Cloth(swap.from), Cloth(swap.to))));
            });
            Fill(serialized.FindProperty("wearers"), CharacterRoster.All, (entry, character) =>
            {
                entry.FindPropertyRelative("character").stringValue = character.Id;
                Swap(entry, palette.materials.Where(cloth => cloth.color == CharacterPalette.Wearer)
                    .Select(cloth => (Cloth(cloth.name), Cloth(cloth.name, character.Id))));
            });
            serialized.FindProperty("female").objectReferenceValue = CharacterAnimator.Build();
            serialized.FindProperty("traitor").objectReferenceValue = Traitor();
            serialized.FindProperty("ghost").objectReferenceValue = Ghost();
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return catalog;
        }

        static void Fill(SerializedProperty entries, string folder, System.Action<SerializedProperty, string> describe)
        {
            var paths = AssetDatabase.FindAssets("t:Model", new[] { folder }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(path => path).ToList();
            Fill(entries, paths, (entry, path) =>
            {
                describe(entry, Path.GetFileNameWithoutExtension(path));
                entry.FindPropertyRelative("model").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            });
        }

        static void Fill<T>(SerializedProperty entries, IReadOnlyList<T> sources, System.Action<SerializedProperty, T> describe)
        {
            entries.arraySize = sources.Count;
            for (var i = 0; i < sources.Count; i++)
            {
                describe(entries.GetArrayElementAtIndex(i), sources[i]);
            }
        }

        static void Swap(SerializedProperty entry, IEnumerable<(Material from, Material to)> swaps) =>
            Fill(entry.FindPropertyRelative("swaps"), swaps.ToList(), (property, swap) =>
            {
                property.FindPropertyRelative("from").objectReferenceValue = swap.from;
                property.FindPropertyRelative("to").objectReferenceValue = swap.to;
            });

        static Material Cloth(string name, string wearer = null)
        {
            var path = CharacterModels.MaterialPath(name, wearer);
            var cloth = AssetDatabase.LoadAssetAtPath<Material>(path);
            return cloth != null ? cloth : throw new FileNotFoundException($"{path}: run CreateCharacterMaterials");
        }

        static Material Traitor() => Material(TraitorPath, new Color(0.03f, 0.03f, 0.035f));

        static Material Ghost()
        {
            var ghost = Material(GhostPath, new Color(0.92f, 0.94f, 0.97f, GhostAlpha));
            ghost.shader = Shader.Find("Game/Ghost");
            ghost.shaderKeywords = System.Array.Empty<string>();
            ghost.renderQueue = -1;
            return ghost;
        }

        static Material Material(string path, Color color)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            material.SetTexture("_BaseMap", null);
            material.SetColor("_BaseColor", color);
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
