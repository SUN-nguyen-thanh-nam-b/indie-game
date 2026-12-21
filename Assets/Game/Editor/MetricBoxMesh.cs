using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public static class MetricBoxMesh
    {
        public const string Folder = "Assets/Game/Art/Meshes";

        static readonly Vector3[] Normals =
        {
            Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back,
        };

        static readonly int[] Clockwise = { 0, 1, 2, 0, 2, 3 };
        static readonly int[] CounterClockwise = { 0, 2, 1, 0, 3, 2 };

        public static Mesh Get(Vector3 size, Vector3 uvOrigin, float tile)
        {
            var path = $"{Folder}/box_{Key(size)}_at_{Key(uvOrigin)}_t{Number(tile)}.asset";
            var built = Build(size, uvOrigin, tile);
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing == null)
            {
                Directory.CreateDirectory(Folder);
                AssetDatabase.CreateAsset(built, path);
                return built;
            }
            EditorUtility.CopySerialized(built, existing);
            existing.name = Path.GetFileNameWithoutExtension(path);
            Object.DestroyImmediate(built);
            return existing;
        }

        public static Mesh Build(Vector3 size, Vector3 uvOrigin, float tile)
        {
            var half = size / 2f;
            var vertices = new Vector3[24];
            var uvs = new Vector2[24];
            var triangles = new int[36];
            for (var face = 0; face < 6; face++)
            {
                var n = Normals[face];
                var a = Mathf.Abs(n.x) > 0f ? Vector3.forward : Vector3.right;
                var b = Mathf.Abs(n.y) > 0f ? Vector3.forward : Vector3.up;
                var center = Vector3.Scale(n, half);
                var ha = Vector3.Scale(a, half);
                var hb = Vector3.Scale(b, half);
                var corners = new[] { center - ha - hb, center + ha - hb, center + ha + hb, center - ha + hb };
                for (var i = 0; i < 4; i++)
                {
                    var v = face * 4 + i;
                    vertices[v] = corners[i];
                    var world = corners[i] + uvOrigin;
                    uvs[v] = new Vector2(Vector3.Dot(world, a), Vector3.Dot(world, b)) / tile;
                }
                var order = Vector3.Dot(Vector3.Cross(a, b), n) > 0f ? Clockwise : CounterClockwise;
                for (var i = 0; i < 6; i++)
                {
                    triangles[face * 6 + i] = face * 4 + order[i];
                }
            }
            var mesh = new Mesh { vertices = vertices, uv = uvs, triangles = triangles, colors = Unworn(vertices.Length) };
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        static Color[] Unworn(int count)
        {
            var colors = new Color[count];
            for (var i = 0; i < count; i++)
            {
                colors[i] = Color.black;
            }
            return colors;
        }

        static string Key(Vector3 v) => $"{Number(v.x)}x{Number(v.y)}x{Number(v.z)}";

        static string Number(float value) => value.ToString("F2", CultureInfo.InvariantCulture);
    }
}
