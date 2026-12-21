using UnityEngine;

namespace Game.Core
{
    public readonly struct WallRun
    {
        public WallRun(Vector2 from, Vector2 to)
        {
            From = from;
            To = to;
        }

        public Vector2 From { get; }
        public Vector2 To { get; }
    }

    public readonly struct Doorway
    {
        public Doorway(Vector2 center, bool alongX)
        {
            Center = center;
            AlongX = alongX;
        }

        public Vector2 Center { get; }
        public bool AlongX { get; }
    }

    public readonly struct WallFace
    {
        public WallFace(string areaId, Vector2 from, Vector2 to, Vector2 normal)
        {
            AreaId = areaId;
            From = from;
            To = to;
            Normal = normal;
        }

        public string AreaId { get; }
        public Vector2 From { get; }
        public Vector2 To { get; }
        public Vector2 Normal { get; }
    }
}
