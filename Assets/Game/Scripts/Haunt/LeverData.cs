using System;
using Game.Core;
using Unity.Netcode;

namespace Game.Haunt
{
    public struct LeverData : INetworkSerializable, IEquatable<LeverData>
    {
        public int X;
        public int Z;
        public int Floor;
        public double DownUntil;
        public double JammedUntil;
        public double JamReadyAt;
        public bool Summoned;

        public LeverData(GridCell cell, LeverState state)
        {
            X = cell.X;
            Z = cell.Z;
            Floor = cell.Floor;
            DownUntil = state.DownUntil;
            JammedUntil = state.JammedUntil;
            JamReadyAt = state.JamReadyAt;
            Summoned = state.Summoned;
        }

        public GridCell Cell => new(X, Z, Floor);

        public LeverState State => new(DownUntil, JammedUntil, JamReadyAt, Summoned);

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref X);
            serializer.SerializeValue(ref Z);
            serializer.SerializeValue(ref Floor);
            serializer.SerializeValue(ref DownUntil);
            serializer.SerializeValue(ref JammedUntil);
            serializer.SerializeValue(ref JamReadyAt);
            serializer.SerializeValue(ref Summoned);
        }

        public bool Equals(LeverData other) =>
            X == other.X && Z == other.Z && Floor == other.Floor && DownUntil.Equals(other.DownUntil)
            && JammedUntil.Equals(other.JammedUntil) && JamReadyAt.Equals(other.JamReadyAt) && Summoned == other.Summoned;

        public override bool Equals(object obj) => obj is LeverData other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(X, Z, Floor, DownUntil, JammedUntil, JamReadyAt, Summoned);
    }
}
