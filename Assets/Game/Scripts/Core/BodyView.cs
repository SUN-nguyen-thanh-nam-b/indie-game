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

        public static BodyLook Look(bool isGhost, CombatSide side) =>
            isGhost ? BodyLook.Ghost : side == CombatSide.Traitor ? BodyLook.Traitor : BodyLook.Normal;
    }
}
