using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class CradleStepTests
    {
        [Test]
        public void Ten_seconds_of_lulling_puts_a_cradle_to_sleep()
        {
            var (state, progress) = (CradleState.Awake, 0f);
            for (var i = 0; i < 40; i++)
            {
                (state, progress) = CradleStep.Advance(state, progress, 0.25f, traitorNear: true, heroNear: false);
            }

            Assert.That(state, Is.EqualTo(CradleState.Asleep));
        }

        [Test]
        public void Nine_and_three_quarter_seconds_is_not_enough()
        {
            var (state, progress) = (CradleState.Awake, 0f);
            for (var i = 0; i < 39; i++)
            {
                (state, progress) = CradleStep.Advance(state, progress, 0.25f, traitorNear: true, heroNear: false);
            }

            Assert.That((state, progress), Is.EqualTo((CradleState.Lulling, 9.75f)));
        }

        [Test]
        public void Leaving_drops_lull_progress() =>
            Assert.That(CradleStep.Advance(CradleState.Lulling, 0.7f, 0.25f, false, false), Is.EqualTo((CradleState.Awake, 0f)));

        [Test]
        public void A_landed_hit_drops_lull_progress() =>
            Assert.That(CradleStep.Interrupt(CradleState.Lulling, 0.7f), Is.EqualTo((CradleState.Awake, 0f)));

        [Test]
        public void A_hit_does_not_wake_a_sleeping_cradle() =>
            Assert.That(CradleStep.Interrupt(CradleState.Asleep, 1f), Is.EqualTo((CradleState.Asleep, 1f)));

        [Test]
        public void Three_seconds_wakes_a_sleeping_cradle()
        {
            var (state, progress) = (CradleState.Asleep, 0f);
            for (var i = 0; i < 12; i++)
            {
                (state, progress) = CradleStep.Advance(state, progress, 0.25f, traitorNear: true, heroNear: true);
            }

            Assert.That((state, progress), Is.EqualTo((CradleState.Awake, 0f)));
        }

        [Test]
        public void Waking_stops_when_the_hero_steps_away() =>
            Assert.That(CradleStep.Advance(CradleState.Asleep, 2f, 0.25f, false, false), Is.EqualTo((CradleState.Asleep, 0f)));

        [Test]
        public void Only_the_living_traitor_lulls_and_only_living_heroes_wake() =>
            Assert.That(CradleStep.Advance(CradleState.Awake, 0f, 0.25f, traitorNear: false, heroNear: true), Is.EqualTo((CradleState.Awake, 0f)));
    }
}
