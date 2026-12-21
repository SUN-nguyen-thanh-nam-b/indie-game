using System;
using Unity.Netcode;
using UnityEngine;

namespace Game.Player
{
    public sealed class HitFlash : NetworkBehaviour
    {
        const float FlashSeconds = 0.15f;

        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly Color Flash = new(3f, 3f, 3f, 1f);

        [SerializeField] Renderer body;

        MaterialPropertyBlock block;
        float flashUntil;

        public event Action Flashed;

        public void FlashServer()
        {
            if (!IsServer)
            {
                throw new InvalidOperationException("Only the server decides hits.");
            }

            FlashRpc();
        }

        [Rpc(SendTo.Everyone)]
        void FlashRpc()
        {
            block ??= new MaterialPropertyBlock();
            block.SetColor(BaseColor, Flash);
            body.SetPropertyBlock(block);
            flashUntil = Time.time + FlashSeconds;
            Flashed?.Invoke();
        }

        void Update()
        {
            if (flashUntil > 0f && Time.time >= flashUntil)
            {
                flashUntil = 0f;
                body.SetPropertyBlock(null);
            }
        }
    }
}
