using System.Collections.Generic;
using Game.Core;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    [RequireComponent(typeof(PlayerLife))]
    public sealed class PlayerCombat : NetworkBehaviour
    {
        const float SwingHeight = 1.6f;
        const float SwingForward = 1.2f;
        const float SwingRadius = 0.9f;

        static readonly Collider[] Hits = new Collider[16];

        [SerializeField] InputActionAsset controls;

        InputAction attack;
        PlayerLife life;
        PlayerTraits traits;
        float nextAttackAt;

        public override void OnNetworkSpawn()
        {
            life = GetComponent<PlayerLife>();
            traits = GetComponent<PlayerTraits>();
            if (!IsOwner)
            {
                enabled = false;
                return;
            }

            attack = controls.FindAction("Player/Attack", true);
        }

        void Update()
        {
            if (attack.WasPressedThisFrame() && life.CanFight.Value && Cursor.lockState == CursorLockMode.Locked)
            {
                AttackRpc();
            }
        }

        [Rpc(SendTo.Server)]
        void AttackRpc(RpcParams rpcParams = default)
        {
            if (!life.CanFight.Value || !life.IsAlive || Time.time < nextAttackAt)
            {
                return;
            }

            nextAttackAt = Time.time + CombatRules.PlayerCooldown;
            var target = FindTargetServer();
            if (target == null)
            {
                return;
            }

            target.TakeHitServer(CombatRules.PlayerDamage(traits.Sheet.Get(Trait.Might).Level));
            if (target is Component hit && hit.TryGetComponent<HitFlash>(out var flash))
            {
                flash.FlashServer();
            }
        }

        IDamageable FindTargetServer()
        {
            var center = transform.position + Vector3.up * SwingHeight + transform.forward * SwingForward;
            var count = Physics.OverlapSphereNonAlloc(center, SwingRadius, Hits, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            var candidates = new List<(IDamageable, float)>(count);
            for (var i = 0; i < count; i++)
            {
                var damageable = Hits[i].GetComponentInParent<IDamageable>();
                if (damageable != null)
                {
                    candidates.Add((damageable, Vector3.Distance(transform.position, Hits[i].transform.position)));
                }
            }

            return MeleeTargeting.Pick(life, candidates);
        }
    }
}
