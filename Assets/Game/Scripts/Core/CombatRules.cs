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
        int DefenceLevel(AttackKind kind);
        void TakeHitServer(int damage, AttackKind kind);
    }

    public static class CombatRules
    {
        public const float PlayerReach = 2f;
        public const float PlayerCooldown = 0.7f;

        public static bool AreHostile(CombatSide attacker, CombatSide target) =>
            (attacker == CombatSide.Hero) != (target == CombatSide.Hero);
    }
}
