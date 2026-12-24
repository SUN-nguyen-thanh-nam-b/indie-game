namespace Game.Core
{
    public static class PairedDamage
    {
        public static TraitSheet Apply(TraitSheet sheet, AttackKind kind, int damage)
        {
            Trait first = kind == AttackKind.Psychic ? Trait.Sanity : Trait.Might;
            Trait second = kind == AttackKind.Psychic ? Trait.Knowledge : Trait.Speed;
            for (int i = 0; i < damage; i++)
            {
                Trait hit = sheet.Get(second).Level > sheet.Get(first).Level ? second : first;
                sheet = sheet.Apply(hit, -1);
            }
            return sheet;
        }
    }
}
