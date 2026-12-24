using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class HallClockTests
    {
        [Test]
        public void Clock_strikes_every_minute()
        {
            var s = HallClock.Start(0);
            s = HallClock.Advance(s, 59.9, out var early);
            s = HallClock.Advance(s, 60, out var first);
            Assert.That((early, first, s.Struck, s.NextChimeAt), Is.EqualTo((false, true, 1, 120.0)));
        }

        [Test]
        public void One_call_strikes_at_most_once()
        {
            var s = HallClock.Advance(HallClock.Start(0), 500, out var chimed);
            Assert.That((chimed, s.Struck), Is.EqualTo((true, 1)));
        }

        [Test]
        public void Broken_gear_strikes_now_and_restarts_the_minute()
        {
            var s = HallClock.Strike(HallClock.Start(0), 30);
            Assert.That((s.Struck, s.NextChimeAt), Is.EqualTo((1, 90.0)));
        }

        [Test]
        public void Six_chimes_end_the_count()
        {
            Assert.That(HallClock.IsOver(new ClockState(6, 0)), Is.True);
            Assert.That(HallClock.IsOver(new ClockState(5, 0)), Is.False);
        }
    }
}
