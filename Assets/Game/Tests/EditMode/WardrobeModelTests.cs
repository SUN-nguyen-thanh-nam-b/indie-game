using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Editor;
using Game.Player;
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
        const int FarBudget = TriangleBudget / 2;

        /// <summary>How much the hold of a bone may change: per metre of cloth, and on top of that between two points.</summary>
        const float Slope = 5f;
        const float Jump = 0.12f;

        static readonly string[] Hem = { "hem_front_l", "hem_front_r", "hem_back_l", "hem_back_r" };

        static IEnumerable<string> People => Wardrobe.People;
        static IEnumerable<string> Items => Wardrobe.Items;
        static IEnumerable<string> Tops => Wardrobe.Tops;
        static IEnumerable<string> Layered => Items.Where(name => name.StartsWith("top_") || name.StartsWith("bottom_") || name.StartsWith("hair_"));

        static IEnumerable<TestCaseData> TopsAndBottoms => Tops.SelectMany(top => Wardrobe.Bottoms
            .Where(bottom => Wardrobe.BuildOf(bottom) == Wardrobe.BuildOf(top)).Select(bottom => new TestCaseData(top, bottom)));

        static SkinnedMeshRenderer Mesh(string file, string name)
        {
            var mesh = Wardrobe.Model(Wardrobe.PathOf(file)).GetComponentsInChildren<SkinnedMeshRenderer>().FirstOrDefault(part => part.name == name);
            Assert.That(mesh, Is.Not.Null, $"{file} has a {name} mesh");
            return mesh;
        }

        [Test]
        public void There_is_somebody_and_something_to_wear()
        {
            Assert.That(People, Does.Contain("linh"));
            Assert.That(Items, Is.SupersetOf(new[] { "top_parka_f", "top_sweater_cable_f", "bottom_jeans_f_tucked", "hair_ponytail_f_underhat", "hat_pom_beanie_f" }));
        }

        [TestCaseSource(nameof(Items))]
        public void Item_hangs_on_the_shared_skeleton(string item)
        {
            var body = Wardrobe.Model(CharacterModels.BodyPath(Wardrobe.WearerOf(item).Id));
            var skeleton = body.GetComponentsInChildren<Transform>().Select(bone => bone.name).ToHashSet();
            var bones = Mesh(item, Near).bones;

            Assert.That(bones, Is.Not.Empty.And.None.Null);
            Assert.That(bones.Select(bone => bone.name).Where(bone => !skeleton.Contains(bone)), Is.Empty);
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
            var near = Wardrobe.Triangles(Mesh(item, Near));
            var far = Wardrobe.Triangles(Mesh(item, Far));

            Assert.That(far, Is.LessThan(near / 2));
            Assert.That(Mesh(item, Far).sharedMaterials, Is.SubsetOf(Mesh(item, Near).sharedMaterials));
        }

        [TestCaseSource(nameof(Tops))]
        public void Lower_edge_of_a_top_hangs_on_the_hem_bones(string top)
        {
            var cloth = Mesh(top, Near);
            var names = cloth.bones.Select(bone => bone.name).ToArray();
            var points = cloth.sharedMesh.vertices.Select(cloth.transform.TransformPoint).ToArray();
            var lowest = points.Min(point => point.y);
            var weights = cloth.sharedMesh.boneWeights;
            var edge = Enumerable.Range(0, points.Length).Where(i => points[i].y < lowest + 0.02f).ToArray();

            Assert.That(names, Is.SupersetOf(Hem));
            Assert.That(edge.Where(i => !Hem.Contains(names[weights[i].boneIndex0]) && names[weights[i].boneIndex0] != "pelvis"), Is.Empty);
        }

        /// <summary>Where the back follows the hips and the sleeve beside it does not, the armpit tears when somebody leans.</summary>
        [TestCaseSource(nameof(Tops))]
        public void Hold_of_the_hips_on_a_top_fades_from_point_to_point(string top)
        {
            foreach (var name in new[] { Near, Far })
            {
                var cloth = Mesh(top, name);
                var hips = System.Array.FindIndex(cloth.bones, bone => bone.name == "pelvis");
                var held = cloth.sharedMesh.boneWeights.Select(weight => WeightOf(weight, hips)).ToArray();
                var points = cloth.sharedMesh.vertices.Select(cloth.transform.TransformPoint).ToArray();
                var legs = cloth.bones.First(bone => bone.name == "thigh_l").position.y + 0.1f;
                var jumps = Edges(cloth.sharedMesh).Where(edge => points[edge.a].y > legs && points[edge.b].y > legs)
                    .Select(edge => (size: Mathf.Abs(held[edge.a] - held[edge.b]) - Slope * Vector3.Distance(points[edge.a], points[edge.b]), at: points[edge.a]))
                    .OrderByDescending(jump => jump.size).ToArray();

                Assert.That(jumps[0].size, Is.LessThan(Jump), $"{name}: {jumps.Count(jump => jump.size > Jump)} edges jump, the worst at {jumps[0].at}");
            }
        }

        [TestCaseSource(nameof(Tops))]
        public void No_face_of_a_top_is_folded_over_at_the_armpits(string top)
        {
            var cloth = Mesh(top, Near);
            var mesh = cloth.sharedMesh;
            var points = mesh.vertices.Select(cloth.transform.TransformPoint).ToArray();
            var shoulder = cloth.bones.First(bone => bone.name == "upperarm_l").position;
            var corners = mesh.triangles;
            var folded = Enumerable.Range(0, corners.Length / 3).Select(face => corners.Skip(face * 3).Take(3).Select(index => points[index]).ToArray())
                .SelectMany(face => new[] { (0, 1), (1, 2), (2, 0) }.Select(side => (key: SideOf(face[side.Item1], face[side.Item2]), face)))
                .GroupBy(side => side.key, side => side.face).Where(faces => faces.Count() == 2 && IsAtArmpit(faces.First()[0]))
                .Select(faces => (bend: Vector3.Angle(Out(faces.First()), Out(faces.Last())), at: faces.First()[0])).Where(edge => edge.bend > 120f).ToArray();

            Assert.That(folded.Select(edge => $"{edge.bend:0} degrees at {edge.at:F3}"), Is.Empty);

            bool IsAtArmpit(Vector3 point) => Mathf.Abs(Mathf.Abs(point.x) - Mathf.Abs(shoulder.x)) < 0.09f && point.y < shoulder.y && point.y > shoulder.y - 0.25f;
        }

        static Vector3 Out(Vector3[] face) => Vector3.Cross(face[1] - face[0], face[2] - face[0]) * 1e6f;

        static (Vector3Int, Vector3Int) SideOf(Vector3 a, Vector3 b)
        {
            var (first, second) = (Vector3Int.RoundToInt(a * 1e5f), Vector3Int.RoundToInt(b * 1e5f));
            return first.GetHashCode() < second.GetHashCode() ? (first, second) : (second, first);
        }

        static float WeightOf(BoneWeight weight, int bone) =>
            (weight.boneIndex0 == bone ? weight.weight0 : 0f) + (weight.boneIndex1 == bone ? weight.weight1 : 0f)
            + (weight.boneIndex2 == bone ? weight.weight2 : 0f) + (weight.boneIndex3 == bone ? weight.weight3 : 0f);

        static IEnumerable<(int a, int b)> Edges(Mesh mesh)
        {
            var corners = mesh.triangles;
            for (var i = 0; i < corners.Length; i += 3)
            {
                yield return (corners[i], corners[i + 1]);
                yield return (corners[i + 1], corners[i + 2]);
                yield return (corners[i + 2], corners[i]);
            }
        }

        [TestCaseSource(nameof(People))]
        public void Everybody_dressed_and_carrying_things_stays_in_the_triangle_budget(string id)
        {
            var player = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Player.prefab"));
            try
            {
                var body = player.GetComponentInChildren<CharacterBody>();
                body.Dress(CharacterRoster.For(id), CharacterRoster.For(id).Outfit);
                player.GetComponent<HeldItems>().Carry(true, true, false);
                var levels = body.GetComponent<LODGroup>().GetLODs().Select(level => level.renderers.Sum(Wardrobe.Triangles)).ToArray();

                Assert.That(body.GetComponent<LODGroup>().GetLODs()[0].renderers.Select(part => part.name), Does.Contain("Flashlight").And.Contain("Walkie"));
                TestContext.WriteLine($"{id}: {string.Join(", ", levels)}");
                Assert.That(levels[0], Is.LessThanOrEqualTo(TriangleBudget), "near");
                Assert.That(levels[1], Is.LessThanOrEqualTo(FarBudget), "at a distance");
            }
            finally
            {
                Object.DestroyImmediate(player);
            }
        }

        [TestCaseSource(nameof(People))]
        public void Hands_are_a_part_of_their_own_so_gloves_can_replace_them(string id)
        {
            var body = Wardrobe.Model(CharacterModels.BodyPath(id));

            Assert.That(body.GetComponentsInChildren<SkinnedMeshRenderer>().Select(part => part.name), Is.SupersetOf(new[] { "Skin", "Hands" }));
        }

        [TestCaseSource(nameof(TopsAndBottoms))]
        public void Every_top_hangs_over_every_waistband(string top, string bottom) =>
            Assert.That(ModelBounds.Of(Wardrobe.PathOf(top)).min.y, Is.LessThanOrEqualTo(ModelBounds.Of(Wardrobe.PathOf(bottom)).max.y - 0.03f));
    }
}
