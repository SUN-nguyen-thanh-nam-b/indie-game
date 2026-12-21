using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Core
{
    public sealed class RoomPlan
    {
        public RoomPlan(IEnumerable<RoomArea> areas, IEnumerable<AreaLink> links)
        {
            Areas = areas.ToList();
            Links = links.ToList();
        }

        public IReadOnlyList<RoomArea> Areas { get; }
        public IReadOnlyList<AreaLink> Links { get; }

        public RoomArea Main
        {
            get
            {
                foreach (var area in Areas)
                {
                    if (area.Bounds.Contains(Vector2.zero))
                    {
                        return area;
                    }
                }

                throw new InvalidOperationException("No area holds the room center.");
            }
        }

        public RoomArea Area(string id) =>
            TryGetArea(id, out var area) ? area : throw new ArgumentException($"No area '{id}' in this plan", nameof(id));

        public bool TryGetArea(string id, out RoomArea area)
        {
            foreach (var candidate in Areas)
            {
                if (candidate.Id == id)
                {
                    area = candidate;
                    return true;
                }
            }

            area = default;
            return false;
        }
    }
}
