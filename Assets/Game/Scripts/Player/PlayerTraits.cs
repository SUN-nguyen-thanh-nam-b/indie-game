using System;
using Game.Core;
using Unity.Netcode;

namespace Game.Player
{
    public sealed class PlayerTraits : NetworkBehaviour
    {
        readonly NetworkVariable<TraitSheetData> data = new(new TraitSheetData(TraitSheet.Default));

        public TraitSheet Sheet => data.Value.ToSheet();

        public event Action Changed;
        public event Action<TraitSheet, TraitSheet> SheetChangedServer;

        public override void OnNetworkSpawn()
        {
            data.OnValueChanged += OnDataChanged;
            Changed?.Invoke();
        }

        public override void OnNetworkDespawn()
        {
            data.OnValueChanged -= OnDataChanged;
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

        void OnDataChanged(TraitSheetData previous, TraitSheetData current)
        {
            Changed?.Invoke();
        }
    }
}
