namespace Game.Core
{
    public enum BodyMode
    {
        Visible,
        ShadowsOnly,
        Hidden,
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
    }
}
