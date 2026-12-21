namespace Game.Core
{
    public static class ContainerContent
    {
        public static string ShownCard(bool open, string cardId) =>
            open && !string.IsNullOrEmpty(cardId) ? cardId : null;
    }
}
