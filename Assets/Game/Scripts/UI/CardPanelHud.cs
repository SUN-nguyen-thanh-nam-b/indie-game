using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Exploration;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class CardPanelHud : MonoBehaviour
    {
        const float RollSeconds = 1.2f;
        const float FaceFlipSeconds = 0.08f;
        const float ShowSeconds = 7f;

        readonly Dictionary<string, string> texts = new();
        VisualElement panel;
        Label title;
        Label body;
        Label dice;
        Label result;
        Label effects;
        ExplorationNetwork exploration;
        LocalizedTextBindings bindings;
        CardShown? shown;
        float shownAt;
        float nextFlip;
        int[] rollingFaces;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            panel = root.Q("card-panel");
            title = root.Q<Label>("card-title");
            body = root.Q<Label>("card-body");
            dice = root.Q<Label>("card-dice");
            result = root.Q<Label>("card-result");
            effects = root.Q<Label>("card-effects");
            panel.style.display = DisplayStyle.None;
        }

        void OnDisable()
        {
            if (exploration != null)
            {
                exploration.CardShown -= Show;
            }

            exploration = null;
            bindings?.Dispose();
            shown = null;
        }

        void Update()
        {
            if (exploration == null && ExplorationNetwork.Instance != null)
            {
                exploration = ExplorationNetwork.Instance;
                exploration.CardShown += Show;
            }

            if (shown == null)
            {
                return;
            }

            var elapsed = Time.time - shownAt;
            if (elapsed >= ShowSeconds)
            {
                shown = null;
                panel.style.display = DisplayStyle.None;
                return;
            }

            if (rollingFaces != null && elapsed < RollSeconds && Time.time >= nextFlip)
            {
                nextFlip = Time.time + FaceFlipSeconds;
                for (var i = 0; i < rollingFaces.Length; i++)
                {
                    rollingFaces[i] = Dice.Faces[Random.Range(0, Dice.Faces.Count)];
                }

                Render(false);
            }
            else if (rollingFaces != null && elapsed >= RollSeconds)
            {
                rollingFaces = null;
                Render(true);
            }
        }

        void Show(CardShown card)
        {
            shown = card;
            shownAt = Time.time;
            nextFlip = 0f;
            var definition = CardLibrary.Find(card.CardId);
            rollingFaces = definition.RollTrait != null && card.Faces.Count > 0 ? new int[card.Faces.Count] : null;

            bindings?.Dispose();
            bindings = new LocalizedTextBindings();
            texts.Clear();
            foreach (var key in CardPanelText.KeysFor(definition, card.OutcomeIndex))
            {
                var bound = key;
                bindings.Bind(key, value =>
                {
                    texts[bound] = value;
                    Render(rollingFaces == null);
                });
            }

            panel.style.display = DisplayStyle.Flex;
            Render(rollingFaces == null);
        }

        void Render(bool settled)
        {
            if (shown is not { } card)
            {
                return;
            }

            var definition = CardLibrary.Find(card.CardId);
            title.text = Text(CardText.TitleKey(card.CardId));
            body.text = Text(CardText.BodyKey(card.CardId));
            var faces = settled ? card.Faces.ToArray() : rollingFaces;
            dice.text = CardPanelText.DiceLine(definition, faces, Text);
            dice.style.display = definition.RollTrait == null ? DisplayStyle.None : DisplayStyle.Flex;
            var isEvent = definition.Kind == CardKind.Event;
            result.text = settled && isEvent ? Text(CardText.ResultKey(card.CardId, card.OutcomeIndex)) : "";
            result.style.display = isEvent ? DisplayStyle.Flex : DisplayStyle.None;
            effects.text = settled ? CardPanelText.EffectsLine(definition.Outcomes[card.OutcomeIndex], Text) : "";
            effects.style.display = effects.text.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        string Text(string key) => texts.TryGetValue(key, out var value) ? value : "";
    }
}
