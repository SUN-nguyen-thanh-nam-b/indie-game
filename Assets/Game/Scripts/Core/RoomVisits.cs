using System.Collections.Generic;

namespace Game.Core
{
    public sealed class RoomVisits
    {
        readonly HashSet<GridCell> visited = new();

        public bool TryFirstVisit(GridCell cell) => visited.Add(cell);
    }
}
