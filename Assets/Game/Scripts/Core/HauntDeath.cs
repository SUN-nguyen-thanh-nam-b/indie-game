namespace Game.Core
{
    public static class HauntDeath
    {
        static readonly Trait[] Traits = { Trait.Might, Trait.Speed, Trait.Sanity, Trait.Knowledge };

        public static bool Kills(TraitSheet before, TraitSheet after)
        {
            foreach (var trait in Traits)
            {
                var was = before.Get(trait);
                var now = after.Get(trait);
                var lost = now.Level < was.Level || now.Debt > was.Debt;
                if (lost && now.Level == TraitValue.Min)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
