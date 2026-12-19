using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    public static class MonsterTargeting
    {
        public static int ChooseNearest(Vector3 from, IReadOnlyList<(Vector3 position, bool hostile, bool alive)> candidates)
        {
            var best = -1;
            var bestDistance = float.MaxValue;
            for (var i = 0; i < candidates.Count; i++)
            {
                var (position, hostile, alive) = candidates[i];
                var distance = (position - from).sqrMagnitude;
                if (hostile && alive && distance < bestDistance)
                {
                    best = i;
                    bestDistance = distance;
                }
            }

            return best;
        }
    }
}
