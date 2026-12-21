using System;
using Game.Core;
using Unity.Netcode;

namespace Game.Player
{
    public sealed class PlayerTraits : NetworkBehaviour
    {
        readonly NetworkVariable<TraitSheetData> data = new(new TraitSheetData(TraitSheet.Default));
        PlayerBag bag;

        public TraitSheet Sheet => data.Value.ToSheet();

        public int Bonus(Trait trait) => ItemBonus.For(trait, Bag.Items);

        public int Level(Trait trait) => ItemBonus.Level(Sheet.Get(trait), Bonus(trait));

        PlayerBag Bag => bag != null ? bag : bag = GetComponent<PlayerBag>();

        public event Action Changed;
        public event Action<TraitSheet, TraitSheet> SheetChangedServer;

        public override void OnNetworkSpawn()
        {
            data.OnValueChanged += OnDataChanged;
            Bag.Changed += OnBagChanged;
            Changed?.Invoke();
        }

        public override void OnNetworkDespawn()
        {
            data.OnValueChanged -= OnDataChanged;
            Bag.Changed -= OnBagChanged;
        }

        public void ApplyServer(Trait trait, int delta)
        {
            SetServer(Sheet.Apply(trait, delta));
        }

        public void SetServer(TraitSheet sheet)
        {
            if (!IsServer)
            {
                throw new InvalidOperationException("Only the server changes traits.");
            }

            var before = Sheet;
            data.Value = new TraitSheetData(sheet);
            SheetChangedServer?.Invoke(before, sheet);
        }

        void OnBagChanged() => Changed?.Invoke();

        void OnDataChanged(TraitSheetData previous, TraitSheetData current)
        {
            Changed?.Invoke();
        }
    }
}
