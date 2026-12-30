using Game.Core;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    [RequireComponent(typeof(PsychicCaster))]
    public sealed class PlayerPsychic : NetworkBehaviour
    {
        [SerializeField] InputActionAsset controls;
        [SerializeField] Transform eyes;

        InputAction cast;
        PsychicCaster caster;
        PlayerTraits traits;

        public override void OnNetworkSpawn()
        {
            caster = GetComponent<PsychicCaster>();
            traits = GetComponent<PlayerTraits>();
            if (!IsOwner)
            {
                enabled = false;
                return;
            }

            cast = controls.FindAction("Player/PsychicAttack", true);
        }

        void Update()
        {
            if (cast.WasPressedThisFrame() && Cursor.lockState == CursorLockMode.Locked)
            {
                CastRpc(eyes.forward);
            }
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void CastRpc(Vector3 aim)
        {
            if (aim.sqrMagnitude < 1e-4f)
            {
                return;
            }

            caster.TryCastServer(eyes.position, aim.normalized, traits.Level(Trait.Sanity));
        }
    }
}
