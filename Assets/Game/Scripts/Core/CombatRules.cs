namespace Game.Core
{
    public enum CombatSide
    {
        Hero,
        Traitor,
        Monster,
    }

    public interface IDamageable
    {
        CombatSide Side { get; }
        bool IsAlive { get; }
        void TakeHitServer(int damage);
    }

    public static class CombatRules
    {
        public const float PlayerReach = 2f;
        public const float PlayerCooldown = 0.7f;

        const int StrongMight = 6;

        public static bool AreHostile(CombatSide attacker, CombatSide target) =>
            (attacker == CombatSide.Hero) != (target == CombatSide.Hero);

        public static int PlayerDamage(int attackerMight) => attackerMight >= StrongMight ? 2 : 1;
    }
}
