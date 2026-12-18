using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class VoiceRoutingTests
    {
        [Test]
        public void HasWalkie_NotTalking()
        {
            var route = VoiceRouting.Resolve(true, false);
            Assert.That(route.InRadio, Is.True);
            Assert.That(route.Transmit, Is.EqualTo(VoiceTarget.Proximity));
        }

        [Test]
        public void HasWalkie_HoldingPushToTalk()
        {
            var route = VoiceRouting.Resolve(true, true);
            Assert.That(route.InRadio, Is.True);
            Assert.That(route.Transmit, Is.EqualTo(VoiceTarget.ProximityAndRadio));
        }

        [Test]
        public void NoWalkie_NotTalking()
        {
            var route = VoiceRouting.Resolve(false, false);
            Assert.That(route.InRadio, Is.False);
            Assert.That(route.Transmit, Is.EqualTo(VoiceTarget.Proximity));
        }

        [Test]
        public void LosingWalkieWhileHoldingPushToTalk_FallsBackToProximity()
        {
            var route = VoiceRouting.Resolve(false, true);
            Assert.That(route.InRadio, Is.False);
            Assert.That(route.Transmit, Is.EqualTo(VoiceTarget.Proximity));
        }

        [Test]
        public void Routes_with_same_values_are_equal()
        {
            Assert.That(VoiceRouting.Resolve(true, true), Is.EqualTo(new VoiceRoute(true, VoiceTarget.ProximityAndRadio)));
            Assert.That(VoiceRouting.Resolve(true, true), Is.Not.EqualTo(VoiceRouting.Resolve(true, false)));
        }
    }
}
