using Game.Core;
using Unity.Netcode;
using UnityEngine;

namespace Game.Player
{
    public sealed class PlayerLookSync : NetworkBehaviour
    {
        [SerializeField] Transform eyes;

        public readonly NetworkVariable<float> Pitch = new(0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        /// <summary>Degrees below the horizon as everybody here sees it: at once for one's own eyes, without steps for others.</summary>
        public float ShownPitch { get; private set; }

        float sent;

        public override void OnNetworkSpawn() => ShownPitch = Pitch.Value;

        void LateUpdate()
        {
            if (!IsSpawned)
            {
                return;
            }

            if (!IsOwner)
            {
                ShownPitch = FlashlightRules.EasedPitch(ShownPitch, Pitch.Value, Time.deltaTime);
                eyes.localRotation = Quaternion.Euler(ShownPitch, 0f, 0f);
                return;
            }

            var now = ShownPitch = Mathf.DeltaAngle(0f, eyes.localEulerAngles.x);
            if (FlashlightRules.ShouldSendPitch(sent, now))
            {
                sent = now;
                Pitch.Value = now;
            }
        }
    }
}
