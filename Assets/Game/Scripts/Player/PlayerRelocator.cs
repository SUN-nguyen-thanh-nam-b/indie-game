using Unity.Netcode;
using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerRelocator : NetworkBehaviour
    {
        public void MoveServer(Vector3 position) => MoveRpc(position);

        [Rpc(SendTo.Owner)]
        void MoveRpc(Vector3 position)
        {
            var body = GetComponent<CharacterController>();
            var wasEnabled = body.enabled;
            body.enabled = false;
            transform.position = position;
            Physics.SyncTransforms();
            body.enabled = wasEnabled;
        }
    }
}
