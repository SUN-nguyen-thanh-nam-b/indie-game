using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class HeirRulesTests
    {
        static readonly HauntSnapshot Playing = new(2, true, true);
        static readonly HauntSnapshot HeirDown = new(2, false, true);

        [TestCase(1, 1)]
        [TestCase(2, 1)]
        [TestCase(3, 2)]
        [TestCase(4, 2)]
        public void One_shade_for_every_two_heroes(int heroes, int shades) => Assert.That(HeirRules.Shades(heroes), Is.EqualTo(shades));

        [Test]
        public void Rite_takes_ten_seconds_in_the_area()
        {
            Assert.That(HeirRules.Advance(9.5f, 0.25f, true, false), Is.EqualTo(9.75f));
            Assert.That(HeirRules.IsDone(9.9f), Is.False);
            Assert.That(HeirRules.IsDone(HeirRules.Advance(9.8f, 0.25f, true, false)), Is.True);
        }

        [TestCase(true, true)]
        [TestCase(false, false)]
        [TestCase(false, true)]
        public void A_blow_or_a_step_away_starts_the_rite_over(bool inside, bool struck) =>
            Assert.That(HeirRules.Advance(9f, 0.25f, inside, struck), Is.EqualTo(0f));

        [TestCase(0, true)]
        [TestCase(1, true)]
        [TestCase(2, false)]
        public void House_calls_the_heir_back_twice(int fallsBefore, bool returns) => Assert.That(HeirRules.Returns(fallsBefore), Is.EqualTo(returns));

        [Test]
        public void Waiting_to_return_is_not_a_win() => Assert.That(HeirRules.Evaluate(HeirDown, 2, 2), Is.EqualTo(HauntWinner.None));

        [Test]
        public void Third_fall_beats_the_third_order() => Assert.That(HeirRules.Evaluate(HeirDown, 3, 3), Is.EqualTo(HauntWinner.Heroes));

        [Test]
        public void Heir_leaving_the_match_wins_for_the_heroes() =>
            Assert.That(HeirRules.Evaluate(new HauntSnapshot(2, false, false), 0, 0), Is.EqualTo(HauntWinner.Heroes));

        [TestCase(2, HauntWinner.None)]
        [TestCase(3, HauntWinner.Traitor)]
        public void Three_orders_win_for_the_heir(int done, HauntWinner winner) => Assert.That(HeirRules.Evaluate(Playing, 0, done), Is.EqualTo(winner));

        [Test]
        public void Nobody_left_wins_for_the_heir_even_while_waiting() =>
            Assert.That(HeirRules.Evaluate(new HauntSnapshot(0, false, true), 1, 0), Is.EqualTo(HauntWinner.Traitor));
    }
}
