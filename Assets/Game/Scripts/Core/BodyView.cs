namespace Game.Core
{
    public enum BodyMode
    {
        Visible,
        ShadowsOnly,
        Hidden,
    }

    public enum BodyLook
    {
        Normal,
        Traitor,
        Ghost,
    }

    public static class BodyView
    {
        /// <param name="isOnTheWay">Lives again but has not come to where that happens.</param>
        public static BodyMode For(bool isOwner, bool viewerIsGhost, bool targetIsGhost, bool isOnTheWay = false)
        {
            if (isOwner)
            {
                return targetIsGhost ? BodyMode.Hidden : BodyMode.ShadowsOnly;
            }

            return !isOnTheWay && GhostVisibility.IsVisible(viewerIsGhost, targetIsGhost) ? BodyMode.Visible : BodyMode.Hidden;
        }

        /// <param name="isTransformed">Wears the form of the haunt instead of the dark.</param>
        public static BodyLook Look(bool isGhost, CombatSide side, bool isTransformed = false) =>
            isGhost ? BodyLook.Ghost : side == CombatSide.Traitor && !isTransformed ? BodyLook.Traitor : BodyLook.Normal;
    }
}
