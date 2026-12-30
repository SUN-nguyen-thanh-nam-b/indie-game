using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;

namespace Game.Haunt
{
    public sealed class HauntAnnouncer : NetworkBehaviour
    {
        public const string AreaPrefix = "area.";

        public static HauntAnnouncer Instance { get; private set; }

        public event Action<string, string[]> Announced;

        public override void OnNetworkSpawn() => Instance = this;

        public override void OnNetworkDespawn()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void AnnounceServer(string key, string[] args, IReadOnlyList<ulong> to = null)
        {
            if (!IsServer)
            {
                throw new InvalidOperationException("Only the server announces.");
            }

            var packed = new FixedString128Bytes[args?.Length ?? 0];
            for (var i = 0; i < packed.Length; i++)
            {
                packed[i] = new FixedString128Bytes(args[i]);
            }

            var target = to == null ? RpcTarget.Everyone : RpcTarget.Group(to, RpcTargetUse.Temp);
            AnnounceRpc(new FixedString64Bytes(key), packed, target);
        }

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
        void AnnounceRpc(FixedString64Bytes key, FixedString128Bytes[] args, RpcParams rpcParams)
        {
            var text = new string[args.Length];
            for (var i = 0; i < args.Length; i++)
            {
                text[i] = args[i].ToString();
            }

            Announced?.Invoke(key.ToString(), text);
        }
    }
}
