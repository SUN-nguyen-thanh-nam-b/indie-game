using Unity.Netcode;
using UnityEngine;

namespace Game.Voice
{
    public sealed class VoicePositionUpdater : NetworkBehaviour
    {
        const float UpdateInterval = 0.2f;

        [SerializeField] Transform ears;

        float nextUpdate;

        public override void OnNetworkSpawn()
        {
            enabled = IsOwner;
        }

        void Update()
        {
            if (Time.unscaledTime < nextUpdate)
            {
                return;
            }

            nextUpdate = Time.unscaledTime + UpdateInterval;
            if (VoiceService.Instance != null)
            {
                VoiceService.Instance.UpdatePosition(ears);
            }
        }
    }
}
