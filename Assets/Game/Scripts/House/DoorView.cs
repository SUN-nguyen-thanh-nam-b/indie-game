using Game.Core;
using UnityEngine;

namespace Game.House
{
    public sealed class DoorView : MonoBehaviour
    {
        [SerializeField] DoorSide localSide;
        [SerializeField] Renderer panel;
        [SerializeField] Collider blocker;
        [SerializeField] Material closedMaterial;
        [SerializeField] Material sealedMaterial;

        public DoorSide LocalSide => localSide;
        public GridCell Cell { get; private set; }
        public DoorSide WorldSide { get; private set; }
        public DoorState State { get; private set; } = DoorState.Unexplored;

        public void Bind(GridCell cell, int rotation)
        {
            Cell = cell;
            WorldSide = Doors.Rotate(localSide, rotation);
        }

        public void Apply(DoorState state)
        {
            State = state;
            var closed = state != DoorState.Open;
            panel.enabled = closed;
            blocker.enabled = closed;
            panel.sharedMaterial = state == DoorState.Sealed ? sealedMaterial : closedMaterial;
        }
    }
}
