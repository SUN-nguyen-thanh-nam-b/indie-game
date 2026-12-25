using Game.Voice;
using Unity.Netcode;
using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(PlayerStamina))]
    public sealed class PlayerNoise : NetworkBehaviour
    {
        const float TickSeconds = 0.1f;

        public readonly NetworkVariable<bool> IsSpeaking = new(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        public readonly NetworkVariable<bool> IsSprinting = new(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        PlayerStamina stamina;
        float nextTick;

        public override void OnNetworkSpawn()
        {
            stamina = GetComponent<PlayerStamina>();
            enabled = IsOwner;
        }

        void Update()
        {
            if (Time.unscaledTime < nextTick)
            {
                return;
            }

            nextTick = Time.unscaledTime + TickSeconds;
            IsSpeaking.Value = VoiceService.Instance != null && VoiceService.Instance.HearsSelf();
            IsSprinting.Value = stamina.Sprinting;
        }
    }
}
