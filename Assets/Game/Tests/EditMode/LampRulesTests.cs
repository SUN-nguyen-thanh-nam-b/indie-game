using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class LampRulesTests
    {
        static readonly HauntSnapshot Playing = new(2, true, true);

        [TestCase(15, 7, 12)]
        [TestCase(9, 4, 8)]
        [TestCase(3, 1, 3)]
        public void Limits_scale_with_the_lamps_in_the_house(int lamps, int safe, int lost) =>
            Assert.That((LampRules.SafeDark(lamps), LampRules.LostDark(lamps)), Is.EqualTo((safe, lost)));

        [TestCase(5, 4, 2)]
        [TestCase(3, 2, 2)]
        [TestCase(2, 1, 1)]
        public void Shades_stay_under_the_player_count(int players, int cap, int start) =>
            Assert.That((LampRules.ShadeCap(players), LampRules.StartShades(players)), Is.EqualTo((cap, start)));

        [Test]
        public void Traitor_snuffs_a_lamp_in_three_seconds()
        {
            var lamp = LampRules.Advance(new LampState(false, 0f), 2.9f, true, false);
            Assert.That(lamp.Dark, Is.False);
            Assert.That(LampRules.Advance(lamp, 0.2f, true, false), Is.EqualTo(new LampState(true, 0f)));
        }

        [Test]
        public void Hero_relights_in_four_seconds()
        {
            var lamp = LampRules.Advance(new LampState(true, 0f), 3.9f, false, true);
            Assert.That(lamp.Dark, Is.True);
            Assert.That(LampRules.Advance(lamp, 0.2f, false, true), Is.EqualTo(new LampState(false, 0f)));
        }

        [Test]
        public void Walking_away_starts_over()
        {
            Assert.That(LampRules.Advance(new LampState(false, 2f), 0.1f, false, true), Is.EqualTo(new LampState(false, 0f)));
            Assert.That(LampRules.Advance(new LampState(true, 2f), 0.1f, true, false), Is.EqualTo(new LampState(true, 0f)));
        }

        [TestCase(180.1, 179.9, 180)]
        [TestCase(60.1, 60, 60)]
        [TestCase(10.05, 9.95, 10)]
        [TestCase(120, 119, null)]
        [TestCase(180, 179, null)]
        public void Bell_warns_once_at_each_mark(double before, double now, int? warned) => Assert.That(LampRules.Warning(before, now), Is.EqualTo(warned));

        [Test]
        public void Lamplighter_down_wins_before_anything_else() =>
            Assert.That(LampRules.Evaluate(new HauntSnapshot(0, false, true), 12, 15, true), Is.EqualTo(HauntWinner.Heroes));

        [Test]
        public void Nobody_left_loses() => Assert.That(LampRules.Evaluate(new HauntSnapshot(0, true, true), 0, 15, true), Is.EqualTo(HauntWinner.Traitor));

        [Test]
        public void Twelve_dark_lamps_lose_at_once() =>
            Assert.That((LampRules.Evaluate(Playing, 11, 15, false), LampRules.Evaluate(Playing, 12, 15, false)), Is.EqualTo((HauntWinner.None, HauntWinner.Traitor)));

        [Test]
        public void Bell_counts_the_dark_lamps() =>
            Assert.That((LampRules.Evaluate(Playing, 7, 15, true), LampRules.Evaluate(Playing, 8, 15, true)), Is.EqualTo((HauntWinner.Heroes, HauntWinner.Traitor)));
    }
}
