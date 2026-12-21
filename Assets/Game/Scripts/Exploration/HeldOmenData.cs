using System;
using Unity.Collections;
using Unity.Netcode;

namespace Game.Exploration
{
    public struct HeldOmenData : INetworkSerializable, IEquatable<HeldOmenData>
    {
        public FixedString32Bytes CardId;
        public ulong OwnerClientId;

        public HeldOmenData(string cardId, ulong ownerClientId)
        {
            CardId = new FixedString32Bytes(cardId);
            OwnerClientId = ownerClientId;
        }

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref CardId);
            serializer.SerializeValue(ref OwnerClientId);
        }

        public bool Equals(HeldOmenData other) => CardId.Equals(other.CardId) && OwnerClientId == other.OwnerClientId;

        public override bool Equals(object obj) => obj is HeldOmenData other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(CardId, OwnerClientId);
    }
}
