using System.Collections.Generic;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class CardDeckTests
    {
        static readonly string[] Ids = { "a", "b", "b", "c", "d" };

        static List<string> DrawAll(CardDeck deck)
        {
            var drawn = new List<string>();
            while (deck.TryDraw(out var id))
            {
                drawn.Add(id);
            }

            return drawn;
        }

        [Test]
        public void Every_card_is_drawn_once_then_the_deck_is_empty()
        {
            var deck = new CardDeck(Ids, seed: 5);

            Assert.That(DrawAll(deck), Is.EquivalentTo(Ids));
            Assert.That(deck.TryDraw(out var none), Is.False);
            Assert.That(none, Is.Null);
        }

        [Test]
        public void Same_seed_draws_in_the_same_order()
        {
            Assert.That(DrawAll(new CardDeck(Ids, 9)), Is.EqualTo(DrawAll(new CardDeck(Ids, 9))));
        }

        [Test]
        public void Empty_deck_draws_nothing()
        {
            Assert.That(new CardDeck(new string[0], 1).TryDraw(out _), Is.False);
        }
    }
}
