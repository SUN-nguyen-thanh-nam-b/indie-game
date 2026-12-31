using System.Linq;
using System.Reflection;
using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>One player, as another machine sees them.</summary>
    public abstract class TraitorInEditor
    {
        protected const BindingFlags Own = BindingFlags.Instance | BindingFlags.NonPublic;

        protected GameObject player;
        protected PlayerCharacter character;
        protected PlayerLife life;
        protected CharacterBody body;

        [SetUp]
        public void SetUpPlayer()
        {
            player = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Player.prefab"));
            (character, life) = (player.GetComponent<PlayerCharacter>(), player.GetComponent<PlayerLife>());
            body = player.GetComponentInChildren<CharacterBody>();
            Call(character, "Awake");
            Call(life, "Awake");
            life.OnNetworkSpawn();
            Become("linh");
        }

        [TearDown]
        public void TearDownPlayer()
        {
            if (player != null)
            {
                life.OnNetworkDespawn();
                character.OnNetworkDespawn();
                Object.DestroyImmediate(player);
            }

            foreach (var fallen in Object.FindObjectsByType<FallenBody>())
            {
                Object.DestroyImmediate(fallen.gameObject);
            }
        }

        protected static TraitorForm Heir
        {
            get
            {
                var form = TraitorForms.For(HauntScenarios.UnwittingHeir);
                Assert.That(form, Is.Not.Null, "the heir has no form");
                return form;
            }
        }

        protected static void Call(object on, string message) => on.GetType().GetMethod(message, Own).Invoke(on, null);

        protected CharacterProfile Become(string id)
        {
            character.OnNetworkDespawn();
            character.Id.Value = id;
            character.OnNetworkSpawn();
            return CharacterRoster.For(id);
        }

        protected string[] Shown => body.Parts.Where(part => part.gameObject.activeInHierarchy).Select(part => part.name).ToArray();

        protected bool IsDark => body.Parts.SelectMany(part => part.sharedMaterials).Contains(Wardrobe.Catalog.Material(BodyLook.Traitor));
    }
}
