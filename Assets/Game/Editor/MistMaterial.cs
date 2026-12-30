using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Editor
{
    /// <summary>Torn wisps of mist, painted by code: a soft patch with clouds of noise eaten out of it.</summary>
    public static class MistMaterial
    {
        const string MaterialPath = "Assets/Game/Materials/Mist.mat";
        const string WispPath = "Assets/Game/Art/Textures/dust/mist_wisp.png";
        const int Size = 256;

        public static Material Get()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
                AssetDatabase.CreateAsset(material, MaterialPath);
            }

            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(WispPath) ?? Wisp());
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0f);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.SetOverrideTag("RenderType", "Transparent");
            material.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(material);
            return material;
        }

        static Texture2D Wisp()
        {
            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            for (var y = 0; y < Size; y++)
            {
                for (var x = 0; x < Size; x++)
                {
                    var at = new Vector2(x + 0.5f, y + 0.5f) / Size * 2f - Vector2.one;
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, Thickness(at)));
                }
            }

            Directory.CreateDirectory(Path.GetDirectoryName(WispPath));
            File.WriteAllBytes(WispPath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(WispPath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(WispPath);
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(WispPath);
        }

        /// <param name="at">From -1 to 1 both ways.</param>
        static float Thickness(Vector2 at)
        {
            var pulled = at + new Vector2(Clouds(at * 1.6f + new Vector2(7f, 3f)) - 0.5f, Clouds(at * 1.6f + new Vector2(2f, 9f)) - 0.5f) * 0.9f;
            var patch = 1f - Mathf.SmoothStep(0.25f, 0.95f, pulled.magnitude);
            var torn = Mathf.SmoothStep(0.3f, 0.75f, Clouds(new Vector2(pulled.x * 1.7f, pulled.y * 3.4f) + new Vector2(5f, 5f)));
            return patch * Mathf.Lerp(0.15f, 1f, torn) * (1f - Mathf.SmoothStep(0.8f, 1f, at.magnitude));
        }

        static float Clouds(Vector2 at)
        {
            var (sum, size) = (0f, 0.5f);
            for (var octave = 0; octave < 5; octave++)
            {
                sum += Mathf.PerlinNoise(at.x + 31.7f * octave + 40f, at.y + 17.3f * octave + 40f) * size;
                at *= 2f;
                size /= 2f;
            }

            return sum;
        }
    }
}
