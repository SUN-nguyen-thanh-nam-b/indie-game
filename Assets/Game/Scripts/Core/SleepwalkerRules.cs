using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    public static class SleepwalkerRules
    {
        public const string StartId = "nursery";
        public const string GoalId = "chapel";
        public const float Speed = 1.5f;
        public const float Leash = 12f;
        public const float FollowGap = 2f;
        public const float TouchRadius = 1.8f;
        public const float HuntRadius = 15f;
        public const float LeaderRadius = 4f;
        public const float ArriveSeconds = 5f;
        public const double GuardSeconds = 3;
        public const double RespawnSeconds = 30;
        public const int MaxTouches = 3;

        const int ApartSteps = 3;

        public static (GridCell start, GridCell goal) PickWay(IReadOnlyList<(string id, GridCell cell)> rooms)
        {
            var open = rooms.ToDictionary(room => room.id, room => room.cell);
            if (open.TryGetValue(StartId, out var nursery) && open.TryGetValue(GoalId, out var chapel) && HauntRooms.Steps(nursery, chapel) >= ApartSteps)
            {
                return (nursery, chapel);
            }

            var pairs = from first in Enumerable.Range(0, rooms.Count)
                        from second in Enumerable.Range(first + 1, rooms.Count - first - 1)
                        select (rooms[first].cell, rooms[second].cell);
            return pairs.OrderByDescending(pair => HauntRooms.Steps(pair.Item1, pair.Item2)).First();
        }

        public static bool Walks(float distance, bool lit) => !lit && distance > FollowGap && distance <= Leash;

        public static bool CanTouch(bool led, double now, double guardedUntil) => led && now >= guardedUntil;

        public static float Arrive(float seconds, float deltaSeconds, bool adaInGoal, bool leaderNear) =>
            adaInGoal && leaderNear ? seconds + deltaSeconds : 0f;

        public static HauntWinner Evaluate(HauntSnapshot snapshot, float arrived, int touches)
        {
            if (arrived >= ArriveSeconds)
            {
                return HauntWinner.Heroes;
            }

            return touches >= MaxTouches || snapshot.LivingHeroes == 0 ? HauntWinner.Monsters : HauntWinner.None;
        }
    }
}
