using System.Collections.Generic;
using Game.Core;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    [RequireComponent(typeof(PlayerLife), typeof(PlayerGestures))]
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

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void AttackRpc(RpcParams rpcParams = default)
        {
            if (!life.CanFight.Value || !life.IsAlive || Time.time < nextAttackAt)
            {
                return;
            }

            nextAttackAt = Time.time + CombatRules.PlayerCooldown;
            GetComponent<PlayerGestures>().PlayServer(Gesture.Swing);
            var target = FindTargetServer();
            if (target == null)
            {
                return;
            }

            var ruling = RulingFor(target);
            if (ruling.Blocked)
            {
                (target as Component)?.GetComponent<HitPopup>().ShowServer(ruling.Immune ? HitPopup.NoEffect : HitPopup.Shielded);
                return;
            }

            CombatHits.Resolve(target, traits.Level(Trait.Might) + ruling.DiceChange, AttackKind.Physical, CombatHits.ServerRandom);
        }

        HitRuling RulingFor(IDamageable target) => target is IHitRuled ruled ? ruled.RuleHitServer(life) : HitRuling.Normal;

        IDamageable FindTargetServer()
        {
            var center = transform.position + Vector3.up * SwingHeight + transform.forward * SwingForward;
            var count = Physics.OverlapSphereNonAlloc(center, SwingRadius, Hits, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            var candidates = new List<(IDamageable, float)>(count);
            for (var i = 0; i < count; i++)
            {
                var damageable = Hits[i].GetComponentInParent<IDamageable>();
                if (damageable != null && !RulingFor(damageable).Ignored)
                {
                    candidates.Add((damageable, Vector3.Distance(transform.position, Hits[i].transform.position)));
                }
            }

            return MeleeTargeting.Pick(life, candidates);
        }
    }
}
