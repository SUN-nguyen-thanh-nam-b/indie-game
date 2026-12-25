using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class StaminaTests
    {
        [Test]
        public void Speed_four_sprints_eight_seconds()
        {
            var s = Stamina.Full;
            for (var i = 0; i < 79; i++)
            {
                s = Stamina.Tick(s, true, true, 4, i * 0.1f, 0.1f);
            }

            Assert.That(Stamina.CanSprint(s), Is.True);
            s = Stamina.Tick(Stamina.Tick(s, true, true, 4, 7.9f, 0.1f), true, true, 4, 8f, 0.1f);
            Assert.That((s.Fraction, s.Exhausted), Is.EqualTo((0f, true)));
        }

        [Test]
        public void Standing_still_with_shift_does_not_drain() =>
            Assert.That(Stamina.Tick(Stamina.Full, true, false, 4, 0, 1).Fraction, Is.EqualTo(1f));

        [Test]
        public void Refill_waits_one_second_then_takes_five()
        {
            var empty = new StaminaState(0, true, 11f);
            Assert.That(Stamina.Tick(empty, false, false, 4, 10.5f, 0.5f).Fraction, Is.EqualTo(0f));
            Assert.That(Stamina.Tick(empty, false, false, 4, 12f, 1f).Fraction, Is.EqualTo(0.2f).Within(1e-4));
        }

        [Test]
        public void Exhausted_cannot_sprint_until_thirty_percent()
        {
            Assert.That(Stamina.CanSprint(new StaminaState(0.29f, true, 0)), Is.False);
            Assert.That(Stamina.CanSprint(Stamina.Tick(new StaminaState(0.29f, true, 0), false, false, 4, 5, 0.1f)), Is.True);
        }

        [Test]
        public void Exhausted_sprint_input_does_not_drain_or_delay_refill() =>
            Assert.That(Stamina.Tick(new StaminaState(0.1f, true, 0), true, true, 4, 5, 0.5f).Fraction, Is.EqualTo(0.2f).Within(1e-4));

        [Test]
        public void Speed_change_keeps_the_fraction() =>
            Assert.That(Stamina.Tick(new StaminaState(0.5f, false, 0), true, true, 1, 0, 0.5f).Fraction, Is.EqualTo(0.4f).Within(1e-4));

        [Test]
        public void Sprinting_resets_the_rest_delay() =>
            Assert.That(Stamina.Tick(new StaminaState(0.5f, false, 0), true, true, 4, 7f, 0.1f).RestAt, Is.EqualTo(8f));

        [Test]
        public void Lowest_speed_still_sprints_one_second() =>
            Assert.That(Stamina.SecondsFull(-10), Is.EqualTo(1f));
    }
}
