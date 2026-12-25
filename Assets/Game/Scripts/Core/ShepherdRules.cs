using System;

namespace Game.Core
{
    public readonly struct FlockCall
    {
        public FlockCall(ulong? target, double until)
        {
            Target = target;
            Until = until;
        }

        public ulong? Target { get; }
        public double Until { get; }
    }

    public static class ShepherdRules
    {
        public const float CallRadius = 12f;
        public const double KeepSeconds = 3;
        public const double RespawnSeconds = 20;

        public static int FlockSize(int players) => Math.Max(1, players - 1);

        public static FlockCall Think(FlockCall call, ulong? lit, double now) =>
            lit != null ? new FlockCall(lit, now + KeepSeconds) : now < call.Until ? call : default;

        public static HauntWinner Evaluate(HauntSnapshot snapshot) =>
            !snapshot.TraitorAlive ? HauntWinner.Heroes
            : snapshot.LivingHeroes == 0 ? HauntWinner.Traitor
            : HauntWinner.None;
    }
}
