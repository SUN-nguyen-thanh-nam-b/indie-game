using System.Linq;
using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class FallenBodyTests
    {
        GameObject player;
        CharacterBody body;
        FallenBody fallen;

        [SetUp]
        public void SetUp()
        {
            player = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Player.prefab"));
            player.transform.position = new Vector3(3f, 0f, 2f);
            body = player.GetComponentInChildren<CharacterBody>();
            var linh = CharacterRoster.For("linh");
            body.Dress(linh, linh.Outfit);
            var prefab = new SerializedObject(player.GetComponent<PlayerLife>()).FindProperty("fallen").objectReferenceValue as FallenBody;
            Assert.That(prefab, Is.Not.Null);
            fallen = Object.Instantiate(prefab);
            fallen.Take(body);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(player);
            foreach (var mist in Object.FindObjectsByType<GhostMist>())
            {
                Object.DestroyImmediate(mist.gameObject);
            }

            if (fallen != null)
            {
                Object.DestroyImmediate(fallen.gameObject);
            }
        }

        Renderer[] Copies => fallen.GetComponentsInChildren<Renderer>().Where(part => part is not ParticleSystemRenderer).ToArray();

        [Test]
        public void The_copy_is_a_picture_of_the_body_and_nothing_more()
        {
            Assert.That(Copies.Select(part => part.name), Is.EquivalentTo(body.Parts.Select(part => part.name)));
            Assert.That(Copies[0].bounds.center.x, Is.EqualTo(3f).Within(0.5f));
            Assert.That(fallen.GetComponentsInChildren<CharacterBody>(), Is.Empty);
            Assert.That(fallen.GetComponentsInChildren<Collider>(), Is.Empty);
            Assert.That(fallen.GetComponentInChildren<Animator>().enabled, Is.True);
        }

        [Test]
        public void The_eyes_are_shut_for_good()
        {
            var skin = (SkinnedMeshRenderer)Copies.First(part => part.name == "Skin");

            Assert.That(skin.GetBlendShapeWeight(skin.sharedMesh.GetBlendShapeIndex("Blink")), Is.EqualTo(100f));
            Assert.That(fallen.GetComponentsInChildren<LivingFace>(), Is.Empty);
            Assert.That(fallen.GetComponentsInChildren<LivingSpine>(), Is.Empty, "the dead look at nothing");
        }

        [Test]
        public void It_keeps_its_clothes_until_it_starts_to_melt()
        {
            fallen.Melt(0.9f);

            Assert.That(Copies.SelectMany(part => part.sharedMaterials), Is.EquivalentTo(body.Parts.SelectMany(part => part.sharedMaterials)));
        }

        [Test]
        public void Melting_keeps_the_colours_and_leaves_the_living_body_alone()
        {
            var colours = body.Parts.SelectMany(part => part.sharedMaterials).Select(material => material.color.ToString("F2")).ToList();
            fallen.Melt(1.2f);
            fallen.Melt(1.5f);

            var melting = Copies.SelectMany(part => part.sharedMaterials).ToList();
            Assert.That(melting.Select(material => material.shader.name).Distinct(), Is.EqualTo(new[] { "Game/Melting" }));
            Assert.That(melting.Select(material => material.color.ToString("F2")), Is.EquivalentTo(colours));
            Assert.That(melting.Select(material => material.GetFloat("_Left")), Is.All.EqualTo(0.5f).Within(0.01f));
            Assert.That(body.Parts.SelectMany(part => part.sharedMaterials).Select(material => material.shader.name), Has.None.EqualTo("Game/Melting"));
        }

        [Test]
        public void Nothing_stays_behind()
        {
            fallen.Melt(2f);

            Assert.That(fallen == null, Is.True);
        }
    }
}
