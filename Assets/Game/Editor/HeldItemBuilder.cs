using System;
using System.IO;
using System.Linq;
using Game.Player;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>What players carry, near and far, from tools/blender/characters/build_held_items.py.</summary>
    public static class HeldItemBuilder
    {
        const string PrefabFolder = "Assets/Game/Prefabs/Held";

        public static void Build(GameObject player, CharacterBody body)
        {
            var held = new SerializedObject(player.GetComponent<HeldItems>());
            held.FindProperty("body").objectReferenceValue = body;
            held.FindProperty("flashlight").objectReferenceValue = Prefab("Flashlight");
            held.FindProperty("walkie").objectReferenceValue = Prefab("Walkie");
            held.ApplyModifiedPropertiesWithoutUndo();
        }

        static Renderer Prefab(string name)
        {
            Directory.CreateDirectory(PrefabFolder);
            var model = AssetDatabase.LoadAssetAtPath<GameObject>($"{CharacterModels.HeldFolder}/{name.ToLowerInvariant()}.fbx");
            var item = Part(model, name);
            Part(model, name + "Far").transform.SetParent(item.transform, false);
            ArtMaterials.Remap(item);
            var prefab = PrefabUtility.SaveAsPrefabAsset(item, $"{PrefabFolder}/{name}.prefab");
            UnityEngine.Object.DestroyImmediate(item);
            return prefab.GetComponent<Renderer>();
        }

        static GameObject Part(GameObject model, string name)
        {
            var source = model.GetComponentsInChildren<MeshRenderer>().First(part => string.Equals(part.name, name, StringComparison.OrdinalIgnoreCase));
            var item = new GameObject(name);
            item.AddComponent<MeshFilter>().sharedMesh = source.GetComponent<MeshFilter>().sharedMesh;
            item.AddComponent<MeshRenderer>().sharedMaterials = source.sharedMaterials;
            return item;
        }
    }
}
