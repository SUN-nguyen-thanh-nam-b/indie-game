using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>The walkie at the mouth: near enough to talk into, clear of the face.</summary>
    public sealed class WalkiePoseTests : PosedHands
    {
        public WalkiePoseTests(string id) : base(id)
        {
        }

        [Test]
        public void Walkie_is_held_with_a_straight_wrist()
        {
            Pose(true, 0f, true);

            Assert.That(WristBend("_r"), Is.LessThan(35f));
        }

        const float Case = 0.076f;

        /// <summary>Nodding over the walkie must not push the aerial through the nose.</summary>
        [TestCase(-60f)]
        [TestCase(-30f)]
        [TestCase(0f)]
        [TestCase(30f)]
        [TestCase(60f)]
        public void Walkie_never_touches_the_face(float pitch)
        {
            Pose(true, pitch, true);

            var walkie = Item("Walkie");
            var parts = walkie.GetComponent<MeshFilter>().sharedMesh.vertices.ToLookup(point => point.z > Case);
            var boxes = parts.Select(points => GeometryUtility.CalculateBounds(points.ToArray(), Matrix4x4.identity)).ToArray();
            var skin = body.Parts.OfType<SkinnedMeshRenderer>().First(part => part.name == "Skin");
            var baked = new Mesh();
            skin.BakeMesh(baked, true);
            var nearest = baked.vertices.Select(skin.transform.TransformPoint).Where(point => point.y > At("neck_01").y).Select(walkie.InverseTransformPoint)
                .Min(point => boxes.Min(box => Mathf.Sqrt(box.SqrDistance(point))));
            Object.DestroyImmediate(baked);

            Assert.That(nearest, Is.GreaterThan(0.008f), "metres from the skin to the walkie");
        }

        [Test]
        public void Aerial_leans_out_past_the_cheek()
        {
            Pose(true, 0f, true);

            var walkie = Item("Walkie");
            var tip = walkie.TransformPoint(walkie.GetComponent<MeshFilter>().sharedMesh.vertices.OrderByDescending(point => point.z).First());
            Assert.That(tip.x - At("head").x, Is.GreaterThan(0.065f), "metres beside the middle of the face");
            Assert.That(walkie.position.y, Is.InRange(At("head").y - 0.13f, At("head").y), "close enough to talk into");
            Assert.That(Mathf.Abs(walkie.position.x - At("head").x), Is.LessThan(0.1f), "before the mouth");
        }
    }
}
