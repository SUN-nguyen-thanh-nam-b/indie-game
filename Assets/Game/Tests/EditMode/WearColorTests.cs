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

        static bool Soft(string prop) =>
            PropSizes.Has(prop) && (PropSizes.Group(prop) == PropSizes.CoverGroup || prop.StartsWith("sheeted_"));

        [TestCaseSource(nameof(SelfBuiltModels))]
        public void Self_built_models_carry_wear_colors(string path)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var renderers = model.GetComponentsInChildren<MeshRenderer>(true);
            Assert.That(renderers, Is.Not.Empty, path);
            foreach (var renderer in renderers)
            {
                var mesh = renderer.GetComponent<MeshFilter>().sharedMesh;
                var colors = mesh.colors;
                Assert.That(colors.Length, Is.EqualTo(mesh.vertexCount), $"{path}: {mesh.name} has no vertex colours");
                if (Soft(Path.GetFileNameWithoutExtension(path)))
                {
                    Assert.That(colors.Max(c => c.r), Is.LessThan(0.1f), $"{path}: cloth has no hard edge to wear");
                }
                else if (renderer.sharedMaterials.Any(m => m != null && ArtMaterials.IsRole(m.name)))
                {
                    Assert.That(colors.Max(c => c.r), Is.GreaterThan(0.5f), $"{path}: {mesh.name} has no worn edge");
                    Assert.That(colors.Min(c => c.r), Is.LessThan(0.1f), $"{path}: {mesh.name} is worn all over");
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
