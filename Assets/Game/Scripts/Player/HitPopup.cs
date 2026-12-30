using System;
using Unity.Netcode;
using UnityEngine;

namespace Game.Player
{
    public sealed class HitPopup : NetworkBehaviour
    {
        public const float Height = 2.1f;
        public const int Shielded = -1;
        public const int NoEffect = -2;

        public static event Action<Vector3, int> Shown;

        public void ShowServer(int damage)
        {
            if (!IsServer)
            {
                throw new InvalidOperationException("Only the server decides hits.");
            }

            ShowRpc(transform.position + Vector3.up * Height, damage);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void ShowRpc(Vector3 position, int damage) => Shown?.Invoke(position, damage);
    }
}
