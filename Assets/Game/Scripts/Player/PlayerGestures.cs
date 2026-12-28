using System;
using Game.Core;
using Unity.Netcode;
using UnityEngine;

namespace Game.Player
{
    /// <summary>Tells every machine what this player just did, for their body to act out. Looks only.</summary>
    [RequireComponent(typeof(HitFlash))]
    public sealed class PlayerGestures : NetworkBehaviour
    {
        HitFlash flash;

        public event Action<Gesture> Played;

        void Awake()
        {
            flash = GetComponent<HitFlash>();
            flash.Flashed += OnFlashed;
        }

        public override void OnDestroy()
        {
            flash.Flashed -= OnFlashed;
            base.OnDestroy();
        }

        public void PlayServer(Gesture gesture)
        {
            if (!IsServer)
            {
                throw new InvalidOperationException("Only the server decides what others see a player do.");
            }

            GestureRpc(gesture);
        }

        /// <summary>For what the server never hears about; a player can only be seen reaching out this way.</summary>
        public void PlayOwner(Gesture gesture)
        {
            if (!IsOwner || gesture != Gesture.Reach)
            {
                throw new InvalidOperationException($"Only the owner reaches out by themselves; the server decides on {gesture}.");
            }

            ReachRpc();
        }

        // Everyone already hears about a hit through the flash.
        void OnFlashed() => Played?.Invoke(Gesture.Hit);

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void GestureRpc(Gesture gesture) => Played?.Invoke(gesture);

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Owner)]
        void ReachRpc() => Played?.Invoke(Gesture.Reach);
    }
}
