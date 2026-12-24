using System.Collections.Generic;

namespace Game.Core
{
    public enum CardKind
    {
        Event,
        Item,
        Omen,
    }

    public enum EffectKind
    {
        ChangeTrait,
        LoseWalkie,
        GainWalkie,
        PsychicAttack,
    }

    public readonly struct CardEffect
    {
        CardEffect(EffectKind kind, Trait trait, int amount)
        {
            Kind = kind;
            Trait = trait;
            Amount = amount;
        }

        public EffectKind Kind { get; }
        public Trait Trait { get; }
        public int Amount { get; }

        public static CardEffect LoseWalkie => new(EffectKind.LoseWalkie, default, 0);
        public static CardEffect GainWalkie => new(EffectKind.GainWalkie, default, 0);
        public static CardEffect PsychicAttack => new(EffectKind.PsychicAttack, default, 0);

        public static CardEffect ChangeTrait(Trait trait, int amount) => new(EffectKind.ChangeTrait, trait, amount);
    }

    public readonly struct CardOutcome
    {
        public CardOutcome(int minTotal, params CardEffect[] effects)
        {
            MinTotal = minTotal;
            Effects = effects;
        }

        public int MinTotal { get; }
        public IReadOnlyList<CardEffect> Effects { get; }
    }

    public sealed class CardDefinition
    {
        public CardDefinition(string id, CardKind kind, Trait? rollTrait, params CardOutcome[] outcomes)
        {
            Id = id;
            Kind = kind;
            RollTrait = rollTrait;
            Outcomes = outcomes;
        }

        public string Id { get; }
        public CardKind Kind { get; }
        public Trait? RollTrait { get; }
        public IReadOnlyList<CardOutcome> Outcomes { get; }

        public int OutcomeIndexFor(int total)
        {
            var index = 0;
            for (var i = 1; i < Outcomes.Count; i++)
            {
                if (total >= Outcomes[i].MinTotal)
                {
                    index = i;
                }
            }

            return index;
        }
    }
}
