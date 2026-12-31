using System.Linq;
using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Tests.EditMode
{
    public sealed class FlashlightTests
    {
        [Test]
        public void Flashlight_is_bound_to_F()
        {
            var controls = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Game/Input/GameControls.inputactions");
            var action = controls.FindAction("Player/Flashlight");
            Assert.That(action, Is.Not.Null);
            Assert.That(action.type, Is.EqualTo(InputActionType.Button));
            Assert.That(action.bindings.Select(b => b.path), Has.Member("<Keyboard>/f"));
        }

        [Test]
        public void Player_prefab_carries_a_flashlight()
        {
            var player = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Player.prefab");
            var eyes = player.transform.Find("Eyes");
            Assert.That(eyes.Find("Flashlight"), Is.Not.Null, "Eyes/Flashlight");
            var beam = eyes.Find("Flashlight").GetComponent<Light>();
            Assert.That(beam.type, Is.EqualTo(LightType.Spot));
            Assert.That(beam.range, Is.EqualTo(15f).Within(1e-4f));
            Assert.That(beam.spotAngle, Is.EqualTo(55f).Within(1e-4f));
            Assert.That(beam.innerSpotAngle, Is.EqualTo(30f).Within(1e-4f));
            Assert.That(beam.useColorTemperature, Is.True);
            Assert.That(beam.colorTemperature, Is.EqualTo(4000f));
            Assert.That(beam.intensity, Is.EqualTo(FlashlightRules.Intensity).Within(1e-4f));

            var aura = eyes.Find("Aura").GetComponent<Light>();
            Assert.That(aura.type, Is.EqualTo(LightType.Point));
            Assert.That(aura.range, Is.EqualTo(3f).Within(1e-4f));
            Assert.That(aura.intensity, Is.EqualTo(0.3f).Within(1e-4f));
            Assert.That(aura.shadows, Is.EqualTo(LightShadows.None));

            Assert.That(player.GetComponent<PlayerFlashlight>(), Is.Not.Null);
            Assert.That(player.GetComponent<PlayerLookSync>(), Is.Not.Null);
        }

        [Test]
        public void Ghosts_keep_the_aura_on_their_own_screen()
        {
            Assert.That(FlashlightRules.ShowsAura(true, false), Is.True);
            Assert.That(FlashlightRules.ShowsAura(true, true), Is.True);
            Assert.That(FlashlightRules.ShowsAura(false, false), Is.False);
            Assert.That(FlashlightRules.ShowsAura(false, true), Is.False);
        }

        [Test]
        public void Ghosts_cannot_use_the_flashlight()
        {
            Assert.That(FlashlightRules.CanShine(true, true), Is.True);
            Assert.That(FlashlightRules.CanShine(true, false), Is.False);
            Assert.That(FlashlightRules.CanShine(false, true), Is.False);
        }

        [Test]
        public void Only_the_owner_flashlight_casts_shadows()
        {
            Assert.That(FlashlightRules.Shadows(true), Is.EqualTo(LightShadows.Soft));
            Assert.That(FlashlightRules.Shadows(false), Is.EqualTo(LightShadows.None));
        }

        [Test]
        public void Light_can_come_out_of_the_torch_while_hits_are_still_counted_from_the_eyes()
        {
            var player = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Player.prefab"));
            var torch = player.GetComponent<PlayerFlashlight>();
            var light = player.transform.Find("Eyes/Flashlight");
            var before = torch.Origin;
            Assert.That(before, Is.EqualTo(light.position));

            torch.ShineFrom(new Vector3(1f, 2f, 3f));
            torch.ShineFrom(new Vector3(2f, 2f, 3f));

            Assert.That(light.position, Is.EqualTo(new Vector3(2f, 2f, 3f)));
            Assert.That(torch.Origin, Is.EqualTo(before));
            Object.DestroyImmediate(player);
        }

        [TestCase(0f, 1f)]
        [TestCase(0.25f, 0f)]
        [TestCase(0.5f, 1f)]
        [TestCase(9f, 1f)]
        public void Torches_dip_for_half_a_second(float seconds, float light)
        {
            Assert.That(FlashlightRules.Dip(seconds), Is.EqualTo(light).Within(1e-4f));
        }

        [Test]
        public void Dipped_torch_still_counts_as_shining()
        {
            var player = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Player.prefab"));
            var torch = player.GetComponent<PlayerFlashlight>();
            torch.OnNetworkSpawn();
            var beam = player.transform.Find("Eyes/Flashlight").GetComponent<Light>();
            var ahead = beam.transform.position + beam.transform.forward * 3f;
            Assert.That(torch.Lights(ahead, null), Is.True);

            torch.Dim(0.25f);
            Assert.That(beam.intensity, Is.Zero);
            Assert.That((torch.Lights(ahead, null), torch.IsOn.Value, beam.enabled), Is.EqualTo((true, true, true)));

            torch.Dim(0.5f);
            Assert.That(beam.intensity, Is.EqualTo(FlashlightRules.Intensity).Within(1e-4f));
            torch.OnNetworkDespawn();
            Object.DestroyImmediate(player);
        }

        [Test]
        public void Pitch_is_sent_past_two_degrees()
        {
            Assert.That(FlashlightRules.ShouldSendPitch(0f, 1.9f), Is.False);
            Assert.That(FlashlightRules.ShouldSendPitch(0f, 2.1f), Is.True);
            Assert.That(FlashlightRules.ShouldSendPitch(10f, 7.5f), Is.True);
        }

        /// <summary>What comes over the network comes in steps of two degrees; heads and lights glide from one to the next.</summary>
        [TestCase(30)]
        [TestCase(60)]
        [TestCase(200)]
        public void Look_of_others_glides_after_what_was_sent(int rate)
        {
            var (shown, farthest) = (0f, 0f);
            for (var i = 0; i < rate / 5; i++)
            {
                var next = FlashlightRules.EasedPitch(shown, 2f, 1f / rate);
                farthest = UnityEngine.Mathf.Max(farthest, next - shown);
                shown = next;
            }

            Assert.That(farthest, Is.LessThan(1f), "degrees in one frame");
            Assert.That(shown, Is.EqualTo(2f).Within(0.1f), "a fifth of a second later");
        }

        [Test]
        public void Hud_shows_the_flashlight_hint()
        {
            var hud = System.IO.File.ReadAllText("Assets/Game/UI/Hud.uxml");
            Assert.That(hud, Does.Contain("name=\"flashlight-hint\""));
        }
    }
}
