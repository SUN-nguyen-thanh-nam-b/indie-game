using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>The news that somebody lives again is quicker than the jump to where they come back.</summary>
    public sealed class ReturnArrivalTests
    {
        static readonly Vector3 Room = new(12f, 0.1f, -8f);

        [Test]
        public void Nobody_is_shown_where_they_died() => Assert.That(ReturnArrival.IsHere(Vector3.zero, Room, 0.2f), Is.False);

        [Test]
        public void Whoever_stands_in_the_room_is_shown_at_once() => Assert.That(ReturnArrival.IsHere(Room + new Vector3(0.6f, -0.1f, 0.3f), Room, 0f), Is.True);

        [Test]
        public void Nobody_stays_hidden_for_long() => Assert.That(ReturnArrival.IsHere(Vector3.zero, Room, 1.1f), Is.True);

        [TestCase(true, BodyMode.Hidden)]
        [TestCase(false, BodyMode.Visible)]
        public void Others_do_not_see_who_is_still_on_the_way(bool isOnTheWay, BodyMode seen) =>
            Assert.That(BodyView.For(false, false, false, isOnTheWay), Is.EqualTo(seen));

        [Test]
        public void One_never_misses_ones_own_shadow() => Assert.That(BodyView.For(true, false, false, true), Is.EqualTo(BodyMode.ShadowsOnly));
    }
}
