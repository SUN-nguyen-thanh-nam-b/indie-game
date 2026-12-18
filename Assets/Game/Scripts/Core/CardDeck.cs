using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    public sealed class CardDeck
    {
        readonly List<string> cards;

        public CardDeck(IEnumerable<string> cardIds, int seed)
        {
            cards = cardIds.ToList();
            var random = new System.Random(seed);
            for (var i = cards.Count - 1; i > 0; i--)
            {
                var j = random.Next(i + 1);
                (cards[i], cards[j]) = (cards[j], cards[i]);
            }
        }

        public bool TryDraw(out string cardId)
        {
            if (cards.Count == 0)
            {
                cardId = null;
                return false;
            }

            cardId = cards[cards.Count - 1];
            cards.RemoveAt(cards.Count - 1);
            return true;
        }
    }
}
