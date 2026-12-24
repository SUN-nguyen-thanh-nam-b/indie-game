using System;
using Game.Core;
using Unity.Netcode;
using UnityEngine;

namespace Game.Haunt
{
    public struct SealData : INetworkSerializable, IEquatable<SealData>
    {
        public int X;
        public int Z;
        public int Floor;
        public float Progress;

        public SealData(GridCell cell, float progress)
        {
            X = cell.X;
            Z = cell.Z;
            Floor = cell.Floor;
            Progress = progress;
        }

        public GridCell Cell => new(X, Z, Floor);
        public bool Broken => Progress >= 1f;

        public bool Contains(Vector3 position)
        {
            var offset = position - HouseGrid.ToWorld(Cell);
            var sameFloor = Mathf.Abs(offset.y) < HouseGrid.FloorHeight / 2f;
            offset.y = 0f;
            return sameFloor && offset.magnitude <= SealProgress.Radius;
        }

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref X);
            serializer.SerializeValue(ref Z);
            serializer.SerializeValue(ref Floor);
            serializer.SerializeValue(ref Progress);
        }

        public bool Equals(SealData other) => X == other.X && Z == other.Z && Floor == other.Floor && Progress.Equals(other.Progress);

        public override bool Equals(object obj) => obj is SealData other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(X, Z, Floor, Progress);
    }
}
