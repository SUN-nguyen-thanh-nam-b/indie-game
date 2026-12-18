using System.Collections.Generic;

namespace Game.Exploration
{
    public readonly struct CardShown
    {
        public CardShown(string cardId, IReadOnlyList<int> faces, int outcomeIndex)
        {
            CardId = cardId;
            Faces = faces;
            OutcomeIndex = outcomeIndex;
        }

        public string CardId { get; }
        public IReadOnlyList<int> Faces { get; }
        public int OutcomeIndex { get; }
    }
}
