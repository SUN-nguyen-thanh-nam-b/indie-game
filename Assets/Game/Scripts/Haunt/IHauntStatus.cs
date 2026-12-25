using System.Collections.Generic;
using Game.Player;

namespace Game.Haunt
{
    public readonly struct StatusLine
    {
        public StatusLine(string key, params object[] args)
        {
            Key = key;
            Args = args;
        }

        public string Key { get; }
        public object[] Args { get; }
    }

    public interface IHauntStatus
    {
        IEnumerable<StatusLine> StatusFor(PlayerLife viewer);
    }
}
