using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;

namespace Game.UI
{
    public static class CardPanelText
    {
        public static IEnumerable<string> KeysFor(CardDefinition card, int outcomeIndex)
        {
            yield return CardText.TitleKey(card.Id);
            yield return CardText.BodyKey(card.Id);
            if (card.RollTrait is { } rollTrait)
            {
                yield return CardText.TraitKey(rollTrait);
            }

            if (card.Kind == CardKind.Event)
            {
                yield return CardText.ResultKey(card.Id, outcomeIndex);
            }

            foreach (var effect in card.Outcomes[outcomeIndex].Effects)
            {
                yield return EffectKey(effect);
            }
        }

        public static string DiceLine(CardDefinition card, IReadOnlyList<int> faces, Func<string, string> text)
        {
            if (card.RollTrait is not { } trait)
            {
                return "";
            }

            var shownFaces = faces.Count == 0 ? "—" : string.Join(" ", faces);
            return $"{text(CardText.TraitKey(trait))}: {shownFaces} = {faces.Sum()}";
        }

        public static string EffectsLine(CardOutcome outcome, Func<string, string> text)
        {
            return string.Join(", ", outcome.Effects.Select(effect => effect.Kind == EffectKind.ChangeTrait
                ? $"{text(EffectKey(effect))} {Signed(effect.Amount)}"
                : text(EffectKey(effect))));
        }

        static string EffectKey(CardEffect effect) => effect.Kind switch
        {
            EffectKind.LoseWalkie => CardText.LoseWalkieKey,
            EffectKind.GainWalkie => CardText.GainWalkieKey,
            EffectKind.PsychicAttack => CardText.PsychicAttackKey,
            _ => CardText.TraitKey(effect.Trait),
        };

        static string Signed(int amount) => amount < 0 ? $"−{-amount}" : $"+{amount}";
    }
}
