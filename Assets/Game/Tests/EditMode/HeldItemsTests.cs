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
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.People))]
    public sealed class HeldItemsTests
    {
        readonly CharacterProfile who;

        GameObject player;
        CharacterBody body;
        HeldItems held;

        public HeldItemsTests(string id) => who = CharacterRoster.For(id);

        IEnumerable<string> Tops => Wardrobe.Tops.Where(file => Wardrobe.BuildOf(file) == who.Build).Select(Wardrobe.ItemOf);

        [SetUp]
        public void SetUp()
        {
            player = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Player.prefab"));
            body = player.GetComponentInChildren<CharacterBody>();
            held = player.GetComponent<HeldItems>();
            Assert.That(held, Is.Not.Null, "the player prefab holds nothing");
            body.Dress(who, who.Outfit);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(player);

        Renderer Item(string name) => body.Parts.FirstOrDefault(part => part.name == name && part.gameObject.activeInHierarchy);

        static bool HangsOn(Renderer item, string bone) => item.GetComponentsInParent<Transform>().Any(parent => parent.name == bone);

        [Test]
        public void Torch_is_in_the_left_hand_and_points_out_past_the_little_finger()
        {
            held.Carry(true, false, false);

            var torch = Item("Flashlight");
            Assert.That(torch, Is.Not.Null);
            Assert.That(HangsOn(torch, "hand_l"), Is.True);
            var bones = body.GetComponentsInChildren<Transform>().ToLookup(bone => bone.name);
            var littleFingerSide = bones["pinky_01_l"].First().position - bones["index_01_l"].First().position;
            Assert.That(Vector3.Angle(torch.transform.forward, littleFingerSide), Is.LessThan(20f));
            Assert.That(Vector3.Distance(torch.transform.position, bones["middle_01_l"].First().position), Is.LessThan(0.08f));
        }

        [Test]
        public void Light_comes_out_of_the_front_of_the_torch()
        {
            Assert.That(held.Lens, Is.Null);
            held.Carry(true, false, false);

            var torch = Item("Flashlight");
            var front = Vector3.Dot(held.Lens.Value - torch.transform.position, torch.transform.forward);
            var end = torch.GetComponent<MeshFilter>().sharedMesh.bounds.max.z * torch.transform.lossyScale.z;
            Assert.That(front, Is.EqualTo(end).Within(0.01f));
        }

        [Test]
        public void Walkie_hangs_behind_the_right_hip_and_goes_to_the_right_hand_to_talk()
        {
            held.Carry(true, true, false);
            Assert.That(HangsOn(Item("Walkie"), "pelvis"), Is.True);
            Assert.That(HangsOn(Item("Walkie"), "hand_r"), Is.False);
            var spot = body.transform.InverseTransformPoint(Item("Walkie").transform.position);
            Assert.That(spot.x, Is.InRange(0.04f, 0.15f));
            Assert.That(spot.z, Is.InRange(-0.25f, -0.08f));

            held.Carry(true, true, true);
            Assert.That(HangsOn(Item("Walkie"), "hand_r"), Is.True);
        }

        [Test]
        public void Walkie_hangs_upright()
        {
            body.Animator.Update(0f);
            held.Carry(true, true, false);

            Assert.That(Vector3.Angle(Item("Walkie").transform.forward, Vector3.up), Is.LessThan(9f), $"the aerial points up, {body.HipLean:0.0} at rest, {Item("Walkie").transform.forward}");
        }

        [TestCase(0f, 0f)]
        [TestCase(35f, 0f)]
        [TestCase(0f, -15f)]
        public void Walkie_stays_against_the_top_when_the_back_bends(float ahead, float aside)
        {
            foreach (var top in Tops)
            {
                Bend(top, ahead, aside);
            }
        }

        void Bend(string top, float ahead, float aside)
        {
            body.Dress(who, who.Outfit.With(OutfitSlot.Top, top));
            body.Animator.Update(0f);
            held.Carry(true, true, false);
            var back = body.Bone("spine_01");
            back.rotation = Quaternion.AngleAxis(ahead, body.transform.right) * Quaternion.AngleAxis(aside, body.transform.forward) * back.rotation;
            var walkie = Item("Walkie");
            var coat = body.Parts.OfType<SkinnedMeshRenderer>().First(part => part.name == top);
            var baked = new Mesh();
            coat.BakeMesh(baked, true);
            var box = walkie.GetComponent<MeshFilter>().sharedMesh.bounds;
            var sewn = coat.sharedMesh.vertices;
            var cloth = baked.vertices.Where((_, i) => Mathf.Abs(sewn[i].x) < 0.26f).Select(point => walkie.transform.InverseTransformPoint(coat.transform.TransformPoint(point)))
                .Where(point => Mathf.Abs(point.x) < 0.03f && point.y < 0.05f && point.y > -0.1f && Mathf.Abs(point.z) < 0.05f).Max(point => point.y);
            var inside = box.min.y;

            Assert.That(inside - cloth, Is.InRange(-0.015f, 0.011f), $"metres between {top} at {cloth:0.000} and the walkie at {inside:0.000}");
        }

        [TestCase(0f, 0f)]
        [TestCase(0f, 2.2f)]
        [TestCase(0f, 4.5f)]
        [TestCase(0f, -2f)]
        [TestCase(2f, 0f)]
        public void Right_arm_swings_past_the_walkie(float right, float forward)
        {
            held.Carry(true, true, false);
            body.Animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            body.Animator.SetFloat("StepRate", 1f);
            body.Animator.SetFloat("MoveX", right);
            body.Animator.SetFloat("MoveY", forward);
            body.Animator.Update(0.7f);
            var walkie = Item("Walkie");
            var box = walkie.GetComponent<MeshFilter>().sharedMesh.bounds;
            var coat = body.Parts.OfType<SkinnedMeshRenderer>().First(part => part.name == who.Outfit.Item(OutfitSlot.Top));
            var arm = coat.bones.Select(bone => bone.name is "upperarm_r" or "lowerarm_r" or "hand_r").ToArray();
            var sleeve = coat.sharedMesh.boneWeights.Select((weight, i) => (weight, i)).Where(point => arm[point.weight.boneIndex0]).Select(point => point.i).ToArray();
            var baked = new Mesh();
            var nearest = 1f;
            for (var frame = 0; frame < 72; frame++)
            {
                body.Animator.Update(1f / 60f);
                coat.BakeMesh(baked, true);
                var cloth = baked.vertices;
                nearest = Mathf.Min(nearest, sleeve.Min(i => Mathf.Sqrt(box.SqrDistance(walkie.transform.InverseTransformPoint(coat.transform.TransformPoint(cloth[i]))))));
            }

            Assert.That(nearest, Is.GreaterThan(0.01f), "metres from the sleeve to the walkie");
        }

        [TestCase("Flashlight")]
        [TestCase("Walkie")]
        public void Held_things_have_a_light_version_for_a_distance(string item)
        {
            held.Carry(true, true, false);

            var levels = body.GetComponent<LODGroup>().GetLODs().Select(level => level.renderers.Select(part => part.name).ToArray()).ToArray();
            Assert.That(levels[0], Does.Contain(item).And.Not.Contain(item + "Far"));
            Assert.That(levels[1], Does.Contain(item + "Far").And.Not.Contain(item));
        }

        [Test]
        public void Nothing_is_carried_without_a_walkie_or_as_a_ghost()
        {
            held.Carry(true, false, false);
            Assert.That(Item("Walkie"), Is.Null);

            held.Carry(false, false, false);
            Assert.That(Item("Flashlight"), Is.Null);
        }

        [Test]
        public void Held_things_share_the_look_of_the_body()
        {
            held.Carry(true, true, false);
            body.Show(BodyMode.ShadowsOnly, BodyLook.Normal);

            foreach (var part in new[] { "Flashlight", "FlashlightFar", "Walkie", "WalkieFar" })
            {
                Assert.That(Item(part).shadowCastingMode, Is.EqualTo(UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly), part);
            }
        }
    }
}
