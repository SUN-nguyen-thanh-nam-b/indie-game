using System;
using Game.Core;
using Unity.Collections;
using Unity.Netcode;

namespace Game.Haunt
{
    public struct HauntStateData : INetworkSerializable, IEquatable<HauntStateData>
    {
        public const ulong NoTraitor = ulong.MaxValue;

        public HauntPhase Phase;
        public FixedString32Bytes ScenarioId;
        public ulong TraitorClientId;
        public HauntWinner Winner;

        public static HauntStateData Exploring => new() { TraitorClientId = NoTraitor };

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Phase);
            serializer.SerializeValue(ref ScenarioId);
            serializer.SerializeValue(ref TraitorClientId);
            serializer.SerializeValue(ref Winner);
        }

        public bool Equals(HauntStateData other) =>
            Phase == other.Phase && ScenarioId.Equals(other.ScenarioId)
            && TraitorClientId == other.TraitorClientId && Winner == other.Winner;
    }
}
