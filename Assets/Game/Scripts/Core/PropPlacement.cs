using UnityEngine;

namespace Game.Core
{
    public readonly struct PropPlacement
    {
        public readonly string Prop;
        public readonly Vector2 Position;
        public readonly float Yaw;
        public readonly Vector2 Footprint;
        public readonly bool Solid;
        public readonly float Elevation;
        public readonly float Height;

        public PropPlacement(string prop, Vector2 position, float yaw, Vector2 footprint, bool solid, float elevation, float height)
        {
            Prop = prop;
            Position = position;
            Yaw = yaw;
            Footprint = footprint;
            Solid = solid;
            Elevation = elevation;
            Height = height;
        }
    }
}
