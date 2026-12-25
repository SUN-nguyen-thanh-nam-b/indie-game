using System;

namespace Game.Core
{
    public enum MonsterKind
    {
        Shade,
        Boss,
    }

    public readonly struct MonsterStats
    {
        public MonsterStats(int health, int dice, float speed, float reach, float cooldown)
        {
            Health = health;
            Dice = dice;
            Speed = speed;
            Reach = reach;
            Cooldown = cooldown;
        }

        public int Health { get; }
        public int Dice { get; }
        public float Speed { get; }
        public float Reach { get; }
        public float Cooldown { get; }

        public MonsterStats WithDice(int dice) => new(Health, dice, Speed, Reach, Cooldown);
    }

    public static class MonsterKinds
    {
        const float Reach = 1.8f;
        const float Cooldown = 1.2f;
        const int BossHealthPerHero = 6;

        public static MonsterStats StatsFor(MonsterKind kind, int heroCount) => kind switch
        {
            MonsterKind.Boss => new MonsterStats(BossHealthPerHero * Math.Max(1, heroCount), 5, 3f, Reach, Cooldown),
            _ => new MonsterStats(3, 3, 3.5f, Reach, Cooldown),
        };
    }
}
