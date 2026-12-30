using Game.Player;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public static class FallenBodyBuilder
    {
        const string PrefabPath = "Assets/Game/Prefabs/FallenBody.prefab";
        const string MaterialPath = "Assets/Game/Materials/Melting.mat";

        public static FallenBody Build()
        {
            var melting = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (melting == null)
            {
                melting = new Material(Shader.Find("Game/Melting"));
                AssetDatabase.CreateAsset(melting, MaterialPath);
            }

            var root = new GameObject("FallenBody");
            var fallen = new SerializedObject(root.AddComponent<FallenBody>());
            fallen.FindProperty("melting").objectReferenceValue = melting;
            fallen.FindProperty("mist").objectReferenceValue = GhostMistBuilder.BuildDeath();
            fallen.ApplyModifiedPropertiesWithoutUndo();
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
            return prefab.GetComponent<FallenBody>();
        }
    }
}
