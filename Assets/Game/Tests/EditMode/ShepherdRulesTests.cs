using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class ShepherdRulesTests
    {
        static readonly FlockCall Quiet = default;

        [TestCase(2, 1)]
        [TestCase(3, 2)]
        [TestCase(5, 4)]
        public void Flock_is_one_less_than_the_players(int players, int shades) => Assert.That(ShepherdRules.FlockSize(players), Is.EqualTo(shades));

        [Test]
        public void Light_on_someone_calls_the_flock_to_them() => Assert.That(ShepherdRules.Think(Quiet, 2, 10).Target, Is.EqualTo(2UL));

        [Test]
        public void Flock_keeps_after_them_for_three_seconds_out_of_the_light()
        {
            var call = ShepherdRules.Think(Quiet, 2, 10);
            Assert.That(ShepherdRules.Think(call, null, 12.9).Target, Is.EqualTo(2UL));
            Assert.That(ShepherdRules.Think(call, null, 13).Target, Is.Null);
        }

        [Test]
        public void Light_on_someone_else_turns_the_flock_at_once() =>
            Assert.That(ShepherdRules.Think(ShepherdRules.Think(Quiet, 2, 10), 3, 10.1).Target, Is.EqualTo(3UL));

        [Test]
        public void Staying_in_the_light_keeps_renewing_the_call()
        {
            var call = ShepherdRules.Think(ShepherdRules.Think(Quiet, 2, 10), 2, 12);
            Assert.That(ShepherdRules.Think(call, null, 14).Target, Is.EqualTo(2UL));
        }

        [Test]
        public void Shepherd_down_wins_even_as_the_last_hero_falls() =>
            Assert.That(ShepherdRules.Evaluate(new HauntSnapshot(0, false, true)), Is.EqualTo(HauntWinner.Heroes));

        [Test]
        public void Shepherd_gone_from_the_session_counts_as_down() =>
            Assert.That(ShepherdRules.Evaluate(new HauntSnapshot(2, false, false)), Is.EqualTo(HauntWinner.Heroes));

        [Test]
        public void No_hero_left_the_shepherd_wins() =>
            Assert.That((ShepherdRules.Evaluate(new HauntSnapshot(0, true, true)), ShepherdRules.Evaluate(new HauntSnapshot(1, true, true))),
                Is.EqualTo((HauntWinner.Traitor, HauntWinner.None)));

        [Test]
        public void Lowest_sanity_becomes_the_shepherd() =>
            Assert.That(TraitorPicks.Shakiest(new[] { (1UL, 4), (2UL, 3), (3UL, 5) }, 1, new System.Random(1)), Is.EqualTo(2UL));

        [Test]
        public void Sanity_tie_goes_to_the_opener() =>
            Assert.That(TraitorPicks.Shakiest(new[] { (1UL, 3), (2UL, 4), (3UL, 3) }, 3, new System.Random(1)), Is.EqualTo(3UL));

        [Test]
        public void Sanity_tie_without_the_opener_stays_inside_the_tie()
        {
            for (var seed = 0; seed < 20; seed++)
            {
                Assert.That(TraitorPicks.Shakiest(new[] { (1UL, 3), (2UL, 4), (3UL, 3) }, 2, new System.Random(seed)), Is.EqualTo(1UL).Or.EqualTo(3UL));
            }
        }
    }
}
