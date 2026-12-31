using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Core;
using Game.Haunt;
using Game.Player;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Editor
{
    /// <summary>The figures of the monsters, from tools/blender/figures/build_figure.py, and the catalog that lists them.</summary>
    public static class MonsterFigureAssets
    {
        const string CatalogPath = "Assets/Game/Art/MonsterBodyCatalog.asset";
        const string PrefabFolder = "Assets/Game/Prefabs/Figures";
        const string MaterialFolder = "Assets/Game/Art/Materials/figures";

        /// <summary>A figure without poses glides; one with poses walks and holds the first of them.</summary>
        static readonly (MonsterSkin skin, string model, float height, string[] poses)[] Figures =
        {
            (MonsterSkin.Portrait, "portrait", 2f, new[] { "Portrait1", "Portrait2", "Portrait3", "Portrait4", "PortraitHeld" }),
        };

        static readonly Dictionary<string, Color> Colours = new()
        {
            ["greybox"] = new Color(0.35f, 0.35f, 0.35f),
        };

        public static MonsterBodyCatalog LoadCatalog()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<MonsterBodyCatalog>(CatalogPath);
            return catalog != null ? catalog : throw new InvalidOperationException($"{CatalogPath} is missing; run tools/unity/CreateMonsterFigures.cs");
        }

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
                var (skin, model, height, poses) = Figures[i];
                var entry = entries.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("skin").enumValueIndex = (int)skin;
                entry.FindPropertyRelative("figure").objectReferenceValue = Prefab(skin.ToString(), $"{CharacterModels.FigureFolder}/{model}.fbx", height, poses);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return catalog;
        }

        /// <summary>The model keeps the size of the skeleton the clips were made for; its root is scaled to the height it has in the game.</summary>
        static MonsterFigure Prefab(string name, string model, float height, string[] poses)
        {
            var figure = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(model));
            var parts = figure.GetComponentsInChildren<SkinnedMeshRenderer>();
            foreach (var part in parts)
            {
                part.name = PartName(name, part.name);
                part.sharedMaterials = part.sharedMaterials.Select(material => Material(material.name)).ToArray();
            }

            figure.transform.localScale = Vector3.one * (height / parts.SelectMany(part => part.sharedMesh.vertices.Select(part.transform.TransformPoint)).Max(point => point.y));
            BodyDistance.Set(figure.AddComponent<LODGroup>(), parts);
            var serialized = new SerializedObject(figure.AddComponent<MonsterFigure>());
            serialized.FindProperty("glides").boolValue = poses.Length == 0;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            if (poses.Length > 0)
            {
                Walk(figure, name, poses);
            }

            var prefab = PrefabUtility.SaveAsPrefabAsset(figure, $"{PrefabFolder}/{name}.prefab");
            Object.DestroyImmediate(figure);
            return prefab.GetComponent<MonsterFigure>();
        }

        static void Walk(GameObject figure, string name, string[] poses)
        {
            var animator = figure.AddComponent<Animator>();
            animator.runtimeAnimatorController = CharacterAnimator.BuildFigure(name, BodyBuild.Male, poses);
            animator.applyRootMotion = false;
            figure.AddComponent<FigureSteps>();
            var root = figure.transform;
            var spine = figure.GetComponentsInChildren<Transform>().First(bone => bone.name == "spine_01");
            var torso = new SerializedObject(figure.AddComponent<SteadyTorso>());
            torso.FindProperty("spine").objectReferenceValue = spine;
            torso.FindProperty("place").vector3Value = root.InverseTransformPoint(spine.position);
            torso.FindProperty("hips").quaternionValue = Quaternion.Inverse(root.rotation) * spine.parent.rotation;
            torso.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>What the game calls a mesh of a model: BodyDistance finds the light version by its name.</summary>
        public static string PartName(string figure, string mesh) => mesh switch
        {
            "near" => figure,
            "far" => figure + BodyDistance.Far,
            _ => throw new InvalidOperationException($"{figure} has a mesh named {mesh}; the game knows near and far"),
        };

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
