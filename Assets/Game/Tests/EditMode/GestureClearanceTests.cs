using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>What hands, walkie-talkie and face keep clear of while somebody acts.</summary>
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.People))]
    public sealed class GestureClearanceTests
    {
        const float Frame = 1f / 60f;

        readonly CharacterProfile who;
        readonly WalkieArm arm = new();

        GameObject player;
        CharacterBody body;
        HeldItems held;
        LivingSpine spine;
        float pitch;

        public GestureClearanceTests(string id) => who = CharacterRoster.For(id);

        [SetUp]
        public void SetUp()
        {
            player = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Player.prefab"));
            body = player.GetComponentInChildren<CharacterBody>();
            held = player.GetComponent<HeldItems>();
            spine = body.GetComponent<LivingSpine>();
            body.Dress(who, who.Outfit);
            body.transform.localScale = Vector3.one;
            body.Animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            body.Animator.Rebind();
            body.Animator.SetFloat("StepRate", 1f);
            body.Animator.SetBool("TorchUp", true);
            pitch = 0f;
            Run(0.5f).Count();
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(player);

        /// <summary>Goes on frame by frame, as in the game, and tells the time.</summary>
        IEnumerable<float> Run(float seconds)
        {
            for (var time = 0f; time < seconds; time += Frame)
            {
                spine.Straighten();
                body.Animator.SetFloat("LookPitch", pitch);
                body.Animator.Update(Frame);
                spine.Aim(pitch, 0f);
                spine.Bend();
                arm.Follow(body.Animator);
                held.Carry(true, true, arm.Holds);
                held.Settle(Frame);
                yield return time;
            }
        }

        Vector3 At(string bone) => body.Bone(bone).position;

        SkinnedMeshRenderer Worn(string part) => body.Parts.OfType<SkinnedMeshRenderer>()
            .First(mesh => mesh.name == part || (!mesh.name.EndsWith("far", System.StringComparison.OrdinalIgnoreCase) && AssetDatabase.GetAssetPath(mesh.sharedMesh).Contains(part)));

        static List<Vector3> Points(SkinnedMeshRenderer part)
        {
            var baked = new Mesh();
            part.BakeMesh(baked, true);
            var points = baked.vertices.Select(part.transform.TransformPoint).ToList();
            Object.DestroyImmediate(baked);
            return points;
        }

        /// <summary>An elbow far out at the side looks like a hand put on the hip.</summary>
        [Test]
        public void Elbow_stays_close_while_the_hand_fetches_the_walkie()
        {
            foreach (var talks in new[] { true, false })
            {
                body.Animator.SetBool("RadioUp", talks);
                var widest = Run(0.9f).Max(_ => At("lowerarm_r").x - At("upperarm_r").x);
                Assert.That(widest, Is.LessThan(0.165f), $"metres beside the shoulder, talks: {talks}");
            }
        }

        [Test]
        public void Walkie_stays_out_of_the_coat_on_its_way()
        {
            var coat = Worn(who.Outfit.Item(OutfitSlot.Top));
            var sleeves = coat.bones.Select(bone => bone.IsChildOf(body.Bone("upperarm_r")) || bone.IsChildOf(body.Bone("upperarm_l"))).ToArray();
            var weights = coat.sharedMesh.boneWeights;
            var trunk = coat.sharedMesh.triangles.Select((index, corner) => (index, face: corner / 3)).GroupBy(corner => corner.face, corner => corner.index)
                .Where(face => face.All(index => !sleeves[weights[index].boneIndex0])).SelectMany(face => face).ToArray();
            var walkie = body.Parts.First(part => part.name == "Walkie");
            var spots = walkie.GetComponent<MeshFilter>().sharedMesh.vertices;
            var hidden = new List<string>();
            foreach (var talks in new[] { true, false })
            {
                body.Animator.SetBool("RadioUp", talks);
                foreach (var time in Run(0.7f))
                {
                    using var solid = new SolidTrunk(Points(coat), trunk);
                    var inside = spots.Count(spot => solid.Hides(walkie.transform.TransformPoint(spot)));
                    if (inside > 0)
                    {
                        hidden.Add($"{inside} of {spots.Length} at {time:0.00} s, talks: {talks}");
                    }
                }
            }

            Assert.That(hidden, Is.Empty);
        }

        [Test]
        public void Gathering_hand_does_not_hold_the_head()
        {
            var fingers = new[] { "index", "middle", "ring", "pinky", "thumb" }.Select(finger => finger + "_03_r").Append("hand_r").ToArray();
            var above = new[] { Worn("Skin"), Worn(who.Outfit.Item(OutfitSlot.Hat)) };
            body.Animator.SetTrigger("Cast");
            var nearest = Run(0.6f).Min(_ =>
            {
                var neck = At("neck_01").y;
                var head = above.SelectMany(Points).Where(point => point.y > neck).ToArray();
                return fingers.Min(finger => head.Min(point => Vector3.Distance(point, At(finger))));
            });

            Assert.That(nearest, Is.GreaterThan(0.07f), "metres from the hand to the head");
        }

        /// <summary>Tucking the chin in after a blow must not push the mouth into the scarf.</summary>
        [TestCase(0f)]
        [TestCase(30f)]
        public void Mouth_stays_above_the_scarf(float down)
        {
            var upright = body.Bone("head").rotation;
            pitch = down;
            Run(0.5f).Count();
            var scarf = Worn("scarf");
            var skin = Worn("Skin");
            float Deepest()
            {
                using var face = new SolidHead(skin);
                var mouth = face.MouthCentre();
                var turned = body.Bone("head").rotation * Quaternion.Inverse(upright);
                return Points(scarf).Select(point => Quaternion.Inverse(turned) * (point - mouth)).Where(point => Mathf.Abs(point.x) < 0.03f && point.z > -0.03f).Max(point => point.y);
            }

            var before = Deepest();
            body.Animator.SetTrigger("Hit");
            var worst = Run(0.8f).Select(time => (depth: Deepest(), time)).ToArray().Max();

            Assert.That(worst.depth, Is.LessThan(0.005f), $"metres of scarf above the mouth after {worst.time:0.00} s; {before:0.000} before the blow");
        }
    }
}
