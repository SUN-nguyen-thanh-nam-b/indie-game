using System;
using Game.Core;
using Unity.Collections;
using Unity.Netcode;

namespace Game.Exploration
{
    public struct PickupData : INetworkSerializable, IEquatable<PickupData>
    {
        public ushort Id;
        public FixedString32Bytes CardId;
        public int X;
        public int Z;
        public int Floor;

        public PickupData(ushort id, string cardId, GridCell cell)
        {
            Id = id;
            CardId = new FixedString32Bytes(cardId);
            X = cell.X;
            Z = cell.Z;
            Floor = cell.Floor;
        }

        public GridCell Cell => new(X, Z, Floor);

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Id);
            serializer.SerializeValue(ref CardId);
            serializer.SerializeValue(ref X);
            serializer.SerializeValue(ref Z);
            serializer.SerializeValue(ref Floor);
        }

        public bool Equals(PickupData other) =>
            Id == other.Id && CardId.Equals(other.CardId) && X == other.X && Z == other.Z && Floor == other.Floor;

        public override bool Equals(object obj) => obj is PickupData other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Id, CardId, X, Z, Floor);
    }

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
