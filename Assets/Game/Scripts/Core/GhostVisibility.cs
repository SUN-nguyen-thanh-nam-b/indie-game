namespace Game.Core
{
    public static class GhostVisibility
    {
        public static bool IsVisible(bool viewerIsGhost, bool targetIsGhost) => viewerIsGhost || !targetIsGhost;
    }
}
