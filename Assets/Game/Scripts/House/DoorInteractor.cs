using System;
using Game.Core;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.House
{
    public sealed class DoorInteractor : NetworkBehaviour
    {
        const float Reach = 2.5f;

        [SerializeField] InputActionAsset controls;
        [SerializeField] Transform eyes;

        InputAction interact;
        DoorState targetState;

        public DoorView Target { get; private set; }
        public DoorState TargetState => targetState;
        public event Action TargetChanged;

        public override void OnNetworkSpawn()
        {
            if (!IsOwner)
            {
                enabled = false;
                return;
            }

            interact = controls.FindAction("Player/Interact", true);
        }

        void Update()
        {
            var target = FindTarget();
            var state = target != null ? target.State : DoorState.NoDoor;
            if (target != Target || state != targetState)
            {
                Target = target;
                targetState = state;
                TargetChanged?.Invoke();
            }

            if (interact.WasPressedThisFrame() && DoorPrompt.CanRequestOpen(state) && HouseNetwork.Instance != null)
            {
                var cell = target.Cell;
                HouseNetwork.Instance.RequestOpenDoorRpc(cell.X, cell.Z, cell.Floor, target.WorldSide);
            }
        }

        DoorView FindTarget()
        {
            var ray = new Ray(eyes.position, eyes.forward);
            return Physics.Raycast(ray, out var hit, Reach, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                ? hit.collider.GetComponent<DoorView>()
                : null;
        }
    }
}
