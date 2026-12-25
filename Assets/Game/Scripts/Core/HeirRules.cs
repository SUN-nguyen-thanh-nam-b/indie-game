namespace Game.Core
{
    public static class HeirRules
    {
        public const string KeyId = "rusted_key";
        public const int Areas = 4;
        public const int Orders = 3;
        public const int MaxFalls = 3;
        public const float RiteSeconds = 10f;
        public const double ReturnSeconds = 15;

        public static int Shades(int heroes) => (heroes + 1) / 2;

        public static float Advance(float seconds, float deltaSeconds, bool inside, bool struck) =>
            inside && !struck ? seconds + deltaSeconds : 0f;

        public static bool IsDone(float seconds) => seconds >= RiteSeconds;

        public static bool Returns(int fallsBefore) => fallsBefore + 1 < MaxFalls;

        public static HauntWinner Evaluate(HauntSnapshot snapshot, int falls, int ordersDone)
        {
            if (falls >= MaxFalls || !snapshot.TraitorPresent)
            {
                return HauntWinner.Heroes;
            }

            return ordersDone >= Orders || snapshot.LivingHeroes == 0 ? HauntWinner.Traitor : HauntWinner.None;
        }
    }
}
