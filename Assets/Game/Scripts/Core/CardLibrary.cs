using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    public static class CardLibrary
    {
        static CardEffect Change(Trait trait, int amount) => CardEffect.ChangeTrait(trait, amount);

        static CardDefinition Event(string id, Trait? rollTrait, params CardOutcome[] outcomes) =>
            new(id, CardKind.Event, rollTrait, outcomes);

        static CardDefinition Flat(string id, CardKind kind, CardEffect effect) =>
            new(id, kind, null, new CardOutcome(0, effect));

        public static IReadOnlyList<CardDefinition> All { get; } = new[]
        {
            Event("static_burst", Trait.Knowledge,
                new CardOutcome(0, CardEffect.LoseWalkie),
                new CardOutcome(3)),
            Event("sagging_floor", Trait.Speed,
                new CardOutcome(0, Change(Trait.Might, -1)),
                new CardOutcome(3),
                new CardOutcome(5, Change(Trait.Speed, 1))),
            Event("whispering_walls", Trait.Sanity,
                new CardOutcome(0, Change(Trait.Sanity, -2)),
                new CardOutcome(2, Change(Trait.Sanity, -1)),
                new CardOutcome(4, Change(Trait.Knowledge, 1))),
            Event("jammed_cabinet", Trait.Might,
                new CardOutcome(0, Change(Trait.Might, -1)),
                new CardOutcome(3, Change(Trait.Might, 1))),
            Event("faded_diary", Trait.Knowledge,
                new CardOutcome(0, Change(Trait.Sanity, -1)),
                new CardOutcome(3, Change(Trait.Knowledge, 1)),
                new CardOutcome(5, Change(Trait.Knowledge, 2))),
            Event("still_air", null,
                new CardOutcome(0, Change(Trait.Sanity, 1))),
            Flat("spare_walkie", CardKind.Item, CardEffect.GainWalkie),
            Flat("tonic", CardKind.Item, Change(Trait.Might, 1)),
            Flat("old_map", CardKind.Item, Change(Trait.Knowledge, 1)),
            Flat("chamomile_tea", CardKind.Item, Change(Trait.Sanity, 1)),
            Flat("planchette", CardKind.Item, CardEffect.PsychicAttack),
            Flat("cracked_doll", CardKind.Omen, Change(Trait.Sanity, -1)),
            Flat("black_candle", CardKind.Omen, Change(Trait.Knowledge, 1)),
            Flat("rusted_key", CardKind.Omen, Change(Trait.Might, 1)),
            Flat("bone_whistle", CardKind.Omen, Change(Trait.Speed, 1)),
        };

        static readonly Dictionary<CardKind, string[]> Decks = new()
        {
            [CardKind.Event] = All.Where(card => card.Kind == CardKind.Event).Select(card => card.Id).ToArray(),
            [CardKind.Item] = new[] { "spare_walkie", "spare_walkie", "tonic", "old_map", "chamomile_tea", "planchette" },
            [CardKind.Omen] = All.Where(card => card.Kind == CardKind.Omen).Select(card => card.Id).ToArray(),
        };

        public static CardDefinition Find(string id) => All.FirstOrDefault(card => card.Id == id);

        public static IReadOnlyList<string> DeckFor(CardKind kind) => Decks[kind];
    }
}
