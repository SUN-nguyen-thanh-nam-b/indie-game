using System.Collections.Generic;

namespace Game.Core
{
    public static class MeleeTargeting
    {
        public static IDamageable Pick(IDamageable attacker, IEnumerable<(IDamageable target, float distance)> candidates)
        {
            IDamageable best = null;
            var bestDistance = float.MaxValue;
            foreach (var (target, distance) in candidates)
            {
                if (target == attacker || !target.IsAlive || !CombatRules.AreHostile(attacker.Side, target.Side) || distance >= bestDistance)
                {
                    continue;
                }

                best = target;
                bestDistance = distance;
            }

            return best;
        }
    }
}
