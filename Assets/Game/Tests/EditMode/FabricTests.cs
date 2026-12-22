using System.IO;
using System.Linq;
using Game.Core;
using Game.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class FabricTests
    {
        const string PropFolder = "Assets/Game/Art/Models/Props";
        const string TextureFolder = "Assets/Game/Art/Textures";
        static readonly string[] FabricRoles = { "linen", "fabric_floral", "carpet_dirty", "wool_herringbone", "rug_medallion_red", "rug_medallion_green" };
        static readonly string[] MedallionRugs = { "rug_medallion_red", "rug_medallion_green" };
        static readonly string[] Rugs = { "rug_medallion_red", "rug_medallion_green", "runner_carpet" };

        [Test]
        public void Fabric_roles_exist()
        {
            Assert.That(ArtMaterials.Roles, Is.SupersetOf(FabricRoles));
        }

        [TestCaseSource(nameof(MedallionRugs))]
        public void Medallion_rugs_show_one_whole_pattern(string rug)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>($"{PropFolder}/{rug}.fbx");
            Assert.That(model, Is.Not.Null, rug);
            var patterned = model.GetComponentsInChildren<MeshRenderer>(true)
                .Where(r => r.sharedMaterials.Any(m => m != null && m.name == rug)).ToList();
            Assert.That(patterned, Is.Not.Empty, $"{rug} uses its own pattern role");
            foreach (var renderer in patterned)
            {
                var uv = renderer.GetComponent<MeshFilter>().sharedMesh.uv;
                Assert.That(uv.All(p => p.x >= -0.01f && p.x <= 1.01f && p.y >= -0.01f && p.y <= 1.01f), Is.True, renderer.name);
                Assert.That(uv.Max(p => p.x) - uv.Min(p => p.x), Is.GreaterThan(0.95f), $"{renderer.name} spans the whole pattern");
            }
        }

        [TestCaseSource(nameof(MedallionRugs))]
        public void Rug_patterns_have_a_worn_version(string rug)
        {
            var light = Load($"{TextureFolder}/{rug}/{rug}_Color.jpg");
            var worn = Load($"{TextureFolder}/{rug}_peeling/{rug}_peeling_Color.jpg");
            var a = light.GetPixels32();
            var b = worn.GetPixels32();
            Assert.That(b.Length, Is.EqualTo(a.Length));
            var difference = a.Zip(b, (p, q) => (Mathf.Abs(p.r - q.r) + Mathf.Abs(p.g - q.g) + Mathf.Abs(p.b - q.b)) / (3f * 255f)).Average();
            Assert.That(difference, Is.GreaterThanOrEqualTo(0.03f));
            Object.DestroyImmediate(light);
            Object.DestroyImmediate(worn);
        }

        [TestCase("rug_medallion_red")]
        [TestCase("rug_medallion_green")]
        [TestCase("carpet_dirty")]
        public void Rugs_keep_their_colours_under_dust(string role)
        {
            Assert.That(ArtMaterials.Load(role, Aging.Light).GetFloat("_Dust"), Is.LessThanOrEqualTo(0.15f), "light");
            Assert.That(ArtMaterials.Load(role, Aging.Heavy).GetFloat("_Dust"), Is.LessThanOrEqualTo(0.3f), "heavy");
        }

        [TestCaseSource(nameof(Rugs))]
        public void Rugs_lie_flat(string rug)
        {
            Assert.That(PropSizes.Has(rug), Is.True, rug);
            Assert.That(PropSizes.Of(rug).y, Is.LessThanOrEqualTo(0.06f), rug);
        }

        [Test]
        public void Dust_sheet_linen_is_yellowed()
        {
            var tint = ArtMaterials.Load("linen", Aging.Light).GetColor("_BaseColor");
            Assert.That(tint.r, Is.LessThan(0.9f), "not fresh white");
            Assert.That(tint.b, Is.LessThan(tint.r - 0.1f), "aged ivory");
        }

        [Test]
        public void Heavy_rooms_hang_torn_curtains()
        {
            var nursery = RoomDressing.For("nursery").Where(p => PropSizes.IsWindow(p.Prop)).Select(p => p.Prop).ToList();
            Assert.That(nursery, Has.Some.EqualTo("fake_window_torn"));
            Assert.That(nursery.Where(p => p != "fake_window_torn" && p != "boarded_window"), Is.Empty);
            Assert.That(RoomDressing.For("parlor").Select(p => p.Prop), Has.None.EqualTo("fake_window_torn"));
        }

        [Test]
        public void Torn_window_is_a_window()
        {
            Assert.That(PropSizes.IsWindow("fake_window_torn"), Is.True);
            Assert.That(PropSizes.IsDressing("fake_window_torn"), Is.True);
        }

        [TestCase("fake_window")]
        [TestCase("fake_window_torn")]
        public void Curtains_have_real_folds(string window)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>($"{PropFolder}/{window}.fbx");
            Assert.That(model, Is.Not.Null, window);
            var triangles = model.GetComponentsInChildren<MeshFilter>(true)
                .Sum(f => Enumerable.Range(0, f.sharedMesh.subMeshCount).Sum(i => (int)f.sharedMesh.GetIndexCount(i) / 3));
            Assert.That(triangles, Is.GreaterThanOrEqualTo(1500), window);
        }

        [TestCase("parlor", 1, 2, 1)]
        [TestCase("nursery", 1, 2, 2)]
        public void Sample_rooms_are_dressed_in_fabric(string room, int rugs, int covers, int sheets)
        {
            var props = RoomDressing.For(room).Select(p => p.Prop).ToList();
            Assert.That(props.Count(p => p.StartsWith("rug_medallion_")), Is.GreaterThanOrEqualTo(rugs), "medallion rugs");
            Assert.That(props.Count(p => PropSizes.Group(p) == PropSizes.CoverGroup), Is.GreaterThanOrEqualTo(covers), "covers");
            Assert.That(props.Count(p => p.StartsWith("sheeted_")), Is.GreaterThanOrEqualTo(sheets), "dust sheets");
            Assert.That(RoomDressing.RealItemCount(room), Is.GreaterThanOrEqualTo(70));
            Assert.That(RoomDressing.Unplaced(room), Is.Empty);
        }

        static Texture2D Load(string path)
        {
            Assert.That(File.Exists(path), Is.True, path);
            var texture = new Texture2D(2, 2);
            texture.LoadImage(File.ReadAllBytes(path));
            return texture;
        }
    }
}
