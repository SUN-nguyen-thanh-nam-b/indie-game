using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Core;
using Game.Editor;
using Game.House;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class WearColorTests
    {
        const string ModelFolder = "Assets/Game/Art/Models";
        const string WearKeyword = "_WEAR_VERTEX";

        static IEnumerable<string> SelfBuiltModels() =>
            new[] { "Containers", "Pickups", "RoomParts", "Props" }
                .SelectMany(folder => Directory.GetFiles($"{ModelFolder}/{folder}", "*.fbx"))
                .Select(path => path.Replace('\\', '/'))
                .Where(path => !PropSizes.IsPolyHaven(Path.GetFileNameWithoutExtension(path)));

        static readonly string[] FabricRoles = { "linen", "fabric_floral", "fabric_velvet", "wool_herringbone" };

        static bool Cloth(string prop) =>
            PropSizes.Has(prop) && (PropSizes.Group(prop) == PropSizes.CoverGroup || prop.StartsWith("sheeted_") || PropSizes.IsWindow(prop));

        static readonly string[] OldStyle =
        {
            "altar", "armchair", "bathtub", "bed", "boarded_window", "book_stack", "bookcase", "books_row", "bookshelf", "bottles", "broken_frame", "candelabra", "candles", "chair", "coat_rack", "cobweb", "covered_chair", "crate_stack", "crib", "dining_table", "dress_form", "fabric_rolls", "fake_window", "fireplace", "floor_lamp", "grandfather_clock", "ironing_board", "jars", "kitchen_counter", "letters", "painting_frame", "pedestal_bust", "pew", "plate_stack", "potted_palm", "rocking_chair", "rocking_horse", "rug", "scattered_papers", "sewing_table", "shelf_unit", "side_table", "sofa", "standing_mirror", "stove", "table_lamp", "tea_set", "toilet", "toy_blocks", "upright_piano", "vanity", "washstand", "wingback_chair"
        };

        static readonly string[] Rebuilt =
        {
            "fake_window", "chair", "side_table", "dining_table", "floor_lamp", "sewing_table", "wingback_chair", "upright_piano",
            "bookcase", "standing_mirror", "coat_rack", "potted_palm", "washstand", "vanity", "toilet",
            "rocking_horse", "dress_form", "ironing_board", "shelf_unit", "crate_stack",
            "bed", "crib", "pew", "altar", "painting_frame", "stove", "kitchen_counter", "bathtub", "fireplace", "bookshelf",
            "boarded_window", "book_stack", "books_row", "scattered_papers", "candles", "candelabra", "bottles", "plate_stack",
            "fabric_rolls", "toy_blocks", "broken_frame", "letters", "jars", "cobweb",
        };

        static readonly string[] Accents = { "mirror_glass", "glass_green", "glass_brown", "web" };

        [Test]
        public void No_old_style_props_remain()
        {
            var left = OldStyle.Where(PropSizes.Has).Where(prop => !Rebuilt.Contains(prop)).ToList();
            Assert.That(left, Is.Empty, "replace with a Poly Haven model or rebuild in the haunted style");
        }

        [TestCaseSource(nameof(Rebuilt))]
        public void Rebuilt_props_take_the_haunted_materials(string prop)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>($"{ModelFolder}/Props/{prop}.fbx");
            var names = model.GetComponentsInChildren<MeshRenderer>(true).SelectMany(r => r.sharedMaterials).Select(m => m.name).Distinct().ToList();
            Assert.That(names.Where(n => !ArtMaterials.IsRole(n) && !Accents.Contains(n)), Is.Empty, $"{prop}: role materials only");
            if (!PropSizes.IsDressing(prop))
            {
                Assert.That(names.Any(ArtMaterials.IsRole), $"{prop}: no role material");
            }
        }

        [TestCaseSource(nameof(SelfBuiltModels))]
        public void Self_built_models_carry_wear_colors(string path)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var renderers = model.GetComponentsInChildren<MeshRenderer>(true);
            Assert.That(renderers, Is.Not.Empty, path);
            var cloth = Cloth(Path.GetFileNameWithoutExtension(path));
            foreach (var renderer in renderers)
            {
                var mesh = renderer.GetComponent<MeshFilter>().sharedMesh;
                var colors = mesh.colors;
                Assert.That(colors.Length, Is.EqualTo(mesh.vertexCount), $"{path}: {mesh.name} has no vertex colours");
                var materials = renderer.sharedMaterials;
                var fabric = Enumerable.Range(0, mesh.subMeshCount)
                    .Where(i => cloth && i < materials.Length && materials[i] != null && FabricRoles.Contains(materials[i].name)).ToList();
                var soft = new HashSet<int>(fabric.SelectMany(mesh.GetTriangles));
                if (soft.Count > 0)
                {
                    Assert.That(soft.Max(v => colors[v].r), Is.LessThan(0.1f), $"{path}: cloth has no hard edge to wear");
                }

                var hard = Enumerable.Range(0, mesh.vertexCount).Where(v => !soft.Contains(v)).Select(v => colors[v].r).ToList();
                if (hard.Count > 0 && materials.Where((m, i) => !fabric.Contains(i)).Any(m => m != null && ArtMaterials.IsRole(m.name)))
                {
                    Assert.That(hard.Max(), Is.GreaterThan(0.5f), $"{path}: {mesh.name} has no worn edge");
                    Assert.That(hard.Min(), Is.LessThan(0.1f), $"{path}: {mesh.name} is worn all over");
                }
            }
        }

        [Test]
        public void Every_renderer_that_reads_wear_has_wear_colors()
        {
            var rooms = AssetDatabase.LoadAssetAtPath<RoomCatalog>("Assets/Game/House/RoomCatalog.asset").AllRooms.Select(r => r.Prefab);
            var missing = new List<string>();
            foreach (var prefab in rooms)
            {
                foreach (var renderer in prefab.GetComponentsInChildren<MeshRenderer>(true))
                {
                    var reads = renderer.sharedMaterials.Any(m => m != null && m.IsKeywordEnabled(WearKeyword));
                    var mesh = renderer.GetComponent<MeshFilter>()?.sharedMesh;
                    if (reads && renderer.enabled && (mesh == null || mesh.colors.Length != mesh.vertexCount))
                    {
                        missing.Add($"{prefab.name}/{renderer.name}");
                    }
                }
            }
            Assert.That(missing.Distinct(), Is.Empty);
        }
    }
}
