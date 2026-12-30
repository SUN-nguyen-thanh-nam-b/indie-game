using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Game.Core;
using Game.Haunt;
using Game.Player;
using NUnit.Framework;
using Unity.Netcode;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>
    /// Somebody comes back to life, as another machine sees it: that machine hears of the life before the jump to the other room, and
    /// until then nobody may see, light, hunt or hit them where they died.
    /// </summary>
    public sealed class ReturnToLifeTests
    {
        const BindingFlags Own = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        static readonly Vector3 Room = new(12f, 0f, 5f);

        GameObject player;
        GameObject seer;
        PlayerLife life;
        PlayerFlashlight torch;

        [SetUp]
        public void SetUp()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Player.prefab");
            (player, seer) = (Object.Instantiate(prefab), Object.Instantiate(prefab));
            seer.transform.position = new Vector3(0f, 0f, -4f);
            (life, torch) = (player.GetComponent<PlayerLife>(), player.GetComponent<PlayerFlashlight>());
            Call(life, "Awake");
            life.OnNetworkSpawn();
            torch.OnNetworkSpawn();
            life.IsGhost.Value = true;
            life.ReturnTo.Value = Room;
        }

        [TearDown]
        public void TearDown()
        {
            life.OnNetworkDespawn();
            torch.OnNetworkDespawn();
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(seer);
        }

        [Test]
        public void Nobody_is_here_until_they_stand_in_the_other_room()
        {
            life.IsGhost.Value = false;
            Assert.That(Signs(), Is.All.False, "alive, but still where they died");

            Call(life, "Update");
            Assert.That(Signs(), Is.All.False, "a frame later in the same place");

            player.transform.position = Room;
            Call(life, "Update");
            Assert.That(Signs(), Is.All.True, "in the room");
        }

        [Test]
        public void A_blow_goes_through_whoever_has_not_come_yet()
        {
            foreach (var part in new NetworkBehaviour[] { life, player.GetComponent<PlayerTraits>() })
            {
                typeof(NetworkBehaviour).GetProperty(nameof(NetworkBehaviour.IsServer)).SetValue(part, true);
            }

            var hits = 0;
            life.HitTakenServer += _ => hits++;
            life.IsGhost.Value = false;
            life.TakeHitServer(1, AttackKind.Physical);
            Assert.That(hits, Is.Zero, "where they died");

            player.transform.position = Room;
            Call(life, "Update");
            life.TakeHitServer(1, AttackKind.Physical);
            Assert.That(hits, Is.EqualTo(1), "in the room");
        }

        /// <summary>Everything that tells the others somebody is here.</summary>
        bool[] Signs()
        {
            var light = (Light)new SerializedObject(torch).FindProperty("beam").objectReferenceValue;
            return new[] { life.IsHere, player.GetComponent<CharacterController>().enabled, light.enabled, torch.Lights(light.transform.position + light.transform.forward, null), MonsterBrain.AsPrey(life).alive, IsAimedAt() };
        }

        bool IsAimedAt()
        {
            var caster = seer.GetComponent<PsychicCaster>();
            Call(caster, "Awake");
            Call(caster, "Gather", seer.transform.position);
            var found = (List<PsychicCandidate>)typeof(PsychicCaster).GetField("candidates", Own).GetValue(caster);
            return found.Single().Alive;
        }

        static void Call(object on, string message, params object[] with) => on.GetType().GetMethod(message, Own).Invoke(on, with);
    }
}
