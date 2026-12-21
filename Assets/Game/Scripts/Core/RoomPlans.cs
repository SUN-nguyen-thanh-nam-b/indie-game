using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    public static partial class RoomPlans
    {
        static Dictionary<string, RoomPlan> byRoom;

        static Dictionary<string, RoomPlan> ByRoom => byRoom ??= Merge(GroundPlans(), UpperPlans(), BothFloorPlans());

        public static bool Has(string roomId) => roomId != null && ByRoom.ContainsKey(roomId);

        public static RoomPlan For(string roomId) =>
            Has(roomId) ? ByRoom[roomId] : throw new ArgumentException($"No floor plan for room '{roomId}'", nameof(roomId));

        public static Rect Usable(string roomId, string areaId) => RoomPlanWalls.Usable(For(roomId), areaId);

        static Dictionary<string, RoomPlan> Merge(params Dictionary<string, RoomPlan>[] groups)
        {
            var merged = new Dictionary<string, RoomPlan>();
            foreach (var group in groups)
            {
                foreach (var pair in group)
                {
                    merged.Add(pair.Key, pair.Value);
                }
            }

            return merged;
        }

        static PlanBuilder Plan(params RoomArea[] areas) => new(areas);

        static RoomArea Area(string id, float xMin, float zMin, float xMax, float zMax, RoomTheme theme) =>
            new(id, Rect.MinMaxRect(xMin, zMin, xMax, zMax), theme);

        sealed class PlanBuilder
        {
            readonly RoomArea[] areas;
            readonly List<AreaLink> links = new();

            public PlanBuilder(RoomArea[] areas)
            {
                this.areas = areas;
            }

            public PlanBuilder Link(string a, string b, float along)
            {
                links.Add(new AreaLink(a, b, along));
                return this;
            }

            public PlanBuilder Open(string a, string b)
            {
                links.Add(new AreaLink(a, b, 0f, open: true));
                return this;
            }

            public static implicit operator RoomPlan(PlanBuilder builder) => new(builder.areas, builder.links);
        }
    }
}
