using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public static class TraitorSightBuilder
    {
        const string MaterialPath = "Assets/Game/Materials/TraitorSight.mat";
        const string ShaderName = "Game/TraitorSight";

        static readonly Color Glow = new(0.62f, 0.3f, 1f, 0.35f);

        public static Material SightMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                material = new Material(Shader.Find(ShaderName));
                AssetDatabase.CreateAsset(material, MaterialPath);
            }

            material.shader = Shader.Find(ShaderName);
            material.SetColor("_BaseColor", Glow);
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
