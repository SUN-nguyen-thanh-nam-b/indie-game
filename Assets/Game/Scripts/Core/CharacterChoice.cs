using System.Linq;

namespace Game.Core
{
    /// <summary>Which character this player is, as saved on their machine.</summary>
    public static class CharacterChoice
    {
        public const string PlayerPrefsKey = "character";

        /// <summary>The saved character, or one picked by the roll when nothing was saved yet.</summary>
        public static string Resolve(string saved, int roll) =>
            string.IsNullOrEmpty(saved) ? At(roll) : CharacterRoster.For(saved).Id;

        /// <summary>The character this many places further on, going round at both ends.</summary>
        public static string Step(string id, int by) =>
            At(CharacterRoster.All.ToList().IndexOf(CharacterRoster.For(id)) + by);

        static string At(int index)
        {
            var count = CharacterRoster.All.Count;
            return CharacterRoster.All[(index % count + count) % count].Id;
        }
    }
}
