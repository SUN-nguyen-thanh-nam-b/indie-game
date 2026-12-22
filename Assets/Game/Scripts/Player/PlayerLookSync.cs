using Game.Core;
using Unity.Netcode;
using UnityEngine;

namespace Game.Player
{
    public sealed class PlayerLookSync : NetworkBehaviour
    {
        [SerializeField] Transform eyes;

        public readonly NetworkVariable<float> Pitch = new(0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        float sent;

        void LateUpdate()
        {
            if (!IsSpawned)
            {
                return;
            }

            if (!IsOwner)
            {
                eyes.localRotation = Quaternion.Euler(Pitch.Value, 0f, 0f);
                return;
            }

            var now = Mathf.DeltaAngle(0f, eyes.localEulerAngles.x);
            if (FlashlightRules.ShouldSendPitch(sent, now))
            {
                sent = now;
                Pitch.Value = now;
            }
        }
    }
}
