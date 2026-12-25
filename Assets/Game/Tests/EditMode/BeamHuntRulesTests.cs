using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class BeamHuntRulesTests
    {
        static readonly ulong[] Nobody = { };

        [TestCase(3, 6)]
        [TestCase(5, 10)]
        public void Two_shades_for_every_player(int players, int total) => Assert.That(BeamHuntRules.Total(players), Is.EqualTo(total));

        [Test]
        public void Unlit_shade_ignores_the_blow() => Assert.That(BeamHuntRules.RuleHit(1, Nobody, 3).Ignored, Is.True);

        [Test]
        public void Own_beam_does_not_count_while_others_live() => Assert.That(BeamHuntRules.RuleHit(1, new[] { 1UL }, 2).Ignored, Is.True);

        [Test]
        public void Someone_elses_beam_makes_it_a_normal_blow()
        {
            var ruling = BeamHuntRules.RuleHit(1, new[] { 1UL, 2UL }, 2);
            Assert.That((ruling.Ignored, ruling.DiceChange), Is.EqualTo((false, 0)));
        }

        [Test]
        public void Last_one_standing_uses_their_own_beam_with_one_die_less()
        {
            var ruling = BeamHuntRules.RuleHit(1, new[] { 1UL }, 1);
            Assert.That((ruling.Ignored, ruling.DiceChange), Is.EqualTo((false, -1)));
        }

        [Test]
        public void Last_one_standing_still_needs_the_beam() => Assert.That(BeamHuntRules.RuleHit(1, Nobody, 1).Ignored, Is.True);

        [Test]
        public void All_down_wins_even_as_the_last_hero_falls() =>
            Assert.That((BeamHuntRules.Evaluate(new HauntSnapshot(0, false, false), 6, 6), BeamHuntRules.Evaluate(new HauntSnapshot(0, false, false), 5, 6), BeamHuntRules.Evaluate(new HauntSnapshot(1, false, false), 5, 6)),
                Is.EqualTo((HauntWinner.Heroes, HauntWinner.Monsters, HauntWinner.None)));
    }
}
