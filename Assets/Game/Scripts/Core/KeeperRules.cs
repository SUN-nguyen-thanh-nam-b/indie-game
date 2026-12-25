using UnityEngine;

namespace Game.Core
{
    public static class KeeperRules
    {
        public const string KeyId = "rusted_key";
        public const double ReturnSeconds = 12;
        public const float WatchRadius = 6f;

        public static bool Shields(bool keeperAlive, Vector3 keeper, Vector3 boss) => keeperAlive && Near.Within(keeper, boss, WatchRadius);

        public static HauntWinner Evaluate(HauntSnapshot snapshot, bool bossAlive) =>
            !bossAlive ? HauntWinner.Heroes
            : snapshot.LivingHeroes == 0 ? HauntWinner.Traitor
            : HauntWinner.None;
    }
}
