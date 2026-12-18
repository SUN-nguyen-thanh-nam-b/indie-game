using System;

namespace Game.Core
{
    public static class CommandLineArgs
    {
        public static string ValueOf(string[] args, string flag)
        {
            var index = Array.IndexOf(args, flag);
            if (index < 0 || index + 1 >= args.Length)
            {
                return null;
            }

            var value = args[index + 1];
            return value.StartsWith("-") ? null : value;
        }
    }
}
