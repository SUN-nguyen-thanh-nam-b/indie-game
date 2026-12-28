using System.Linq;
using Game.Editor;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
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
        public void Controller_of_the_catalog_has_what_the_animation_drives()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<CharacterCatalog>(CharacterAssets.CatalogPath);
            var controller = catalog.Controller(Game.Core.BodyBuild.Female) as AnimatorController;

            Assert.That(controller, Is.Not.Null);
            Assert.That(controller.parameters.Select(p => p.name), Is.SupersetOf(new[] { "Speed", "WalkRate" }));
            Assert.That(controller.layers[0].stateMachine.states.Select(s => s.state.motion), Is.All.Not.Null);
        }
    }
}
