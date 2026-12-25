using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class VoiceRoutingTests
    {
        [Test]
        public void Silenced_player_neither_hears_radio_nor_ghosts_nor_transmits() =>
            Assert.That(VoiceRouting.Resolve(true, true, true, isSilenced: true), Is.EqualTo(new VoiceRoute(false, false, VoiceTarget.Silent)));

        [Test]
        public void Not_silenced_keeps_old_routes() =>
            Assert.That(VoiceRouting.Resolve(true, true, false), Is.EqualTo(new VoiceRoute(true, false, VoiceTarget.ProximityAndRadio)));

        [Test]
        public void HasWalkie_NotTalking()
        {
            var route = VoiceRouting.Resolve(true, false, isGhost: false);
            Assert.That(route.InRadio, Is.True);
            Assert.That(route.InGhost, Is.False);
            Assert.That(route.Transmit, Is.EqualTo(VoiceTarget.Proximity));
        }

        [Test]
        public void HasWalkie_HoldingPushToTalk()
        {
            var route = VoiceRouting.Resolve(true, true, isGhost: false);
            Assert.That(route.InRadio, Is.True);
            Assert.That(route.InGhost, Is.False);
            Assert.That(route.Transmit, Is.EqualTo(VoiceTarget.ProximityAndRadio));
        }

        [Test]
        public void NoWalkie_NotTalking()
        {
            var route = VoiceRouting.Resolve(false, false, isGhost: false);
            Assert.That(route.InRadio, Is.False);
            Assert.That(route.Transmit, Is.EqualTo(VoiceTarget.Proximity));
        }

        [Test]
        public void LosingWalkieWhileHoldingPushToTalk_FallsBackToProximity()
        {
            var route = VoiceRouting.Resolve(false, true, isGhost: false);
            Assert.That(route.InRadio, Is.False);
            Assert.That(route.Transmit, Is.EqualTo(VoiceTarget.Proximity));
        }

        [Test]
        public void Routes_with_same_values_are_equal()
        {
            Assert.That(VoiceRouting.Resolve(true, true, isGhost: false), Is.EqualTo(new VoiceRoute(true, false, VoiceTarget.ProximityAndRadio)));
            Assert.That(VoiceRouting.Resolve(true, true, isGhost: false), Is.Not.EqualTo(VoiceRouting.Resolve(true, false, isGhost: false)));
        }

        [Test]
        public void Ghost_talks_only_to_ghosts()
        {
            var route = VoiceRouting.Resolve(true, true, isGhost: true);
            Assert.That(route.InRadio, Is.True);
            Assert.That(route.InGhost, Is.True);
            Assert.That(route.Transmit, Is.EqualTo(VoiceTarget.Ghost));
        }

        [Test]
        public void Ghost_ignores_walkie_button()
        {
            Assert.That(VoiceRouting.Resolve(false, false, isGhost: true), Is.EqualTo(new VoiceRoute(true, true, VoiceTarget.Ghost)));
            Assert.That(VoiceRouting.Resolve(true, false, isGhost: true), Is.EqualTo(new VoiceRoute(true, true, VoiceTarget.Ghost)));
        }

        [Test]
        public void Ghost_hears_the_radio_but_talks_only_to_ghosts() =>
            Assert.That(VoiceRouting.Resolve(false, true, isGhost: true), Is.EqualTo(new VoiceRoute(true, true, VoiceTarget.Ghost)));

        [Test]
        public void Waiting_player_stays_silent_even_as_a_ghost() =>
            Assert.That(VoiceRouting.Resolve(false, false, isGhost: true, isSilenced: true), Is.EqualTo(new VoiceRoute(false, false, VoiceTarget.Silent)));

        [Test]
        public void Living_never_join_the_ghost_channel()
        {
            foreach (var walkie in new[] { true, false })
            {
                foreach (var held in new[] { true, false })
                {
                    Assert.That(VoiceRouting.Resolve(walkie, held, isGhost: false).InGhost, Is.False);
                    Assert.That(VoiceRouting.Resolve(walkie, held, isGhost: false).Transmit, Is.Not.EqualTo(VoiceTarget.Ghost));
                }
            }
        }
    }
}
