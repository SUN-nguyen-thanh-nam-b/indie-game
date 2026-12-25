using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Core
{
    public static class HauntRooms
    {
        public static GridCell Farthest(IEnumerable<GridCell> rooms, IReadOnlyList<Vector3> heroPositions)
        {
            var center = Center(heroPositions);
            var best = center;
            var bestDistance = -1;
            foreach (var room in rooms)
            {
                var distance = Steps(room, center);
                if (distance > bestDistance)
                {
                    best = room;
                    bestDistance = distance;
                }
            }

            return best;
        }

        public static IReadOnlyList<GridCell> PickSeals(IEnumerable<GridCell> rooms, IEnumerable<GridCell> startingRooms, int count, System.Random random)
        {
            var start = new HashSet<GridCell>(startingRooms);
            var all = rooms.Distinct().ToList();
            var picked = Shuffled(all.Where(room => !start.Contains(room)), random).Take(count).ToList();
            picked.AddRange(Shuffled(all.Where(start.Contains), random).Take(count - picked.Count));
            return picked;
        }

        public static IReadOnlyList<GridCell> PickObjectives(IEnumerable<GridCell> opened, IEnumerable<GridCell> startingRooms, int count, GridCell? preferred, System.Random random)
        {
            var rooms = opened.Distinct().ToList();
            var picked = new List<GridCell>();
            if (preferred is { } first && rooms.Contains(first) && count > 0)
            {
                picked.Add(first);
            }

            var rest = rooms.Where(room => !picked.Contains(room));
            picked.AddRange(PickSeals(rest, startingRooms, count - picked.Count, random));
            return picked;
        }

        public static IReadOnlyList<GridCell> Free(IEnumerable<GridCell> rooms, IEnumerable<GridCell> taken)
        {
            var all = rooms.ToList();
            var blocked = new HashSet<GridCell>(taken);
            var free = all.Where(room => !blocked.Contains(room)).ToList();
            return free.Count > 0 ? free : all;
        }

        public static IReadOnlyList<GridCell> Between(IEnumerable<GridCell> rooms, GridCell from, IReadOnlyList<Vector3> heroPositions, int count)
        {
            var center = Center(heroPositions);
            var way = rooms.Distinct().Where(room => !room.Equals(from) && !room.Equals(center))
                .OrderBy(room => Steps(room, from) + Steps(room, center)).Take(count).ToList();
            return Enumerable.Range(0, count).Select(i => way.Count > 0 ? way[i % way.Count] : from).ToList();
        }

        public static GridCell Apart(IEnumerable<GridCell> rooms, GridCell from, IReadOnlyList<Vector3> heroPositions)
        {
            var center = Center(heroPositions);
            return rooms.Where(room => !room.Equals(from))
                .OrderByDescending(room => Math.Min(Steps(room, from), Steps(room, center)))
                .DefaultIfEmpty(from).First();
        }

        public static bool IsNear(GridCell cell, Vector3 position, float radius) =>
            Near.Within(HouseGrid.ToWorld(cell), position, radius);

        static GridCell Center(IReadOnlyList<Vector3> heroPositions) => heroPositions.Count == 0
            ? new GridCell(0, 0, 0)
            : HouseGrid.ToCell(heroPositions.Aggregate(Vector3.zero, (sum, position) => sum + position) / heroPositions.Count);

        public static int Steps(GridCell a, GridCell b) => Math.Abs(a.X - b.X) + Math.Abs(a.Z - b.Z) + Math.Abs(a.Floor - b.Floor);

        static List<GridCell> Shuffled(IEnumerable<GridCell> cells, System.Random random)
        {
            var list = cells.ToList();
            for (var i = list.Count - 1; i > 0; i--)
            {
                var j = random.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }

            return list;
        }
    }
}
