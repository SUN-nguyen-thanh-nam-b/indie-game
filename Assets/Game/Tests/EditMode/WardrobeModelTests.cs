using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class WardrobeModelTests
    {
        const string Near = "near";
        const string Far = "far";
        const int TriangleBudget = 25000;

        static readonly string[] Worn =
        {
            "top_parka_linh", "bottom_jeans", "shoes_low_boots", "hat_pom_beanie", "scarf_red", "hair_ponytail:underhat",
        };

        static readonly string[] Spare =
        {
            "top_sweater_marta", "bottom_skirt_wool", "shoes_high_boots", "gloves_wool", "hair_ponytail", "bottom_jeans:tucked",
        };

        static IEnumerable<string> Items => Worn.Concat(Spare);

        static IEnumerable<string> Layered => Items.Where(i => i.StartsWith("top_") || i.StartsWith("bottom_") || i.StartsWith("hair_"));

        static string PathOf(string item)
        {
            var parts = item.Split(':');
            return CharacterModels.ItemPath(parts[0], BodyBuild.Female, parts.Length > 1 ? parts[1] : null);
        }

        static SkinnedMeshRenderer Mesh(string item, string name)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(PathOf(item));
            Assert.That(model, Is.Not.Null, PathOf(item));
            var mesh = model.GetComponentsInChildren<SkinnedMeshRenderer>().FirstOrDefault(r => r.name == name);
            Assert.That(mesh, Is.Not.Null, $"{item} has a {name} mesh");
            return mesh;
        }

        static int Triangles(Mesh mesh) => Enumerable.Range(0, mesh.subMeshCount).Sum(i => (int)mesh.GetIndexCount(i)) / 3;

        [TestCaseSource(nameof(Items))]
        public void Item_hangs_on_the_shared_skeleton(string item)
        {
            var body = AssetDatabase.LoadAssetAtPath<GameObject>(CharacterModels.BodyPath("linh"));
            var skeleton = body.GetComponentsInChildren<Transform>().Select(b => b.name).ToHashSet();
            var bones = Mesh(item, Near).bones;

            Assert.That(bones, Is.Not.Empty.And.None.Null);
            Assert.That(bones.Select(b => b.name).Where(b => !skeleton.Contains(b)), Is.Empty);
        }

        [TestCaseSource(nameof(Items))]
        public void Item_has_uvs_and_wardrobe_materials(string item)
        {
            var renderer = Mesh(item, Near);

            Assert.That(renderer.sharedMesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord0), Is.True);
            Assert.That(renderer.sharedMaterials, Has.Length.EqualTo(renderer.sharedMesh.subMeshCount));
            foreach (var material in renderer.sharedMaterials)
            {
                Assert.That(material, Is.Not.Null);
                Assert.That(AssetDatabase.GetAssetPath(material), Does.StartWith(CharacterModels.MaterialFolder), material.name);
            }
        }

        [TestCaseSource(nameof(Layered))]
        public void Big_items_have_a_lighter_mesh_for_a_distance(string item)
        {
            var near = Triangles(Mesh(item, Near).sharedMesh);
            var far = Triangles(Mesh(item, Far).sharedMesh);

            Assert.That(far, Is.LessThan(near / 2));
            Assert.That(Mesh(item, Far).sharedMaterials, Is.SubsetOf(Mesh(item, Near).sharedMaterials));
        }

        [Test]
        public void Linh_fully_dressed_stays_in_the_triangle_budget()
        {
            var body = AssetDatabase.LoadAssetAtPath<GameObject>(CharacterModels.BodyPath("linh"));
            var skin = body.GetComponentsInChildren<SkinnedMeshRenderer>().Where(r => !r.name.EndsWith("Far")).Sum(r => Triangles(r.sharedMesh));
            var clothes = Worn.Sum(item => Triangles(Mesh(item, Near).sharedMesh));

            Assert.That(skin + clothes, Is.LessThanOrEqualTo(TriangleBudget), $"skin {skin}, clothes {clothes}");
        }

        [Test]
        public void Hands_are_a_part_of_their_own_so_gloves_can_replace_them()
        {
            var body = AssetDatabase.LoadAssetAtPath<GameObject>(CharacterModels.BodyPath("linh"));

            Assert.That(body.GetComponentsInChildren<SkinnedMeshRenderer>().Select(r => r.name), Is.SupersetOf(new[] { "Skin", "Hands" }));
        }

        [Test]
        public void Every_top_hangs_over_every_waistband(
            [Values("top_parka_linh", "top_sweater_marta")] string top,
            [Values("bottom_jeans", "bottom_jeans:tucked", "bottom_skirt_wool")] string bottom)
        {
            Mesh(top, Near);
            Mesh(bottom, Near);

            Assert.That(ModelBounds.Of(PathOf(top)).min.y, Is.LessThanOrEqualTo(ModelBounds.Of(PathOf(bottom)).max.y - 0.03f));
        }
    }
}
