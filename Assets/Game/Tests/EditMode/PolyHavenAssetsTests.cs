using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Core;
using Game.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class PolyHavenAssetsTests
    {
        const string PropFolder = "Assets/Game/Art/Models/Props";
        const string TextureFolder = PolyHavenManifest.TextureFolder;

        static readonly Dictionary<string, int> Caps = new() { ["hero"] = 30000, ["solid"] = 15000, ["clutter"] = 4000, ["dressing"] = 3000 };

        static IEnumerable<PolyHavenManifest.Entry> Models() => PolyHavenManifest.Models();

        [Test]
        public void Every_poly_haven_asset_is_credited()
        {
            var credits = File.ReadAllText("docs/art-credits.md");
            var ids = PolyHavenManifest.All().Select(e => e.id).ToList();
            Assert.That(ids.Where(id => !credits.Contains($"polyhaven.com/a/{id})")), Is.Empty);
            var folders = Directory.Exists(TextureFolder) ? Directory.GetDirectories(TextureFolder).Select(Path.GetFileName) : new string[0];
            Assert.That(folders.Where(f => !ids.Contains(f)), Is.Empty, "texture folders without a manifest entry");
            var props = Models().Select(e => e.prop).ToList();
            Assert.That(PropSizes.Names.Where(PropSizes.IsPolyHaven).Where(p => !props.Contains(p)), Is.Empty);
        }

        [Test]
        public void Poly_haven_props_stay_under_their_triangle_cap()
        {
            foreach (var entry in Models())
            {
                Assert.That(PropSizes.Group(entry.prop), Is.EqualTo(entry.group), entry.prop);
                Assert.That(Triangles(entry.prop), Is.LessThanOrEqualTo(Caps[entry.group]), entry.prop);
            }
        }

        [Test]
        public void Poly_haven_props_follow_prop_conventions()
        {
            foreach (var entry in Models())
            {
                var bounds = ModelBounds.Of($"{PropFolder}/{entry.prop}.fbx");
                Assert.That(bounds.min.y, Is.EqualTo(0f).Within(0.02f), $"{entry.prop} floor");
                Assert.That(bounds.center.x, Is.EqualTo(0f).Within(0.05f), $"{entry.prop} centre x");
                Assert.That(bounds.center.z, Is.EqualTo(0f).Within(0.05f), $"{entry.prop} centre z");
                var size = PropSizes.Of(entry.prop);
                Assert.That(Vector3.Distance(bounds.size, size), Is.LessThan(0.03f), $"{entry.prop} size {bounds.size} vs {size}");
            }
        }

        [Test]
        public void Poly_haven_textures_respect_size_caps()
        {
            foreach (var entry in Models())
            {
                var cap = entry.group == "hero" ? 2048 : 1024;
                var folder = $"{TextureFolder}/{entry.id}";
                Assert.That(Directory.Exists(folder), Is.True, folder);
                foreach (var path in Directory.GetFiles(folder).Where(p => p.EndsWith(".jpg") || p.EndsWith(".png")))
                {
                    var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path.Replace('\\', '/'));
                    Assert.That(texture, Is.Not.Null, path);
                    Assert.That(texture.width, Is.LessThanOrEqualTo(cap), path);
                }
            }
        }

        [Test]
        public void Poly_haven_materials_are_haunted()
        {
            foreach (var entry in Models())
            {
                var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{PropFolder}/{entry.prop}.fbx"));
                try
                {
                    ArtMaterials.Remap(model, Aging.Heavy);
                    var materials = model.GetComponentsInChildren<Renderer>().SelectMany(r => r.sharedMaterials).ToList();
                    Assert.That(materials, Is.Not.Empty, entry.prop);
                    Assert.That(materials.Where(m => m.shader.name != ArtMaterials.HauntedShader || !m.name.EndsWith("_heavy")).Select(m => m.name),
                        Is.Empty, entry.prop);
                    Assert.That(materials.All(m => m.GetTexture("_MetallicGlossMap") != null && m.IsKeywordEnabled("_METALLICSPECGLOSSMAP")), Is.True, entry.prop);
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(model);
                }
            }
        }

        static int Triangles(string prop)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>($"{PropFolder}/{prop}.fbx");
            Assert.That(model, Is.Not.Null, $"{prop} has no model");
            return model.GetComponentsInChildren<MeshFilter>(true).Sum(f => Enumerable.Range(0, f.sharedMesh.subMeshCount)
                .Sum(i => (int)f.sharedMesh.GetIndexCount(i) / 3));
        }
    }
}
