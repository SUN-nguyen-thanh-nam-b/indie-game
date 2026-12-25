using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class GhostSignalRulesTests
    {
        [Test]
        public void Ghost_signals_every_eight_seconds()
        {
            Assert.That(GhostSignalRules.CanSignal(true, false, 100, double.NegativeInfinity), Is.True);
            Assert.That(GhostSignalRules.CanSignal(true, false, 107.9, 100), Is.False);
            Assert.That(GhostSignalRules.CanSignal(true, false, 108, 100), Is.True);
        }

        [Test]
        public void Living_player_cannot_signal() => Assert.That(GhostSignalRules.CanSignal(false, false, 100, 0), Is.False);

        [Test]
        public void Waiting_player_cannot_signal() => Assert.That(GhostSignalRules.CanSignal(true, true, 100, 0), Is.False);

        [Test]
        public void Seconds_until_next_signal_rounds_up() =>
            Assert.That((GhostSignalRules.SecondsLeft(100, 95.5), GhostSignalRules.SecondsLeft(100, 90), GhostSignalRules.SecondsLeft(100, double.NegativeInfinity)), Is.EqualTo((4, 0, 0)));
    }
}
