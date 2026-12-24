namespace Game.Core
{
    public static class TraitorPicks
    {
        public static ulong Holder(ulong? holder, ulong omenOpener) => holder ?? omenOpener;
    }
}
