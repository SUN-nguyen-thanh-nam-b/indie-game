using System;
using Game.Core;
using Unity.Collections;
using Unity.Netcode;

namespace Game.Exploration
{
    public struct ContainerData : INetworkSerializable, IEquatable<ContainerData>
    {
        public ushort Id;
        public int X;
        public int Z;
        public int Floor;
        public byte Spot;
        public bool Open;
        public FixedString32Bytes CardId;

        public ContainerData(ushort id, GridCell cell, int spot)
        {
            Id = id;
            X = cell.X;
            Z = cell.Z;
            Floor = cell.Floor;
            Spot = (byte)spot;
            Open = false;
            CardId = default;
        }

        public GridCell Cell => new(X, Z, Floor);

        public string Card => CardId.ToString();

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Id);
            serializer.SerializeValue(ref X);
            serializer.SerializeValue(ref Z);
            serializer.SerializeValue(ref Floor);
            serializer.SerializeValue(ref Spot);
            serializer.SerializeValue(ref Open);
            serializer.SerializeValue(ref CardId);
        }

        public bool Equals(ContainerData other) =>
            Id == other.Id && X == other.X && Z == other.Z && Floor == other.Floor
            && Spot == other.Spot && Open == other.Open && CardId.Equals(other.CardId);

        public override bool Equals(object obj) => obj is ContainerData other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Id, X, Z, Floor, Spot, Open, CardId);
    }
}
