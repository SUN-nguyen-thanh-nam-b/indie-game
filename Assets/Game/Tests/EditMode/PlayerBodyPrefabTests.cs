using System.Linq;
using System.Reflection;
using Game.Editor;
using Game.Player;
using NUnit.Framework;
using Unity.Netcode;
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
        public void Player_has_every_script_once()
        {
            var twice = Player.GetComponents<MonoBehaviour>().GroupBy(script => script.GetType()).Where(same => same.Count() > 1).Select(same => same.Key.Name);

            Assert.That(twice, Is.Empty);
        }

        [TestCase(typeof(HitFlash), "FlashRpc")]
        [TestCase(typeof(PlayerRelocator), "MoveRpc")]
        public void Only_the_server_may_send(System.Type script, string message)
        {
            var method = script.GetMethod(message, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            Assert.That(method.GetCustomAttribute<RpcAttribute>().InvokePermission, Is.EqualTo(RpcInvokePermission.Server));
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
