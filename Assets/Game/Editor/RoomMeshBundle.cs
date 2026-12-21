using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public sealed class RoomMeshBundle
    {
        public const string Folder = MetricBoxMesh.Folder + "/Rooms";

        readonly Mesh main;
        readonly Dictionary<string, Mesh> meshes;
        readonly HashSet<string> used = new();

        public RoomMeshBundle(string roomId)
        {
            var path = $"{Folder}/{roomId}_surfaces.asset";
            main = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (main == null)
            {
                Directory.CreateDirectory(Folder);
                main = new Mesh { name = $"{roomId}_surfaces" };
                AssetDatabase.CreateAsset(main, path);
            }

            meshes = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Mesh>().Where(m => m != main).ToDictionary(m => m.name);
        }

        public Mesh Box(string name, Vector3 size, Vector3 uvOrigin, float tile)
        {
            used.Add(name);
            var built = MetricBoxMesh.Build(size, uvOrigin, tile);
            built.name = name;
            if (meshes.TryGetValue(name, out var mesh))
            {
                EditorUtility.CopySerialized(built, mesh);
                mesh.name = name;
                Object.DestroyImmediate(built);
                return mesh;
            }

            AssetDatabase.AddObjectToAsset(built, main);
            meshes[name] = built;
            return built;
        }

        public void RemoveUnused()
        {
            foreach (var name in meshes.Keys.Where(n => !used.Contains(n)).ToList())
            {
                AssetDatabase.RemoveObjectFromAsset(meshes[name]);
                Object.DestroyImmediate(meshes[name], true);
                meshes.Remove(name);
            }
        }
    }
}
