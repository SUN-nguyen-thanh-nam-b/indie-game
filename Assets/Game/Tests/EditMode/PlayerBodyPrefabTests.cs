using Game.Editor;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class PlayerBodyPrefabTests
    {
        static GameObject Player => AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Player.prefab");

        static Object Reference(Component component, string property) => new SerializedObject(component).FindProperty(property).objectReferenceValue;

        [Test]
        public void Player_is_dressed_from_the_catalog()
        {
            var body = Player.GetComponentInChildren<CharacterBody>();

            Assert.That(body, Is.Not.Null);
            Assert.That(AssetDatabase.GetAssetPath(Reference(body, "catalog")), Is.EqualTo(CharacterAssets.CatalogPath));
            Assert.That(Reference(Player.GetComponent<PlayerCharacter>(), "body"), Is.EqualTo(body));
            Assert.That(Reference(Player.GetComponent<PlayerLife>(), "body"), Is.EqualTo(body));
            Assert.That(Reference(Player.GetComponent<PlayerAnimation>(), "body"), Is.EqualTo(body));
        }

        [Test]
        public void Player_has_something_to_hold()
        {
            var held = Player.GetComponent<HeldItems>();

            Assert.That(Reference(held, "body"), Is.EqualTo(Player.GetComponentInChildren<CharacterBody>()));
            foreach (var item in new[] { "flashlight", "walkie" })
            {
                var renderer = Reference(held, item) as Renderer;
                Assert.That(renderer, Is.Not.Null, item);
                Assert.That(renderer.sharedMaterials, Is.Not.Empty.And.None.Null, item);
                Assert.That(renderer.GetComponentsInChildren<Collider>(), Is.Empty, item);
            }
        }
    }
}
