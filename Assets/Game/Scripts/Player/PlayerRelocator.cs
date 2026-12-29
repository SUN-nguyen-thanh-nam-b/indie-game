using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(CharacterController), typeof(NetworkTransform))]
    public sealed class PlayerRelocator : NetworkBehaviour
    {
        public void MoveServer(Vector3 position) => MoveRpc(position);

        // Others see a jump, not a slide through the walls with running legs.
        [Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Server)]
        void MoveRpc(Vector3 position)
        {
            var body = GetComponent<CharacterController>();
            var wasEnabled = body.enabled;
            body.enabled = false;
            GetComponent<NetworkTransform>().Teleport(position, transform.rotation, transform.localScale);
            Physics.SyncTransforms();
            body.enabled = wasEnabled;
        }
    }
}
