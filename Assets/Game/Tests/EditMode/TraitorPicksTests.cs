using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class TraitorPicksTests
    {
        [Test]
        public void Doll_holder_is_the_traitor_else_the_omen_opener() =>
            Assert.That((TraitorPicks.Holder(7, 3), TraitorPicks.Holder(null, 3)), Is.EqualTo((7UL, 3UL)));

        [Test]
        public void Loneliest_player_is_farthest_from_their_nearest_neighbour()
        {
            var players = new[] { (1UL, new Vector3(0, 0, 0), 4), (2UL, new Vector3(1, 0, 0), 4), (3UL, new Vector3(10, 0, 0), 4) };
            Assert.That(TraitorPicks.Loneliest(players, 99, new System.Random(1)), Is.EqualTo(3UL));
        }

        [Test]
        public void Near_tie_goes_to_the_omen_opener_then_knowledge()
        {
            var players = new[] { (1UL, new Vector3(0, 0, 0), 3), (2UL, new Vector3(10, 0, 0), 5), (3UL, new Vector3(-10.3f, 0, 0), 4) };
            Assert.That(TraitorPicks.Loneliest(players, 3, new System.Random(1)), Is.EqualTo(3UL));
            Assert.That(TraitorPicks.Loneliest(players, 99, new System.Random(1)), Is.EqualTo(2UL));
        }

        [Test]
        public void A_lone_player_is_picked() =>
            Assert.That(TraitorPicks.Loneliest(new[] { (4UL, Vector3.zero, 1) }, 99, new System.Random(1)), Is.EqualTo(4UL));

        [Test]
        public void Smartest_player_ties_go_to_the_opener() =>
            Assert.That(TraitorPicks.Smartest(new[] { (1UL, 5), (2UL, 6), (3UL, 6) }, 3, new System.Random(1)), Is.EqualTo(3UL));

        [Test]
        public void Smartest_player_without_the_opener_in_the_tie_is_one_of_the_tied() =>
            Assert.That(TraitorPicks.Smartest(new[] { (1UL, 5), (2UL, 6), (3UL, 6) }, 1, new System.Random(1)), Is.EqualTo(2UL).Or.EqualTo(3UL));

        [Test]
        public void Smartest_player_alone_at_the_top_wins() =>
            Assert.That(TraitorPicks.Smartest(new[] { (1UL, 7), (2UL, 6), (3UL, 6) }, 3, new System.Random(1)), Is.EqualTo(1UL));

        [Test]
        public void Omen_opener_is_the_heir_and_the_least_wise_stands_in()
        {
            var players = new (ulong, int)[] { (1, 5), (2, 3), (3, 6) };
            Assert.That(TraitorPicks.Opener(players, 3, new System.Random(1)), Is.EqualTo(3));
            Assert.That(TraitorPicks.Opener(players, 9, new System.Random(1)), Is.EqualTo(2));
        }
    }
}
