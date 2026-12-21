using UnityEngine;

namespace Game.Core
{
    public readonly struct RoomArea
    {
        public RoomArea(string id, Rect bounds, RoomTheme theme)
        {
            Id = id;
            Bounds = bounds;
            Theme = theme;
        }

        public string Id { get; }
        public Rect Bounds { get; }
        public RoomTheme Theme { get; }
    }
}
