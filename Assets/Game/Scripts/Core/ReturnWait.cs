using System;

namespace Game.Core
{
    public static class ReturnWait
    {
        public static int SecondsLeft(double now, double returnAt) => Math.Max(0, (int)Math.Ceiling(returnAt - now));
    }
}
