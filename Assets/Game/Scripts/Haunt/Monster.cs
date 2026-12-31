using System;
using System.Collections.Generic;
using Game.Core;
using Game.Player;
using Unity.Netcode;
using UnityEngine;

namespace Game.Haunt
{
    public sealed class Monster : NetworkBehaviour, IDamageable, IHitRuled
    {
        [SerializeField] MonsterKind kind;

        static readonly List<Monster> Spawned = new();

        readonly NetworkVariable<int> health = new();
        readonly NetworkVariable<int> maxHealth = new(1);
        readonly NetworkVariable<double> risesAt = new();
        readonly NetworkVariable<MonsterSkin> skin = new();

        MonsterSkin born;

        public static IReadOnlyList<Monster> Active => Spawned;

        public Func<PlayerLife, HitRuling> HitRule { get; set; }
        public MonsterKind Kind => kind;
        public MonsterStats Stats { get; private set; }
        public AttackKind Attack { get; private set; } = AttackKind.Physical;
        public CombatSide Side => CombatSide.Monster;
        public bool IsAlive => health.Value > 0;
        public int MaxHealth => maxHealth.Value;
        public double RisesAt => risesAt.Value;
        public MonsterSkin Skin => skin.Value;
        public double FallSeconds { get; set; }
        public float HealthFraction => Mathf.Clamp01((float)health.Value / Mathf.Max(1, maxHealth.Value));

        public event Action<Monster> DiedServer;
        public event Action<Monster> FellServer;
        public event Action HealthChanged;

        /// <summary>On every machine, while the monster is still there. Not for one that falls and rises again, nor for one that is cleared away.</summary>
        public event Action Died;

        public override void OnNetworkSpawn()
        {
            Spawned.Add(this);
            health.OnValueChanged += OnHealthChanged;
            skin.OnValueChanged += OnSkinChanged;
            Look(skin.Value);
            if (IsServer)
            {
                skin.Value = born;
                maxHealth.Value = Stats.Health;
                health.Value = Stats.Health;
            }
        }

        public override void OnNetworkDespawn()
        {
            Spawned.Remove(this);
            health.OnValueChanged -= OnHealthChanged;
            skin.OnValueChanged -= OnSkinChanged;
        }

        /// <summary>Before it is spawned: the skin then goes out with it, and nobody sees the monster without.</summary>
        public void Prepare(MonsterStats stats, MonsterSkin worn) => (Stats, born) = (stats, worn);

        public void SetSkinServer(MonsterSkin worn)
        {
            RequireServer();
            skin.Value = worn;
        }

        public void SetDiceServer(int dice)
        {
            RequireServer();
            Stats = Stats.WithDice(dice);
        }

        public void RiseServer(int restored)
        {
            RequireServer();
            risesAt.Value = 0;
            health.Value = restored;
        }

        public void UsePsychicServer()
        {
            RequireServer();
            if (!TryGetComponent<PsychicCaster>(out _))
            {
                throw new InvalidOperationException($"{name} has no psychic attack.");
            }

            Attack = AttackKind.Psychic;
        }

        public int DefenceLevel(AttackKind kind) => Stats.Dice;

        public HitRuling RuleHitServer(PlayerLife attacker) => HitRule?.Invoke(attacker) ?? HitRuling.Normal;

        public void TakeHitServer(int damage, AttackKind kind)
        {
            RequireServer();
            if (!IsAlive)
            {
                return;
            }

            health.Value = Mathf.Max(0, health.Value - damage);
            if (!IsAlive && FallSeconds > 0)
            {
                risesAt.Value = NetworkManager.ServerTime.Time + FallSeconds;
                FellServer?.Invoke(this);
            }
            else if (!IsAlive)
            {
                DiedRpc();
                DiedServer?.Invoke(this);
                NetworkObject.Despawn();
            }
        }

        // The health of zero would never arrive: despawning overtakes it.
        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void DiedRpc() => Died?.Invoke();

        void RequireServer()
        {
            if (!IsServer)
            {
                throw new InvalidOperationException("Only the server changes monsters.");
            }
        }

        void OnSkinChanged(MonsterSkin previous, MonsterSkin current) => Look(current);

        void Look(MonsterSkin worn)
        {
            GetComponent<MonsterBody>().Wear(worn);
            MonsterSkinView.Apply(this, worn);
        }

        void OnHealthChanged(int previous, int current)
        {
            GetComponent<Collider>().enabled = IsAlive;
            HealthChanged?.Invoke();
        }
    }
}
