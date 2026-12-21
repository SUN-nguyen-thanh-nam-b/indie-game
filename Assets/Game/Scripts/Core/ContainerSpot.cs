using UnityEngine;

namespace Game.Core
{
    public enum ContainerKind
    {
        Drawer,
        Cupboard,
        Wardrobe,
        Chest,
        Crate,
    }

    public readonly struct ContainerSpot
    {
        public ContainerSpot(ContainerKind kind, Vector2 position, float yaw, float height)
        {
            Kind = kind;
            Position = position;
            Yaw = yaw;
            Height = height;
        }

        public ContainerKind Kind { get; }
        public Vector2 Position { get; }
        public float Yaw { get; }
        public float Height { get; }
    }
}
