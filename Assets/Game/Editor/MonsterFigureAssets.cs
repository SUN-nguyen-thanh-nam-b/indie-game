using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Core;
using Game.Haunt;
using Game.Player;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>The figures of the monsters, from tools/blender/figures/build_figure.py, and the catalog that lists them.</summary>
    public static class MonsterFigureAssets
    {
        public const string CatalogPath = "Assets/Game/Art/MonsterBodyCatalog.asset";
        const string PrefabFolder = "Assets/Game/Prefabs/Figures";
        const string MaterialFolder = "Assets/Game/Art/Materials/figures";
        const string NearMesh = "near";

        static readonly (MonsterSkin skin, string model, float height, bool glides)[] Figures =
        {
            (MonsterSkin.Portrait, "portrait", 2f, false),
        };

        static readonly Dictionary<string, Color> Colours = new()
        {
            ["greybox"] = new Color(0.35f, 0.35f, 0.35f),
        };

        public static MonsterBodyCatalog BuildCatalog()
        {
            Directory.CreateDirectory(PrefabFolder);
            Directory.CreateDirectory(MaterialFolder);
            var catalog = AssetDatabase.LoadAssetAtPath<MonsterBodyCatalog>(CatalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<MonsterBodyCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }

            var serialized = new SerializedObject(catalog);
            var entries = serialized.FindProperty("figures");
            entries.arraySize = Figures.Length;
            for (var i = 0; i < Figures.Length; i++)
            {
                var (skin, model, height, glides) = Figures[i];
                var entry = entries.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("skin").enumValueIndex = (int)skin;
                entry.FindPropertyRelative("figure").objectReferenceValue = Prefab(skin.ToString(), $"{CharacterModels.FigureFolder}/{model}.fbx", height, glides);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return catalog;
        }

        /// <summary>The model keeps the size of the skeleton the clips were made for; its root is scaled to the height it has in the game.</summary>
        static MonsterFigure Prefab(string name, string model, float height, bool glides)
        {
            var figure = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(model));
            var parts = figure.GetComponentsInChildren<SkinnedMeshRenderer>();
            foreach (var part in parts)
            {
                part.name = part.name == NearMesh ? name : name + BodyDistance.Far;
                part.sharedMaterials = part.sharedMaterials.Select(material => Material(material.name)).ToArray();
            }

            figure.transform.localScale = Vector3.one * (height / parts.SelectMany(part => part.sharedMesh.vertices.Select(part.transform.TransformPoint)).Max(point => point.y));
            BodyDistance.Set(figure.AddComponent<LODGroup>(), parts);
            var serialized = new SerializedObject(figure.AddComponent<MonsterFigure>());
            serialized.FindProperty("glides").boolValue = glides;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            var prefab = PrefabUtility.SaveAsPrefabAsset(figure, $"{PrefabFolder}/{name}.prefab");
            Object.DestroyImmediate(figure);
            return prefab.GetComponent<MonsterFigure>();
        }

        static Material Material(string name)
        {
            var path = $"{MaterialFolder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }

            material.SetColor("_BaseColor", Colours[name]);
            material.SetFloat("_Smoothness", 0.2f);
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
