using System;
using Game.Core;
using Unity.Netcode;

namespace Game.Player
{
    public struct TraitSheetData : INetworkSerializable, IEquatable<TraitSheetData>
    {
        public int MightLevel;
        public int MightDebt;
        public int SpeedLevel;
        public int SpeedDebt;
        public int SanityLevel;
        public int SanityDebt;
        public int KnowledgeLevel;
        public int KnowledgeDebt;

        public TraitSheetData(TraitSheet sheet)
        {
            MightLevel = sheet.Get(Trait.Might).Level;
            MightDebt = sheet.Get(Trait.Might).Debt;
            SpeedLevel = sheet.Get(Trait.Speed).Level;
            SpeedDebt = sheet.Get(Trait.Speed).Debt;
            SanityLevel = sheet.Get(Trait.Sanity).Level;
            SanityDebt = sheet.Get(Trait.Sanity).Debt;
            KnowledgeLevel = sheet.Get(Trait.Knowledge).Level;
            KnowledgeDebt = sheet.Get(Trait.Knowledge).Debt;
        }

        public TraitSheet ToSheet() => new(
            new TraitValue(MightLevel, MightDebt),
            new TraitValue(SpeedLevel, SpeedDebt),
            new TraitValue(SanityLevel, SanityDebt),
            new TraitValue(KnowledgeLevel, KnowledgeDebt));

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref MightLevel);
            serializer.SerializeValue(ref MightDebt);
            serializer.SerializeValue(ref SpeedLevel);
            serializer.SerializeValue(ref SpeedDebt);
            serializer.SerializeValue(ref SanityLevel);
            serializer.SerializeValue(ref SanityDebt);
            serializer.SerializeValue(ref KnowledgeLevel);
            serializer.SerializeValue(ref KnowledgeDebt);
        }

        public bool Equals(TraitSheetData other) => ToSheet().Equals(other.ToSheet());

        public override bool Equals(object obj) => obj is TraitSheetData other && Equals(other);

        public override int GetHashCode() => ToSheet().GetHashCode();
    }
}
