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
