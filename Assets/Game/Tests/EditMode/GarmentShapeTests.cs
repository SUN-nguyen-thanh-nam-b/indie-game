using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>How garments are cut: nothing torn, folded over or open where it should be closed.</summary>
    public sealed class GarmentShapeTests
    {
        const string Near = "near";
        const string Far = "far";

        /// <summary>How much the hold of a bone may change: per metre of cloth, and on top of that between two points.</summary>
        const float Slope = 5f;
        const float Jump = 0.12f;

        static IEnumerable<string> Tops => Wardrobe.Tops;

        /// <summary>Where the back follows the hips and the sleeve beside it does not, the armpit tears when somebody leans.</summary>
        [TestCaseSource(nameof(Tops))]
        public void Hold_of_the_hips_on_a_top_fades_from_point_to_point(string top)
        {
            foreach (var name in new[] { Near, Far })
            {
                var cloth = Wardrobe.Mesh(top, name);
                var hips = System.Array.FindIndex(cloth.bones, bone => bone.name == "pelvis");
                var held = cloth.sharedMesh.boneWeights.Select(weight => WeightOf(weight, hips)).ToArray();
                var points = cloth.sharedMesh.vertices.Select(cloth.transform.TransformPoint).ToArray();
                var legs = cloth.bones.First(bone => bone.name == "thigh_l").position.y + 0.1f;
                var jumps = Edges(cloth.sharedMesh).Where(edge => points[edge.a].y > legs && points[edge.b].y > legs)
                    .Select(edge => (size: Mathf.Abs(held[edge.a] - held[edge.b]) - Slope * Vector3.Distance(points[edge.a], points[edge.b]), at: points[edge.a]))
                    .OrderByDescending(jump => jump.size).ToArray();

                Assert.That(jumps[0].size, Is.LessThan(name == Far ? 2f * Jump : Jump), $"{name}: {jumps.Count(jump => jump.size > Jump)} edges jump, the worst at {jumps[0].at}");
            }
        }

        [TestCaseSource(nameof(Tops))]
        public void No_face_of_a_top_is_folded_over_at_the_armpits(string top)
        {
            var cloth = Wardrobe.Mesh(top, Near);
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

        static IEnumerable<string> TwoColoured => Tops.Where(top => Wardrobe.Mesh(top, Near).sharedMaterials.Any(cloth => cloth.name.StartsWith("chr_shell_navy")));

        /// <summary>The seam round the chest goes over into the seams of the sleeves without a step, before and behind.</summary>
        [TestCaseSource(nameof(TwoColoured))]
        public void Seams_between_two_colours_meet_at_the_armpits(string top)
        {
            var cloth = Wardrobe.Mesh(top, Near);
            var points = cloth.sharedMesh.vertices.Select(cloth.transform.TransformPoint).ToArray();
            var shoulder = cloth.bones.First(bone => bone.name == "upperarm_l").position;
            HashSet<(Vector3Int, Vector3Int)> Sides(int part) => cloth.sharedMesh.GetTriangles(part).Select((index, corner) => (index, face: corner / 3))
                .GroupBy(corner => corner.face, corner => points[corner.index]).Select(face => face.ToArray())
                .SelectMany(face => new[] { SideOf(face[0], face[1]), SideOf(face[1], face[2]), SideOf(face[2], face[0]) }).ToHashSet();
            var colours = Enumerable.Range(0, cloth.sharedMesh.subMeshCount).Where(part => !cloth.sharedMaterials[part].name.StartsWith("chr_rib")).ToArray();
            Assert.That(colours, Has.Length.EqualTo(2), "colours besides the ribs");
            var seam = Sides(colours[0]).Intersect(Sides(colours[1])).Select(side => (a: (Vector3)side.Item1 * 1e-5f, b: (Vector3)side.Item2 * 1e-5f)).ToArray();
            var spots = seam.SelectMany(edge => new[] { edge.a, edge.b }).Where(spot => Mathf.Abs(spot.x) < Mathf.Abs(shoulder.x) + 0.08f).ToArray();
            var chest = spots.Where(spot => Mathf.Abs(spot.x) < 0.1f).Average(spot => spot.y);

            Assert.That(spots.Where(spot => spot.y < chest - 0.007f).Select(spot => $"{(chest - spot.y) * 1000f:0} mm too low at {spot:F3}"), Is.Empty);
        }

        static IEnumerable<string> HangsLoose => Wardrobe.Bottoms.Where(name => name.StartsWith("bottom_skirt_")).Concat(Wardrobe.Tops);

        /// <summary>Somebody who lies on the floor shows the inside of skirt and coat.</summary>
        [TestCaseSource(nameof(HangsLoose))]
        public void What_hangs_loose_has_an_inside(string item)
        {
            var cloth = Wardrobe.Mesh(item, Near);
            var points = cloth.sharedMesh.vertices.Select(cloth.transform.TransformPoint).ToList();
            var faces = item.StartsWith("top") ? cloth.sharedMesh.triangles : cloth.sharedMesh.GetTriangles(0);
            var (hem, legs) = (faces.Min(index => points[index].y), cloth.bones.First(bone => bone.name == "thigh_l").position);
            using var solid = new SolidTrunk(points, faces);
            var holes = from height in new[] { 0.03f, 0.1f, 0.2f, 0.3f }.Where(height => hem + height < legs.y + 0.1f) from way in Enumerable.Range(0, 16)
                where !solid.HasWallAt(new Vector3(0f, hem + height, legs.z), Quaternion.AngleAxis(way * 22.5f, Vector3.up) * Vector3.forward) select $"{height} m above the hem, {way * 22.5f} degrees";

            Assert.That(holes, Is.Empty);
        }

        /// <summary>A look straight at the line where two triangles meet may miss both.</summary>
        static readonly Vector3 BesideTheSeam = new(0.0013f, 0f, 0.0017f);

        /// <summary>Whoever looks along the legs of somebody who lies on the floor sees cloth in the coat, not the floor behind it.</summary>
        [TestCaseSource(typeof(Wardrobe), nameof(Wardrobe.Tops))]
        public void Top_is_closed_above_the_waistband(string top)
        {
            var cloth = Wardrobe.Mesh(top, Near);
            var hip = (cloth.bones.First(bone => bone.name == "thigh_l").position + cloth.bones.First(bone => bone.name == "thigh_r").position) / 2f;
            using var solid = new SolidTrunk(cloth.sharedMesh.vertices.Select(cloth.transform.TransformPoint).ToList(), cloth.sharedMesh.triangles);
            var holes = from x in new[] { -0.1f, 0f, 0.1f } from z in new[] { -0.06f, 0f, 0.06f } from ahead in new[] { -30f, 0f, 30f }
                let spot = hip + new Vector3(x, 0f, z) let way = Quaternion.AngleAxis(ahead, Vector3.right) * Vector3.up
                where !solid.HasWallAt(spot, way) && !solid.HasWallAt(spot + BesideTheSeam, way) select $"{x} m aside, {z} m ahead, looking {ahead} degrees ahead";

            Assert.That(holes, Is.Empty);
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
    }
}
