using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace Game.Player
{
    public sealed class HitFlash : NetworkBehaviour
    {
        const float FlashSeconds = 0.15f;

        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly Color White = new(3f, 3f, 3f, 1f);

        [SerializeField] Renderer[] parts = Array.Empty<Renderer>();

        IReadOnlyList<Renderer> dressed;
        MaterialPropertyBlock block;
        float flashUntil;

        public event Action Flashed;

        IEnumerable<Renderer> Parts => (dressed ?? parts).Where(part => part != null);

        /// <summary>Flashes these from now on; the list may change while it is in use.</summary>
        public void SetRenderers(IReadOnlyList<Renderer> renderers)
        {
            EndFlash();
            dressed = renderers;
        }

        public void FlashServer()
        {
            if (!IsServer)
            {
                throw new InvalidOperationException("Only the server decides hits.");
            }

            FlashRpc();
        }

        public void Flash()
        {
            block ??= new MaterialPropertyBlock();
            block.SetColor(BaseColor, White);
            foreach (var part in Parts)
            {
                part.SetPropertyBlock(block);
            }

            flashUntil = Time.time + FlashSeconds;
            Flashed?.Invoke();
        }

        public void EndFlash()
        {
            flashUntil = 0f;
            foreach (var part in Parts)
            {
                part.SetPropertyBlock(null);
            }
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void FlashRpc() => Flash();

        void Update()
        {
            if (flashUntil > 0f && Time.time >= flashUntil)
            {
                EndFlash();
            }
        }
    }
}
