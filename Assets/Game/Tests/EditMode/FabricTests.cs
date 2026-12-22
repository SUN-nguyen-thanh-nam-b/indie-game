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

        static Texture2D Load(string path)
        {
            Assert.That(File.Exists(path), Is.True, path);
            var texture = new Texture2D(2, 2);
            texture.LoadImage(File.ReadAllBytes(path));
            return texture;
        }
    }
}
