using Game.Core;
using Game.Player;

namespace Game.Exploration
{
    public static class CardEffects
    {
        public static CardResult Apply(CardDefinition card, int[] faces, PlayerTraits traits, PlayerWalkie walkie)
        {
            var result = CardResolver.Resolve(card, faces, traits.Sheet, walkie.HasWalkie.Value);
            if (walkie.HasWalkie.Value != result.HasWalkie)
            {
                walkie.SetHasWalkieServer(result.HasWalkie);
            }

            traits.SetServer(result.Traits);

            return result;
        }
    }
}
