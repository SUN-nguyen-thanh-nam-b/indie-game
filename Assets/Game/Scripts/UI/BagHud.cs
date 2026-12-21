using Game.Core;
using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class BagHud : MonoBehaviour
    {
        const string EmptyKey = "hud.bag_slot_empty";

        readonly Label[] labels = new Label[ItemBag.Capacity];
        readonly LocalizedString[] texts = new LocalizedString[ItemBag.Capacity];
        VisualElement panel;
        PlayerBag bag;
        LocalizedTextBindings bindings;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            panel = root.Q("bag");
            panel.style.display = DisplayStyle.None;
            bindings = new LocalizedTextBindings();
            for (var slot = 0; slot < ItemBag.Capacity; slot++)
            {
                var label = labels[slot] = root.Q<Label>($"bag-slot-{slot}");
                var number = slot + 1;
                texts[slot] = bindings.Bind(EmptyKey, value => label.text = $"{number}. {value}");
            }
        }

        void OnDisable()
        {
            if (bag != null)
            {
                bag.Changed -= Show;
            }

            bag = null;
            bindings?.Dispose();
        }

        void Update()
        {
            if (bag != null)
            {
                return;
            }

            var manager = NetworkManager.Singleton;
            var player = manager != null && manager.LocalClient != null ? manager.LocalClient.PlayerObject : null;
            if (player == null)
            {
                return;
            }

            bag = player.GetComponent<PlayerBag>();
            bag.Changed += Show;
            panel.style.display = DisplayStyle.Flex;
            Show();
        }

        void Show()
        {
            for (var slot = 0; slot < ItemBag.Capacity; slot++)
            {
                texts[slot].TableEntryReference = slot < bag.Items.Count ? CardText.TitleKey(bag.Items[slot]) : EmptyKey;
                texts[slot].RefreshString();
            }
        }
    }
}
