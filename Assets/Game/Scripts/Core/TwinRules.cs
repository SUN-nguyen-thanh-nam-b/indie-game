using UnityEngine;

namespace Game.Core
{
    public static class TwinRules
    {
        public const double DownSeconds = 20;
        public const float TogetherRadius = 6f;
        public const float ApartRadius = 7f;
        public const float HuntRadius = 10f;

        public static MonsterStats Stats(int heroes, bool together)
        {
            var boss = MonsterKinds.StatsFor(MonsterKind.Boss, heroes);
            return new MonsterStats(boss.Health / 2, together ? 7 : boss.Dice, boss.Speed, boss.Reach, boss.Cooldown);
        }

        public static bool Together(bool was, bool bothUp, Vector3 ada, Vector3 edwin) =>
            bothUp && Near.Within(ada, edwin, was ? ApartRadius : TogetherRadius);

        public static int RisenHealth(int maxHealth) => (maxHealth + 1) / 2;

        public static HauntWinner Evaluate(HauntSnapshot snapshot, bool adaUp, bool edwinUp) => WallsHungerRules.Evaluate(snapshot, adaUp || edwinUp);
    }
}
