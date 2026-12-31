using System.Linq;
using Game.Core;
using Game.Haunt;
using Game.Player;
using NUnit.Framework;
using Unity.Netcode;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>When a machine changes the traitor, and when its torches go dark for it.</summary>
    public sealed class TraitorFormViewTests : TraitorInEditor
    {
        const float Frame = 0.05f;

        GameObject house;
        HauntNetwork haunt;
        UnwittingHeirScenario heir;
        TraitorFormView view;

        [SetUp]
        public void SetUp()
        {
            house = new GameObject("House");
            haunt = house.AddComponent<HauntNetwork>();
            heir = house.AddComponent<UnwittingHeirScenario>();
            view = house.AddComponent<TraitorFormView>();
            Call(view, "Awake");
        }

        [TearDown]
        public void TearDown()
        {
            haunt.OnNetworkDespawn();
            Object.DestroyImmediate(house);
        }

        void Become(HauntPhase phase, string scenario = HauntScenarios.UnwittingHeir)
        {
            var state = (NetworkVariable<HauntStateData>)typeof(HauntNetwork).GetField("state", Own).GetValue(haunt);
            state.Value = new HauntStateData { Phase = phase, ScenarioId = scenario, TraitorClientId = life.OwnerClientId };
            life.SideVar.Value = CombatSide.Traitor;
        }

        /// <summary>This machine was there while the house was explored; then the haunt began.</summary>
        void SeeItBegin(string scenario = HauntScenarios.UnwittingHeir)
        {
            haunt.OnNetworkSpawn();
            Become(HauntPhase.Haunt, scenario);
        }

        void ComeLate()
        {
            Become(HauntPhase.Haunt);
            haunt.OnNetworkSpawn();
        }

        void Wait(float seconds)
        {
            for (var time = 0f; time < seconds; time += Frame)
            {
                view.Step(Frame);
            }
        }

        bool Dips => typeof(PlayerFlashlight).GetField("dipped", Own).GetValue(player.GetComponent<PlayerFlashlight>()) != null;

        void StopDip() => player.GetComponent<PlayerFlashlight>().Dim(FlashlightRules.DipSeconds);

        [Test]
        public void Traitor_changes_when_the_torches_are_darkest()
        {
            SeeItBegin();
            Assert.That(IsDark, Is.True, "until the view has its turn in the same frame");

            view.Step(Frame);
            Assert.That(Dips, Is.True);
            Assert.That((character.IsTransformed, IsDark), Is.EqualTo((false, false)), "still a friend while the light goes");
            Wait(0.15f);
            Assert.That(character.IsTransformed, Is.False);

            Wait(0.1f);
            Assert.That(character.IsTransformed, Is.True);
        }

        [TestCase(0, "scarf_red")]
        [TestCase(2, "scarf_navy")]
        public void Whoever_comes_late_sees_the_form_as_it_is_without_a_dip(int done, string scarf)
        {
            heir.Done.Value = done;
            ComeLate();

            view.Step(Frame);

            Assert.That(character.IsTransformed && Shown.Contains(scarf), Is.True);
            Assert.That(Dips, Is.False);
        }

        [Test]
        public void Stage_changes_without_a_dip()
        {
            SeeItBegin();
            Wait(1f);
            StopDip();
            heir.Done.Value = 1;

            view.Step(Frame);

            Assert.That(Shown.Contains("scarf_cream"), Is.True);
            Assert.That(Dips, Is.False);
        }

        [Test]
        public void Whoever_comes_back_to_life_wears_the_form_again()
        {
            SeeItBegin();
            Wait(1f);
            StopDip();
            Call(life, "Fall");
            life.IsGhost.Value = true;
            view.Step(Frame);
            Assert.That(character.IsTransformed, Is.False);

            Revive();

            Assert.That(character.IsTransformed && Shown.Contains("scarf_red"), Is.True);
            Assert.That(Dips, Is.False);
        }

        [Test]
        public void Even_a_death_and_a_return_within_one_long_frame_end_in_the_form()
        {
            SeeItBegin();
            Wait(1f);
            Call(life, "Fall");
            life.IsGhost.Value = true;

            Revive();

            Assert.That(character.IsTransformed, Is.True);
        }

        void Revive()
        {
            life.IsGhost.Value = false;
            view.Step(Frame);
            Assert.That(character.IsTransformed, Is.False, "alive, but not here yet");
            life.ReturnTo.Value = player.transform.position;
            Call(life, "Update");
            view.Step(Frame);
        }

        [Test]
        public void Death_while_the_torches_are_dark_calls_the_change_off()
        {
            SeeItBegin();
            view.Step(Frame);
            life.IsGhost.Value = true;

            Wait(1f);

            Assert.That(character.IsTransformed, Is.False);
        }

        [Test]
        public void Traitor_who_leaves_while_the_torches_are_dark_leaves_no_error()
        {
            SeeItBegin();
            view.Step(Frame);
            Assert.That(Dips, Is.True);
            Object.DestroyImmediate(player);

            Assert.DoesNotThrow(() => Wait(1f));
        }

        [Test]
        public void Haunt_without_a_form_changes_and_dims_nothing()
        {
            SeeItBegin(HauntScenarios.MidnightRite);

            Wait(1f);

            Assert.That((character.IsTransformed, IsDark, Dips), Is.EqualTo((false, true, false)));
        }

        [Test]
        public void Form_stays_on_when_the_haunt_is_over()
        {
            SeeItBegin();
            Wait(1f);
            heir.Done.Value = HeirRules.Orders;
            Become(HauntPhase.Ended);

            view.Step(Frame);

            Assert.That(character.IsTransformed && Shown.Contains("scarf_navy"), Is.True);
        }
    }
}
