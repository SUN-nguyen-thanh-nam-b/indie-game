using System.Linq;
using Game.Core;
using Game.Editor;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class HeldItemsTests
    {
        static readonly CharacterProfile Linh = CharacterRoster.For("linh");

        GameObject player;
        CharacterBody body;
        HeldItems held;

        [SetUp]
        public void SetUp()
        {
            player = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Player.prefab"));
            body = player.GetComponentInChildren<CharacterBody>();
            held = player.GetComponent<HeldItems>();
            Assert.That(held, Is.Not.Null, "the player prefab holds nothing");
            body.Dress(Linh, Linh.Outfit);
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
        public void Walkie_hangs_at_the_right_hip_and_goes_to_the_right_hand_to_talk()
        {
            held.Carry(true, true, false);
            Assert.That(HangsOn(Item("Walkie"), "pelvis"), Is.True);
            Assert.That(HangsOn(Item("Walkie"), "hand_r"), Is.False);
            Assert.That(body.transform.InverseTransformPoint(Item("Walkie").transform.position).x, Is.GreaterThan(0.1f));

            held.Carry(true, true, true);
            Assert.That(HangsOn(Item("Walkie"), "hand_r"), Is.True);
        }

        [Test]
        public void Walkie_hangs_upright_against_the_coat()
        {
            body.Animator.Update(0f);
            held.Carry(true, true, false);
            var walkie = Item("Walkie");
            var coat = body.Parts.OfType<SkinnedMeshRenderer>().First(part => AssetDatabase.GetAssetPath(part.sharedMesh).Contains("top_parka") && !part.name.ToLower().EndsWith("far"));
            var baked = new Mesh();
            coat.BakeMesh(baked, true);
            var spot = body.transform.InverseTransformPoint(walkie.bounds.center);
            var sewn = coat.sharedMesh.vertices;
            var cloth = baked.vertices.Where((_, i) => Mathf.Abs(sewn[i].x) < 0.24f).Select(point => body.transform.InverseTransformPoint(coat.transform.TransformPoint(point)))
                .Where(point => point.x > 0f && Mathf.Abs(point.y - spot.y) < 0.05f && Mathf.Abs(point.z - spot.z) < 0.03f).Max(point => point.x);
            var inside = body.transform.InverseTransformPoint(walkie.bounds.min).x;

            TestContext.WriteLine($"coat {cloth:0.000}, walkie {inside:0.000} at {spot}");
            Assert.That(Vector3.Angle(walkie.transform.forward, Vector3.up), Is.LessThan(8f), "the aerial points up");
            Assert.That(inside - cloth, Is.InRange(-0.015f, 0.005f), "metres between coat and walkie");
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

            Assert.That(Item("Flashlight").shadowCastingMode, Is.EqualTo(UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly));
        }
    }
}
