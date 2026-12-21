using System.Collections.Generic;
using Game.Core;
using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class TraitsHud : MonoBehaviour
    {
        static readonly Trait[] Order = { Trait.Might, Trait.Speed, Trait.Sanity, Trait.Knowledge };

        readonly Dictionary<Trait, Label> labels = new();
        readonly Dictionary<Trait, string> names = new();
        VisualElement panel;
        PlayerTraits traits;
        LocalizedTextBindings bindings;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            panel = root.Q("traits");
            panel.style.display = DisplayStyle.None;
            bindings = new LocalizedTextBindings();
            foreach (var trait in Order)
            {
                labels[trait] = root.Q<Label>($"trait-{trait.ToString().ToLowerInvariant()}");
                var key = trait;
                bindings.Bind(CardText.TraitKey(trait), value =>
                {
                    names[key] = value;
                    Show();
                });
            }
        }

        void OnDisable()
        {
            if (traits != null)
            {
                traits.Changed -= Show;
            }

            traits = null;
            bindings?.Dispose();
            names.Clear();
        }

        void Update()
        {
            if (traits != null)
            {
                return;
            }

            var manager = NetworkManager.Singleton;
            var player = manager != null && manager.LocalClient != null ? manager.LocalClient.PlayerObject : null;
            if (player == null)
            {
                return;
            }

            traits = player.GetComponent<PlayerTraits>();
            traits.Changed += Show;
            panel.style.display = DisplayStyle.Flex;
            Show();
        }

        void Show()
        {
            if (traits == null)
            {
                return;
            }

            var sheet = traits.Sheet;
            foreach (var trait in Order)
            {
                var value = sheet.Get(trait);
                var name = names.TryGetValue(trait, out var text) ? text : trait.ToString();
                var debt = value.Debt > 0 ? $" <color=#E05A5A>(−{value.Debt})</color>" : "";
                var bonus = traits.Bonus(trait);
                var held = bonus > 0 ? $" <color=#7FD38A>(+{bonus})</color>" : "";
                labels[trait].text = $"{name} {traits.Level(trait)}{held}{debt}";
            }
        }
    }
}
