using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    public enum EchoMode : byte
    {
        Waiting,
        Hunting,
        Chasing,
        WindingUp,
    }

    public readonly struct EchoState
    {
        public EchoState(EchoMode mode, ulong target, double since, double lastTeleportAt)
        {
            Mode = mode;
            Target = target;
            Since = since;
            LastTeleportAt = lastTeleportAt;
        }

        public EchoMode Mode { get; }
        public ulong Target { get; }
        public double Since { get; }
        public double LastTeleportAt { get; }

        public override string ToString() => $"{Mode} target={Target} since={Since} lastTeleport={LastTeleportAt}";
    }

    public static class EchoBossRules
    {
        public const float WakeRadius = 8f;
        public const float GiveUpDistance = 25f;
        public const double IdleSeconds = 30;
        public const double TeleportCooldown = 10;
        public const float TeleportDistance = 2f;
        public const double WindUpSeconds = 1;
        public const float Speed = 3f;

        public static EchoState Think(EchoState s, Vector3 boss, IReadOnlyList<(ulong id, Vector3 position)> living, (ulong id, double at)? press, double now)
        {
            if (press is { } p && Find(living, p.id, out _))
                return now - s.LastTeleportAt >= TeleportCooldown
                    ? new EchoState(EchoMode.WindingUp, p.id, now, now)
                    : new EchoState(EchoMode.Hunting, p.id, now, s.LastTeleportAt);

            if (s.Mode == EchoMode.Waiting)
            {
                if (!Nearest(living, boss, out var id, out var distance))
                    return s;
                if (distance <= WakeRadius)
                    return new EchoState(EchoMode.Chasing, id, now, s.LastTeleportAt);
                return now - s.Since >= IdleSeconds ? new EchoState(EchoMode.Hunting, id, now, s.LastTeleportAt) : s;
            }

            if (!Find(living, s.Target, out var target))
                return Wait(s, now);
            var away = Vector3.Distance(boss, target);
            return s.Mode switch
            {
                EchoMode.WindingUp => now - s.Since >= WindUpSeconds ? new EchoState(EchoMode.Chasing, s.Target, now, s.LastTeleportAt) : s,
                EchoMode.Hunting => away <= GiveUpDistance ? new EchoState(EchoMode.Chasing, s.Target, now, s.LastTeleportAt) : s,
                _ => away > GiveUpDistance ? Wait(s, now) : s,
            };
        }

        public static Vector3 TeleportPoint(Vector3 boss, Vector3 presser)
        {
            var toward = new Vector3(boss.x - presser.x, 0f, boss.z - presser.z);
            var direction = toward.sqrMagnitude < 0.0001f ? Vector3.back : toward.normalized;
            return presser + direction * TeleportDistance;
        }

        static EchoState Wait(EchoState s, double now) => new EchoState(EchoMode.Waiting, 0, now, s.LastTeleportAt);

        static bool Find(IReadOnlyList<(ulong id, Vector3 position)> living, ulong id, out Vector3 position)
        {
            foreach (var (other, at) in living)
            {
                if (other != id)
                    continue;
                position = at;
                return true;
            }

            position = default;
            return false;
        }

        static bool Nearest(IReadOnlyList<(ulong id, Vector3 position)> living, Vector3 boss, out ulong id, out float distance)
        {
            id = 0;
            distance = float.MaxValue;
            foreach (var (other, at) in living)
            {
                var d = Vector3.Distance(boss, at);
                if (d < distance)
                    (id, distance) = (other, d);
            }

            return living.Count > 0;
        }
    }
}
