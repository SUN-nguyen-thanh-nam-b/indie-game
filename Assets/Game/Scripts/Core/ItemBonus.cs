using System;
using System.Collections.Generic;

namespace Game.Core
{
    public static class ItemBonus
    {
        public static int For(Trait trait, IEnumerable<string> items)
        {
            var bonus = 0;
            foreach (var id in items)
            {
                var card = CardLibrary.Find(id);
                if (card == null || card.Kind != CardKind.Item)
                {
                    continue;
                }

                foreach (var effect in card.Outcomes[0].Effects)
                {
                    if (effect.Kind == EffectKind.ChangeTrait && effect.Trait == trait)
                    {
                        bonus += effect.Amount;
                    }
                }
            }

            return bonus;
        }

        public static int Level(TraitValue baseValue, int bonus) => Math.Min(TraitValue.Max, baseValue.Level + bonus);
    }
}
