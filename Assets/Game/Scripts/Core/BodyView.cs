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
        public static BodyMode For(bool isOwner, bool viewerIsGhost, bool targetIsGhost)
        {
            if (isOwner)
            {
                return targetIsGhost ? BodyMode.Hidden : BodyMode.ShadowsOnly;
            }

            return GhostVisibility.IsVisible(viewerIsGhost, targetIsGhost) ? BodyMode.Visible : BodyMode.Hidden;
        }

        public static BodyLook Look(bool isGhost, CombatSide side) =>
            isGhost ? BodyLook.Ghost : side == CombatSide.Traitor ? BodyLook.Traitor : BodyLook.Normal;
    }
}
