namespace Game.Core
{
    public readonly struct AreaLink
    {
        public AreaLink(string a, string b, float along, bool open = false)
        {
            A = a;
            B = b;
            Along = along;
            Open = open;
        }

        public string A { get; }
        public string B { get; }
        public float Along { get; }
        public bool Open { get; }

        public bool Joins(string first, string second) => (A == first && B == second) || (A == second && B == first);
    }
}
