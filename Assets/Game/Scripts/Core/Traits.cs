using System;

namespace Game.Core
{
    public enum Trait
    {
        Might,
        Speed,
        Sanity,
        Knowledge,
    }

    public readonly struct TraitValue : IEquatable<TraitValue>
    {
        public const int Min = 1;
        public const int Max = 8;
        public const int Start = 4;

        public TraitValue(int level, int debt)
        {
            Level = level;
            Debt = debt;
        }

        public int Level { get; }
        public int Debt { get; }

        public TraitValue Apply(int delta)
        {
            if (delta < 0)
            {
                var loss = -delta;
                var dropped = Math.Min(loss, Level - Min);
                return new TraitValue(Level - dropped, Debt + loss - dropped);
            }

            var paid = Math.Min(delta, Debt);
            return new TraitValue(Math.Min(Max, Level + delta - paid), Debt - paid);
        }

        public bool Equals(TraitValue other) => Level == other.Level && Debt == other.Debt;

        public override bool Equals(object obj) => obj is TraitValue other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Level, Debt);

        public override string ToString() => $"({Level}, debt {Debt})";
    }

    public readonly struct TraitSheet : IEquatable<TraitSheet>
    {
        static readonly TraitValue StartValue = new(TraitValue.Start, 0);

        readonly TraitValue might;
        readonly TraitValue speed;
        readonly TraitValue sanity;
        readonly TraitValue knowledge;

        public TraitSheet(TraitValue might, TraitValue speed, TraitValue sanity, TraitValue knowledge)
        {
            this.might = might;
            this.speed = speed;
            this.sanity = sanity;
            this.knowledge = knowledge;
        }

        public static TraitSheet Default => new(StartValue, StartValue, StartValue, StartValue);

        public TraitValue Get(Trait trait)
        {
            return trait switch
            {
                Trait.Might => might,
                Trait.Speed => speed,
                Trait.Sanity => sanity,
                Trait.Knowledge => knowledge,
                _ => throw new ArgumentOutOfRangeException(nameof(trait), trait, null),
            };
        }

        public TraitSheet Apply(Trait trait, int delta)
        {
            var changed = Get(trait).Apply(delta);
            return new TraitSheet(
                trait == Trait.Might ? changed : might,
                trait == Trait.Speed ? changed : speed,
                trait == Trait.Sanity ? changed : sanity,
                trait == Trait.Knowledge ? changed : knowledge);
        }

        public bool Equals(TraitSheet other)
        {
            return might.Equals(other.might) && speed.Equals(other.speed)
                && sanity.Equals(other.sanity) && knowledge.Equals(other.knowledge);
        }

        public override bool Equals(object obj) => obj is TraitSheet other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(might, speed, sanity, knowledge);
    }
}
