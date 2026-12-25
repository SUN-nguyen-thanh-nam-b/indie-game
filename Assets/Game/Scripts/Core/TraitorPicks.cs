using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Core
{
    public static class TraitorPicks
    {
        public static ulong Holder(ulong? holder, ulong omenOpener) => holder ?? omenOpener;

        public const float LonelyTie = 0.5f;

        public static ulong Loneliest(IReadOnlyList<(ulong id, Vector3 position, int knowledge)> players, ulong omenOpener, System.Random random)
        {
            var gaps = players.Select(player => (player, gap: NearestGap(player, players))).ToList();
            var widest = gaps.Max(entry => entry.gap);
            var tied = gaps.Where(entry => entry.gap >= widest - LonelyTie).Select(entry => entry.player).ToList();
            if (tied.Any(player => player.id == omenOpener))
            {
                return omenOpener;
            }

            var wisest = tied.Max(player => player.knowledge);
            var best = tied.Where(player => player.knowledge == wisest).ToList();
            return best[random.Next(best.Count)].id;
        }

        public static ulong Smartest(IReadOnlyList<(ulong id, int knowledge)> players, ulong omenOpener, System.Random random) =>
            Highest(players, omenOpener, random);

        public static ulong Shakiest(IReadOnlyList<(ulong id, int sanity)> players, ulong omenOpener, System.Random random) =>
            Highest(players.Select(player => (player.id, -player.sanity)).ToList(), omenOpener, random);

        public static ulong Opener(IReadOnlyList<(ulong id, int knowledge)> players, ulong omenOpener, System.Random random) =>
            players.Any(player => player.id == omenOpener)
                ? omenOpener
                : Highest(players.Select(player => (player.id, -player.knowledge)).ToList(), omenOpener, random);

        static ulong Highest(IReadOnlyList<(ulong id, int score)> players, ulong omenOpener, System.Random random)
        {
            var top = players.Max(player => player.score);
            var tied = players.Where(player => player.score == top).ToList();
            return tied.Any(player => player.id == omenOpener) ? omenOpener : tied[random.Next(tied.Count)].id;
        }

        static float NearestGap((ulong id, Vector3 position, int knowledge) player, IReadOnlyList<(ulong id, Vector3 position, int knowledge)> players)
        {
            var others = players.Where(other => other.id != player.id).Select(other => Vector3.Distance(other.position, player.position)).ToList();
            return others.Count == 0 ? float.MaxValue : others.Min();
        }
    }
}
