using System;
using Game.Core;
using Unity.Netcode;
using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(PlayerTraits))]
    public sealed partial class PlayerLife : NetworkBehaviour, IDamageable
    {
        [SerializeField] CharacterBody body;

        public readonly NetworkVariable<CombatSide> SideVar = new(CombatSide.Hero);
        public readonly NetworkVariable<bool> IsGhost = new();
        public readonly NetworkVariable<bool> CanFight = new();
        public readonly NetworkVariable<float> Pace = new(1f);

        static event Action LocalGhostChanged;

        PlayerTraits traits;

        public CombatSide Side => SideVar.Value;

        public bool IsAlive => !IsGhost.Value;

        public event Action Changed;

        void Awake()
        {
            traits = GetComponent<PlayerTraits>();
        }

        public override void OnNetworkSpawn()
        {
            SideVar.OnValueChanged += OnSideChanged;
            IsGhost.OnValueChanged += OnGhostChanged;
            CanFight.OnValueChanged += OnFlagChanged;
            AwaitingReturn.OnValueChanged += OnReturnChanged;
            LocalGhostChanged += RefreshLook;
            if (IsOwner)
            {
                LocalGhostChanged?.Invoke();
            }
            else
            {
                RefreshLook();
            }

            Changed?.Invoke();
        }

        public override void OnNetworkDespawn()
        {
            SideVar.OnValueChanged -= OnSideChanged;
            IsGhost.OnValueChanged -= OnGhostChanged;
            CanFight.OnValueChanged -= OnFlagChanged;
            AwaitingReturn.OnValueChanged -= OnReturnChanged;
            LocalGhostChanged -= RefreshLook;
        }

        public void SetSideServer(CombatSide side)
        {
            RequireServer();
            SideVar.Value = side;
        }

        /// <param name="showFall">False for those who were never here alive.</param>
        public void BecomeGhostServer(bool showFall = true)
        {
            RequireServer();
            if (showFall && IsAlive)
            {
                FallRpc();
            }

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
            if (!IsHere)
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
            RefreshLook();
            Changed?.Invoke();
        }

        void OnGhostChanged(bool previous, bool current)
        {
            if (IsOwner)
            {
                LocalGhostChanged?.Invoke();
            }

            IsFalling = false;
            livesSince = current ? null : Time.time;
            RefreshLook();
            Changed?.Invoke();
        }

        void OnFlagChanged(bool previous, bool current)
        {
            Changed?.Invoke();
        }

        public void RefreshLook()
        {
            GetComponent<CharacterController>().enabled = IsHere;
            var look = BodyView.Look(IsGhost.Value, Side, GetComponent<PlayerCharacter>().KeepsColours);
            body.Show(BodyView.For(IsOwner, LocalIsGhost(), IsGhost.Value, livesSince != null || IsFalling), look);
        }

        bool LocalIsGhost()
        {
            var local = NetworkManager != null ? NetworkManager.LocalClient?.PlayerObject : null;
            return local != null && local.TryGetComponent<PlayerLife>(out var life) && life.IsGhost.Value;
        }
    }
}
