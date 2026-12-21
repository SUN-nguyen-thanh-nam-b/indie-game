using System.Collections.Generic;

namespace Game.Core
{
    public readonly struct CardResult
    {
        public CardResult(TraitSheet traits, bool hasWalkie, int outcomeIndex)
        {
            Traits = traits;
            HasWalkie = hasWalkie;
            OutcomeIndex = outcomeIndex;
        }

        public TraitSheet Traits { get; }
        public bool HasWalkie { get; }
        public int OutcomeIndex { get; }
    }

    public static class CardResolver
    {
        public static CardResult Resolve(CardDefinition card, IReadOnlyList<int> faces, TraitSheet traits, bool hasWalkie)
        {
            var total = 0;
            foreach (var face in faces)
            {
                total += face;
            }

            var index = card.OutcomeIndexFor(total);
            foreach (var effect in card.Outcomes[index].Effects)
            {
                switch (effect.Kind)
                {
                    case EffectKind.ChangeTrait when card.Kind != CardKind.Item:
                        traits = traits.Apply(effect.Trait, effect.Amount);
                        break;
                    case EffectKind.LoseWalkie:
                        hasWalkie = false;
                        break;
                    case EffectKind.GainWalkie:
                        hasWalkie = true;
                        break;
                }
            }

            return new CardResult(traits, hasWalkie, index);
        }
    }
}
