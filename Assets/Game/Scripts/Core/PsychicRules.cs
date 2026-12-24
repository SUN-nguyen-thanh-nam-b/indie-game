using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    public readonly struct PsychicCandidate
    {
        public PsychicCandidate(Vector3 position, bool hostile, bool alive, bool visible)
        {
            Position = position;
            Hostile = hostile;
            Alive = alive;
            Visible = visible;
        }

        public Vector3 Position { get; }
        public bool Hostile { get; }
        public bool Alive { get; }
        public bool Visible { get; }
    }

    public static class PsychicRules
    {
        public const float Range = 12f;

        public static bool HasAttack(bool granted, IEnumerable<string> items) => granted || ItemBonus.HasPsychicAttack(items);

        public const float BoltSpeed = 9f;
        public const float Cooldown = 8f;
        public const float AimHalfAngle = 15f;
        public const float ArriveDistance = 0.5f;
        public const float MissMinAngle = 10f;
        public const float MissMaxAngle = 20f;

        public static int PickTarget(Vector3 origin, Vector3 aim, IReadOnlyList<PsychicCandidate> candidates)
        {
            var best = -1;
            var bestAngle = float.MaxValue;
            for (var i = 0; i < candidates.Count; i++)
            {
                var candidate = candidates[i];
                var offset = candidate.Position - origin;
                if (!Eligible(candidate, offset.magnitude))
                {
                    continue;
                }

                var angle = Vector3.Angle(aim, offset);
                if (angle <= AimHalfAngle && angle < bestAngle)
                {
                    best = i;
                    bestAngle = angle;
                }
            }

            return best;
        }

        public static int PickNearest(Vector3 origin, IReadOnlyList<PsychicCandidate> candidates)
        {
            var best = -1;
            var bestDistance = float.MaxValue;
            for (var i = 0; i < candidates.Count; i++)
            {
                var distance = Vector3.Distance(origin, candidates[i].Position);
                if (Eligible(candidates[i], distance) && distance < bestDistance)
                {
                    best = i;
                    bestDistance = distance;
                }
            }

            return best;
        }

        static bool Eligible(PsychicCandidate candidate, float distance) =>
            candidate.Hostile && candidate.Alive && candidate.Visible && distance <= Range;

        public static bool CanCast(bool canFight, bool alive, bool hasItem, double now, double readyAt) =>
            canFight && alive && hasItem && now >= readyAt;

        public static Vector3 MissDirection(Vector3 toTarget, System.Random random)
        {
            var forward = toTarget.normalized;
            var side = Vector3.up - Vector3.Dot(Vector3.up, forward) * forward;
            var axis = side.sqrMagnitude > 1e-4f ? side.normalized : Vector3.right;
            var angle = MissMinAngle + (float)random.NextDouble() * (MissMaxAngle - MissMinAngle);
            var sign = random.Next(2) == 0 ? -1f : 1f;
            return (Quaternion.AngleAxis(sign * angle, axis) * forward).normalized;
        }
    }
}
