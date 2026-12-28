using System;
using Game.Core;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    [RequireComponent(typeof(PlayerGestures))]
    public sealed class PlayerInteractor : NetworkBehaviour
    {
        const float ReachDistance = 2.5f;

        [SerializeField] InputActionAsset controls;
        [SerializeField] Transform eyes;

        InputAction interact;
        PlayerLife life;

        public Interactable Target { get; private set; }
        public string TargetPromptKey { get; private set; }
        public event Action TargetChanged;

        public override void OnNetworkSpawn()
        {
            if (!IsOwner)
            {
                enabled = false;
                return;
            }

            interact = controls.FindAction("Player/Interact", true);
            life = GetComponent<PlayerLife>();
        }

        void Update()
        {
            var canReach = life.IsAlive || (life.IsGhost.Value && !life.AwaitingReturn.Value);
            var target = canReach ? FindTarget() : null;
            var key = target != null ? target.PromptKey : null;
            if (target != Target || key != TargetPromptKey)
            {
                Target = target;
                TargetPromptKey = key;
                TargetChanged?.Invoke();
            }

            if (interact.WasPressedThisFrame() && target != null && key != null)
            {
                if (life.IsAlive)
                {
                    GetComponent<PlayerGestures>().PlayOwner(Gesture.Reach);
                }

                target.Interact();
            }
        }

        Interactable FindTarget()
        {
            var ray = new Ray(eyes.position, eyes.forward);
            var found = Physics.Raycast(ray, out var hit, ReachDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                ? hit.collider.GetComponentInParent<Interactable>()
                : null;
            return found != null && (life.IsAlive || found.AllowsGhost) ? found : null;
        }
    }
}
