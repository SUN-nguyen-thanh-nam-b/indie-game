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
    }
}
