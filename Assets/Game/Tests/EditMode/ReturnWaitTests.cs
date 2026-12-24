using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class ReturnWaitTests
    {
        [TestCase(10.0, 15.2, 6)]
        [TestCase(10.0, 10.0, 0)]
        [TestCase(20.0, 10.0, 0)]
        public void Seconds_left_round_up_and_never_go_negative(double now, double at, int left) =>
            Assert.That(ReturnWait.SecondsLeft(now, at), Is.EqualTo(left));
    }
}
