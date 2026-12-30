using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.House;
using Game.Player;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Game.Exploration
{
    [RequireComponent(typeof(HouseNetwork))]
    public sealed partial class ExplorationNetwork : NetworkBehaviour
    {
        const float VisitCheckInterval = 0.25f;

        readonly Dictionary<CardKind, CardDeck> decks = new();
        readonly Dictionary<GridCell, string> pendingEvents = new();
        readonly RoomVisits visits = new();
        HouseNetwork house;
        System.Random random;
        float nextVisitCheck;

        public static ExplorationNetwork Instance { get; private set; }

        public event Action<CardShown> CardShown;

        public override void OnNetworkSpawn()
        {
            Instance = this;
            SubscribeContainers();
            if (!IsServer)
            {
                return;
            }

            var seed = Environment.TickCount;
            random = new System.Random(seed);
            foreach (var kind in new[] { CardKind.Event, CardKind.Item, CardKind.Omen })
            {
                decks[kind] = new CardDeck(CardLibrary.DeckFor(kind), seed + (int)kind + 1);
            }

            house = GetComponent<HouseNetwork>();
            house.RoomPlacedServer += OnRoomPlaced;
            house.LayoutChanged += PlaceMissingContainers;
            PlaceMissingContainers();
        }

        public override void OnNetworkDespawn()
        {
            UnsubscribeContainers();
            if (house != null)
            {
                house.RoomPlacedServer -= OnRoomPlaced;
                house.LayoutChanged -= PlaceMissingContainers;
            }

            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void PlayCardServer(ulong clientId, string cardId, int[] faces)
        {
            if (!IsServer)
            {
                throw new InvalidOperationException("Only the server plays cards.");
            }

            var card = CardLibrary.Find(cardId) ?? throw new ArgumentException($"Unknown card {cardId}", nameof(cardId));
            var player = NetworkManager.SpawnManager.GetPlayerNetworkObject(clientId);
            if (player == null)
            {
                return;
            }

            var result = CardEffects.Apply(card, faces, player.GetComponent<PlayerTraits>(), player.GetComponent<PlayerWalkie>());
            var faceBytes = faces.Select(face => (byte)face).ToArray();
            ShowCardRpc(new FixedString32Bytes(cardId), faceBytes, (byte)result.OutcomeIndex, RpcTarget.Single(clientId, RpcTargetUse.Temp));
        }

        void Update()
        {
            if (!IsServer || Time.time < nextVisitCheck)
            {
                return;
            }

            nextVisitCheck = Time.time + VisitCheckInterval;
            foreach (var clientId in NetworkManager.ConnectedClientsIds.OrderBy(id => id))
            {
                var player = NetworkManager.SpawnManager.GetPlayerNetworkObject(clientId);
                if (player != null && Living.Is(player))
                {
                    TriggerEventAt(clientId, HouseGrid.ToCell(player.transform.position), player.GetComponent<PlayerTraits>());
                }
            }
        }

        void TriggerEventAt(ulong clientId, GridCell cell, PlayerTraits traits)
        {
            if (!pendingEvents.TryGetValue(cell, out var cardId) || !visits.TryFirstVisit(cell))
            {
                return;
            }

            pendingEvents.Remove(cell);
            var card = CardLibrary.Find(cardId);
            var dice = card.RollTrait is { } trait ? traits.Level(trait) : 0;
            PlayCardServer(clientId, cardId, Dice.Roll(dice, random));
        }

        void OnRoomPlaced(PlacedRoom room)
        {
            var feature = house.Catalog.Find(room.Id)?.Feature ?? RoomFeature.None;
            if (feature == RoomFeature.Event && decks[CardKind.Event].TryDraw(out var cardId))
            {
                pendingEvents[room.Cell] = cardId;
            }
        }

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
        void ShowCardRpc(FixedString32Bytes cardId, byte[] faces, byte outcomeIndex, RpcParams rpcParams)
        {
            CardShown?.Invoke(new CardShown(cardId.ToString(), faces.Select(face => (int)face).ToArray(), outcomeIndex));
        }
    }
}
