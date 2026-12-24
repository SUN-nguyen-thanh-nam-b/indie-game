using Game.Core;
using UnityEngine;

namespace Game.Player
{
    public static class CombatHits
    {
        public static readonly System.Random ServerRandom = new();

        public static int Resolve(IDamageable target, int attackerLevel, AttackKind kind, System.Random random)
        {
            if (!target.IsAlive)
            {
                return 0;
            }

            var damage = CombatContest.Resolve(attackerLevel, target.DefenceLevel(kind), random);
            var body = target as Component;
            if (body != null && body.TryGetComponent<HitPopup>(out var popup))
            {
                popup.ShowServer(damage);
            }

            if (damage > 0)
            {
                if (body != null && body.TryGetComponent<HitFlash>(out var flash))
                {
                    flash.FlashServer();
                }

                target.TakeHitServer(damage, kind);
            }

            return damage;
        }
    }
}
