using Game.Core;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    public sealed class GhostSignal : NetworkBehaviour
    {
        const float ChestHeight = 1.2f;

        [SerializeField] InputActionAsset controls;
        [SerializeField] GameObject mistPrefab;

        public readonly NetworkVariable<double> LastAt = new(double.NegativeInfinity);

        InputAction key;
        PlayerLife life;

        public override void OnNetworkSpawn()
        {
            life = GetComponent<PlayerLife>();
            if (!IsOwner)
            {
                return;
            }

            key = controls.FindAction("Player/Flashlight", true);
            key.performed += OnKey;
            key.Enable();
        }

        public override void OnNetworkDespawn()
        {
            if (key != null)
            {
                key.performed -= OnKey;
            }
        }

        void OnKey(InputAction.CallbackContext context)
        {
            if (life.IsGhost.Value && !life.AwaitingReturn.Value)
            {
                SignalRpc();
            }
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void SignalRpc()
        {
            var now = NetworkManager.ServerTime.Time;
            if (!GhostSignalRules.CanSignal(life.IsGhost.Value, life.AwaitingReturn.Value, now, LastAt.Value))
            {
                return;
            }

            LastAt.Value = now;
            ShowRpc(transform.position + Vector3.up * ChestHeight);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void ShowRpc(Vector3 at)
        {
            Instantiate(mistPrefab, at, Quaternion.identity);
        }
    }
}
