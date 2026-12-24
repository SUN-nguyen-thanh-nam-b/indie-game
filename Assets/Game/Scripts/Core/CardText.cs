using System.Collections.Generic;

namespace Game.Core
{
    public static class CardText
    {
        public const string LoseWalkieKey = "effect.lose_walkie";
        public const string GainWalkieKey = "effect.gain_walkie";
        public const string PsychicAttackKey = "effect.psychic_attack";

        public static string TitleKey(string cardId) => $"card.{cardId}.title";

        public static string BodyKey(string cardId) => $"card.{cardId}.body";

        public static string ResultKey(string cardId, int index) => $"card.{cardId}.result{index}";

        public static string TraitKey(Trait trait) => trait switch
        {
            Trait.Might => "trait.might",
            Trait.Speed => "trait.speed",
            Trait.Sanity => "trait.sanity",
            _ => "trait.knowledge",
        };

        public static IEnumerable<string> AllKeys()
        {
            foreach (var trait in new[] { Trait.Might, Trait.Speed, Trait.Sanity, Trait.Knowledge })
            {
                yield return TraitKey(trait);
            }

            foreach (var card in CardLibrary.All)
            {
                yield return TitleKey(card.Id);
                yield return BodyKey(card.Id);
                if (card.Kind != CardKind.Event)
                {
                    continue;
                }

                for (var i = 0; i < card.Outcomes.Count; i++)
                {
                    yield return ResultKey(card.Id, i);
                }
            }
        }
    }
}
