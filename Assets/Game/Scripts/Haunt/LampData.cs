using System;
using Game.Core;
using Unity.Netcode;
using UnityEngine;

namespace Game.Haunt
{
    public struct LampData : INetworkSerializable, IEquatable<LampData>
    {
        public int X;
        public int Z;
        public int Floor;
        public bool Dark;
        public float Progress;

        public LampData(GridCell cell, LampState state)
        {
            X = cell.X;
            Z = cell.Z;
            Floor = cell.Floor;
            Dark = state.Dark;
            Progress = state.Progress;
        }

        public GridCell Cell => new(X, Z, Floor);
        public LampState State => new(Dark, Progress);

        public bool Contains(Vector3 position) => HauntRooms.IsNear(Cell, position, LampRules.Radius);

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref X);
            serializer.SerializeValue(ref Z);
            serializer.SerializeValue(ref Floor);
            serializer.SerializeValue(ref Dark);
            serializer.SerializeValue(ref Progress);
        }

        public bool Equals(LampData other) =>
            X == other.X && Z == other.Z && Floor == other.Floor && Dark == other.Dark && Progress.Equals(other.Progress);

        public override bool Equals(object obj) => obj is LampData other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(X, Z, Floor, Dark, Progress);
    }
}
