using System;
using Unity.Netcode;
using UnityEngine;

namespace Game.Haunt
{
    public enum KeyPlace : byte
    {
        Home,
        Held,
        Dropped,
    }

    public struct KeyData : INetworkSerializable, IEquatable<KeyData>
    {
        public KeyPlace Place;
        public ulong Holder;
        public Vector3 Position;

        public KeyData(KeyPlace place, ulong holder, Vector3 position)
        {
            Place = place;
            Holder = holder;
            Position = position;
        }

        public bool HeldBy(ulong clientId) => Place == KeyPlace.Held && Holder == clientId;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Place);
            serializer.SerializeValue(ref Holder);
            serializer.SerializeValue(ref Position);
        }

        public bool Equals(KeyData other) => Place == other.Place && Holder == other.Holder && Position == other.Position;

        public override bool Equals(object obj) => obj is KeyData other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Place, Holder, Position);
    }
}
