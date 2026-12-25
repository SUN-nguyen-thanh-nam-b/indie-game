using System;
using Game.Core;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Player
{
    [RequireComponent(typeof(PlayerTraits))]
    public sealed partial class PlayerLife : NetworkBehaviour, IDamageable
    {
        [SerializeField] Renderer body;
        [SerializeField] Material traitorMaterial;
        [SerializeField] Material ghostMaterial;

        public readonly NetworkVariable<CombatSide> SideVar = new(CombatSide.Hero);
        public readonly NetworkVariable<bool> IsGhost = new();
        public readonly NetworkVariable<bool> CanFight = new();
        public readonly NetworkVariable<float> Pace = new(1f);

        static event Action LocalGhostChanged;

        PlayerTraits traits;
        Material normalMaterial;

        public CombatSide Side => SideVar.Value;

        public bool IsAlive => !IsGhost.Value;

        public event Action Changed;

        void Awake()
        {
            traits = GetComponent<PlayerTraits>();
            normalMaterial = body.sharedMaterial;
        }

        public override void OnNetworkSpawn()
        {
            SideVar.OnValueChanged += OnSideChanged;
            IsGhost.OnValueChanged += OnGhostChanged;
            CanFight.OnValueChanged += OnFlagChanged;
            AwaitingReturn.OnValueChanged += OnReturnChanged;
            LocalGhostChanged += ApplyLook;
            if (IsOwner)
            {
                LocalGhostChanged?.Invoke();
            }
            else
            {
                ApplyLook();
            }

            Changed?.Invoke();
        }

        public override void OnNetworkDespawn()
        {
            SideVar.OnValueChanged -= OnSideChanged;
            IsGhost.OnValueChanged -= OnGhostChanged;
            CanFight.OnValueChanged -= OnFlagChanged;
            AwaitingReturn.OnValueChanged -= OnReturnChanged;
            LocalGhostChanged -= ApplyLook;
        }

        public void SetSideServer(CombatSide side)
        {
            RequireServer();
            SideVar.Value = side;
        }

        public void BecomeGhostServer()
        {
            RequireServer();
            IsGhost.Value = true;
            CanFight.Value = false;
            GetComponent<PlayerWalkie>().SetHasWalkieServer(false);
            GetComponent<PlayerBag>().ClearServer();
        }

        public void SetCanFightServer(bool value)
        {
            RequireServer();
            CanFight.Value = value && !IsGhost.Value;
        }

        public int DefenceLevel(AttackKind kind) => traits.Level(CombatContest.RollTrait(kind));

        public void TakeHitServer(int damage, AttackKind kind)
        {
            RequireServer();
            if (!IsAlive)
            {
                return;
            }

            traits.SetServer(PairedDamage.Apply(traits.Sheet, kind, damage));
            if (damage > 0)
            {
                HitTakenServer?.Invoke(damage);
            }
        }

        void RequireServer()
        {
            if (!IsServer)
            {
                throw new InvalidOperationException("Only the server changes a player's life.");
            }
        }

        void OnSideChanged(CombatSide previous, CombatSide current)
        {
            ApplyLook();
            Changed?.Invoke();
        }

        void OnGhostChanged(bool previous, bool current)
        {
            if (IsOwner)
            {
                LocalGhostChanged?.Invoke();
            }

            ApplyLook();
            Changed?.Invoke();
        }

        void OnFlagChanged(bool previous, bool current)
        {
            Changed?.Invoke();
        }

        void ApplyLook()
        {
            GetComponent<CharacterController>().enabled = IsAlive;
            var mode = BodyView.For(IsOwner, LocalIsGhost(), IsGhost.Value);
            body.enabled = mode != BodyMode.Hidden;
            body.shadowCastingMode = mode == BodyMode.ShadowsOnly ? ShadowCastingMode.ShadowsOnly
                : IsGhost.Value ? ShadowCastingMode.Off : ShadowCastingMode.On;
            body.sharedMaterial = IsGhost.Value ? ghostMaterial : Side == CombatSide.Traitor ? traitorMaterial : normalMaterial;
        }

        bool LocalIsGhost()
        {
            var local = NetworkManager != null ? NetworkManager.LocalClient?.PlayerObject : null;
            return local != null && local.TryGetComponent<PlayerLife>(out var life) && life.IsGhost.Value;
        }
    }
}
