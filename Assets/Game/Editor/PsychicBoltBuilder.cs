using Game.Player;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public static class PsychicBoltBuilder
    {
        const string MaterialPath = "Assets/Game/Materials/PsychicBolt.mat";

        static readonly Color Glow = new(0.62f, 0.3f, 1f, 0.75f);

        public static PsychicCaster AddCaster(GameObject root)
        {
            var view = new SerializedObject(root.AddComponent<PsychicBoltView>());
            view.FindProperty("boltMaterial").objectReferenceValue = BoltMaterial();
            view.ApplyModifiedPropertiesWithoutUndo();
            return root.AddComponent<PsychicCaster>();
        }

        static Material BoltMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                AssetDatabase.CreateAsset(material, MaterialPath);
            }

            material.SetColor("_BaseColor", Glow);
            TransparentMaterial.Apply(material);
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
