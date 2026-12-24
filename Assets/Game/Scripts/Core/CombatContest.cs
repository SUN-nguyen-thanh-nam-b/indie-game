using System;
using System.Linq;

namespace Game.Core
{
    public enum AttackKind
    {
        Physical,
        Psychic,
    }

    public static class CombatContest
    {
        public const int MaxDamage = 2;

        public static int DiceFor(int level) => Math.Max(1, level);

        public static Trait RollTrait(AttackKind kind) =>
            kind == AttackKind.Psychic ? Trait.Sanity : Trait.Might;

        public static int DamageFor(int attackTotal, int defendTotal) =>
            Math.Clamp(attackTotal - defendTotal, 0, MaxDamage);

        public static int Resolve(int attackerLevel, int defenderLevel, Random random)
        {
            int attack = Dice.Roll(DiceFor(attackerLevel), random).Sum();
            int defend = Dice.Roll(DiceFor(defenderLevel), random).Sum();
            return DamageFor(attack, defend);
        }
    }
}
