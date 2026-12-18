using System;
using Game.Core;
using Unity.Collections;
using Unity.Netcode;

namespace Game.House
{
    public struct PlacedRoomData : INetworkSerializable, IEquatable<PlacedRoomData>
    {
        public FixedString32Bytes Id;
        public int X;
        public int Z;
        public int Floor;
        public byte Rotation;

        public PlacedRoomData(PlacedRoom room)
        {
            Id = new FixedString32Bytes(room.Id);
            X = room.Cell.X;
            Z = room.Cell.Z;
            Floor = room.Cell.Floor;
            Rotation = (byte)room.Rotation;
        }

        public GridCell Cell => new(X, Z, Floor);

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Id);
            serializer.SerializeValue(ref X);
            serializer.SerializeValue(ref Z);
            serializer.SerializeValue(ref Floor);
            serializer.SerializeValue(ref Rotation);
        }

        public bool Equals(PlacedRoomData other)
        {
            return Id.Equals(other.Id) && X == other.X && Z == other.Z && Floor == other.Floor && Rotation == other.Rotation;
        }

        public override bool Equals(object obj) => obj is PlacedRoomData other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Id, X, Z, Floor, Rotation);
    }

    public struct SealedDoorData : INetworkSerializable, IEquatable<SealedDoorData>
    {
        public int X;
        public int Z;
        public int Floor;
        public byte Side;

        public SealedDoorData(GridCell cell, DoorSide side)
        {
            X = cell.X;
            Z = cell.Z;
            Floor = cell.Floor;
            Side = (byte)side;
        }

        public GridCell Cell => new(X, Z, Floor);
        public DoorSide DoorSide => (DoorSide)Side;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref X);
            serializer.SerializeValue(ref Z);
            serializer.SerializeValue(ref Floor);
            serializer.SerializeValue(ref Side);
        }

        public bool Equals(SealedDoorData other)
        {
            return X == other.X && Z == other.Z && Floor == other.Floor && Side == other.Side;
        }

        public override bool Equals(object obj) => obj is SealedDoorData other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(X, Z, Floor, Side);
    }
}
