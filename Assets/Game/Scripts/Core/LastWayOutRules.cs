using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Core
{
    public static class LastWayOutRules
    {
        public const string HallId = "hall";
        public const double DownSeconds = 20;
        public const double RespawnSeconds = 30;
        public const float OpenSeconds = 5f;
        public const float DoorRadius = 2f;
        public const float CarryPace = 0.75f;

        public static readonly Vector3 DoorInHall = new(5.4f, 0f, -7.7f);

        public static int ShadeCap(int living) => (living + 1) / 2;

        public static float Advance(float progress, float deltaSeconds, bool holderAtDoor) =>
            progress >= 1f ? 1f : holderAtDoor ? Mathf.Min(1f, progress + deltaSeconds / OpenSeconds) : 0f;

        public static GridCell KeyRoom(IReadOnlyList<GridCell> rooms, GridCell hall, IReadOnlyList<Vector3> heroPositions)
        {
            var others = rooms.Where(room => !room.Equals(hall)).ToList();
            return others.Count > 0 ? HauntRooms.Farthest(others, heroPositions) : hall;
        }

        public static HauntWinner Evaluate(HauntSnapshot snapshot, bool opened) =>
            opened ? HauntWinner.Heroes
            : snapshot.LivingHeroes == 0 ? HauntWinner.Monsters
            : HauntWinner.None;
    }
}
