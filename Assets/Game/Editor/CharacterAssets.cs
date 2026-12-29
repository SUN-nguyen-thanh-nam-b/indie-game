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
        const float SleeveAway = 0.06f;
        const float SteepestLean = 0.2f;
        static readonly Vector2 HipPatch = new(0.04f, 0.075f);
        /// <summary>The aerial above it: half as wide as this reaches, how high up, and how much further off the cloth than the case.</summary>
        const float AerialWidth = 0.015f;
        const float AerialTop = 0.165f;
        const float AerialOff = 0.018f;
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
                var hip = name.StartsWith("top_") ? Hip((GameObject)entry.FindPropertyRelative("model").objectReferenceValue) : default;
                entry.FindPropertyRelative("hipWidth").floatValue = hip.width;
                entry.FindPropertyRelative("hipLean").floatValue = hip.lean;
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
            var women = CharacterAnimator.Build();
            serialized.FindProperty("female").objectReferenceValue = women;
            serialized.FindProperty("male").objectReferenceValue = CharacterAnimator.ForMen(women);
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
                var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                entry.FindPropertyRelative("model").objectReferenceValue = model;
                describe(entry, Path.GetFileNameWithoutExtension(path));
            });
        }

        /// <summary>Metres and degrees of the plane that lies against a top where things hang, measured on the model as it was laid on the resting body.</summary>
        static (float width, float lean) Hip(GameObject top)
        {
            var cloth = top.GetComponentsInChildren<SkinnedMeshRenderer>().First(part => part.name == "near");
            var bones = top.GetComponentsInChildren<Transform>();
            Vector3 Place(string name) => bones.First(bone => bone.name == name).position;
            var middle = (Place("thigh_l") + Place("thigh_r")) / 2f + Vector3.up * HeldItems.HipHeight;
            var shoulder = Place("upperarm_r").x;
            var turn = Quaternion.AngleAxis(-HeldItems.HipTurn, Vector3.up);
            var around = cloth.sharedMesh.vertices.Select(cloth.transform.TransformPoint).Where(point => point.x < shoulder + SleeveAway)
                .Select(point => turn * (point - middle)).ToArray();
            var patch = around.Where(point => Mathf.Abs(point.y) < HipPatch.y && Mathf.Abs(point.z) < HipPatch.x)
                .Concat(around.Where(point => point.y >= HipPatch.y && point.y < AerialTop && Mathf.Abs(point.z) < AerialWidth).Select(point => point - Vector3.right * AerialOff)).ToArray();
            float Width(float slope) => patch.Max(point => point.x + point.y * slope);
            var slope = Enumerable.Range(-5, 26).Select(step => step * SteepestLean / 20f).OrderBy(Width).First();
            return (Width(slope), Mathf.Atan(slope) * Mathf.Rad2Deg);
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

        static Material Traitor()
        {
            var traitor = Material(TraitorPath, new Color(0.02f, 0.023f, 0.035f));
            traitor.SetFloat("_Smoothness", 0.28f);
            return traitor;
        }


        static Material Ghost()
        {
            var ghost = Material(GhostPath, new Color(0.50f, 0.58f, 0.70f, GhostAlpha));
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
