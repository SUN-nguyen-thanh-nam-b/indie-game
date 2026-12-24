using System;
using System.Collections.Generic;

namespace Game.Haunt
{
    public interface ISealSource
    {
        IEnumerable<SealData> Seals { get; }
        int SealsBroken { get; }
        string CountKey { get; }
        string ProgressKey { get; }
        bool IsActive { get; }

        event Action SealsChanged;
    }
}
