using Game.Haunt;
using Game.Player;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>What stays of the dead for a moment: players fall, monsters stand; both melt away in the same mist.</summary>
    public static class FallenBodyBuilder
    {
        const string MaterialPath = "Assets/Game/Materials/Melting.mat";

        public static FallenBody Build() => Save<FallenBody>();

        public static MonsterRemains BuildRemains() => Save<MonsterRemains>();

        static T Save<T>() where T : Component
        {
            var melting = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (melting == null)
            {
                melting = new Material(Shader.Find("Game/Melting"));
                AssetDatabase.CreateAsset(melting, MaterialPath);
            }

            var root = new GameObject(typeof(T).Name);
            var fallen = new SerializedObject(root.AddComponent<T>());
            fallen.FindProperty("melting").objectReferenceValue = melting;
            fallen.FindProperty("mist").objectReferenceValue = GhostMistBuilder.BuildDeath();
            fallen.ApplyModifiedPropertiesWithoutUndo();
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, $"Assets/Game/Prefabs/{typeof(T).Name}.prefab");
            Object.DestroyImmediate(root);
            return prefab.GetComponent<T>();
        }
    }
}
