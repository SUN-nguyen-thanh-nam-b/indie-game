using System;
using Game.Core;
using Unity.Netcode;
using UnityEngine;

namespace Game.Haunt
{
    public struct CradleData : INetworkSerializable, IEquatable<CradleData>
    {
        public int X;
        public int Z;
        public int Floor;
        public CradleState State;
        public float Progress;

        public CradleData(GridCell cell, CradleState state, float progress)
        {
            X = cell.X;
            Z = cell.Z;
            Floor = cell.Floor;
            State = state;
            Progress = progress;
        }

        public GridCell Cell => new(X, Z, Floor);

        public bool Contains(Vector3 position) => HauntRooms.IsNear(Cell, position, CradleStep.Radius);

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref X);
            serializer.SerializeValue(ref Z);
            serializer.SerializeValue(ref Floor);
            serializer.SerializeValue(ref State);
            serializer.SerializeValue(ref Progress);
        }

        public bool Equals(CradleData other) =>
            X == other.X && Z == other.Z && Floor == other.Floor && State == other.State && Progress.Equals(other.Progress);

        public override bool Equals(object obj) => obj is CradleData other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(X, Z, Floor, State, Progress);
    }
}
