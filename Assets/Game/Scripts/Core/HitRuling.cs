namespace Game.Core
{
    public readonly struct HitRuling
    {
        HitRuling(bool ignored, bool blocked, int diceChange)
        {
            Ignored = ignored;
            Blocked = blocked;
            DiceChange = diceChange;
        }

        public static HitRuling Normal => default;
        public static HitRuling Ignore => new(true, false, 0);
        public static HitRuling Block => new(false, true, 0);

        public bool Ignored { get; }
        public bool Blocked { get; }
        public int DiceChange { get; }

        public static HitRuling Weaker(int dice) => new(false, false, -dice);
    }
}
