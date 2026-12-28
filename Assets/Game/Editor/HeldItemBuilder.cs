using System.IO;
using System.Linq;
using Game.Player;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>What players carry, as one renderer each, from tools/blender/characters/build_held_items.py.</summary>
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
            var source = model.GetComponentInChildren<MeshRenderer>();
            var item = new GameObject(name);
            item.AddComponent<MeshFilter>().sharedMesh = source.GetComponent<MeshFilter>().sharedMesh;
            var renderer = item.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = source.sharedMaterials.ToArray();
            ArtMaterials.Remap(item);
            var prefab = PrefabUtility.SaveAsPrefabAsset(item, $"{PrefabFolder}/{name}.prefab");
            Object.DestroyImmediate(item);
            return prefab.GetComponent<Renderer>();
        }
    }
}
