using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class CandleProgressTests
    {
        [Test]
        public void Partly_read_candle_drops_to_zero_when_left_alone() =>
            Assert.That(CandleProgress.Advance(0.6f, 0.25f, 0), Is.EqualTo(0f));

        [Test]
        public void Read_candle_stays_read() => Assert.That(CandleProgress.Advance(1f, 0.25f, 0), Is.EqualTo(1f));

        [Test]
        public void Reading_speed_matches_seals() =>
            Assert.That(CandleProgress.Advance(0f, 1f, 4), Is.EqualTo(SealProgress.Advance(0f, 1f, 4)));
    }
}
